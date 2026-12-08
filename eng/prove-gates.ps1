[CmdletBinding()]
param(
    [Parameter()]
    [string] $RepositoryRoot = (Split-Path -Parent $PSScriptRoot),

    [Parameter()]
    [ValidateSet('All', 'QLT-008', 'QLT-015', 'CS-010', 'CS-002', 'CS-023', 'ARC-012', 'GIT-004')]
    [string] $Rule = 'All'
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$root = [System.IO.Path]::GetFullPath($RepositoryRoot)
if ($Rule -eq 'GIT-004') {
    & pwsh -NoProfile -File (Join-Path $root 'eng/prove-git-lifecycle.ps1')
    if ($LASTEXITCODE -ne 0) { throw '[GIT-004] Git lifecycle proof failed.' }
    return
}
if ($Rule -eq 'All' -or $Rule -eq 'QLT-008') {
    & pwsh -NoProfile -File (Join-Path $root 'eng/prove-coverage.ps1') -RepositoryRoot $root
    if ($LASTEXITCODE -ne 0) { throw '[QLT-008] Coverage tool proof failed.' }
    if ($Rule -eq 'QLT-008') { return }
}
$tempParent = [System.IO.Path]::GetFullPath([System.IO.Path]::GetTempPath())
$proofRoot = Join-Path $tempParent ("NeNeCommander-GateProof-" + [Guid]::NewGuid().ToString('N'))
$proofRoot = [System.IO.Path]::GetFullPath($proofRoot)

if (-not $proofRoot.StartsWith($tempParent, [System.StringComparison]::OrdinalIgnoreCase)) {
    throw 'Resolved proof root escaped the operating-system temporary directory.'
}

. (Join-Path $PSScriptRoot 'repository-tree.ps1')

function Assert-FoundationMaterialization {
    $source = Join-Path $proofRoot 'materialization-source'
    $destination = Join-Path $proofRoot 'materialization-destination'
    $sourceFile = Join-Path $source 'src/UntrackedInspectionInput.cs'
    $generatedFile = Join-Path $source 'src/Feature/bin/Generated.dll'
    $testOutput = Join-Path $source 'tests/Feature/obj/project.assets.json'
    $reparseTarget = Join-Path $proofRoot 'materialization-reparse-target'
    $reparseLink = Join-Path $source 'linked-output'
    New-Item -ItemType Directory -Path (Split-Path -Parent $sourceFile) -Force | Out-Null
    New-Item -ItemType Directory -Path (Split-Path -Parent $generatedFile) -Force | Out-Null
    New-Item -ItemType Directory -Path (Split-Path -Parent $testOutput) -Force | Out-Null
    Set-Content -LiteralPath $sourceFile -Value 'internal sealed class UntrackedInspectionInput { }'
    Set-Content -LiteralPath $generatedFile -Value 'generated'
    Set-Content -LiteralPath $testOutput -Value '{}'
    New-Item -ItemType Directory -Path $reparseTarget | Out-Null
    Set-Content -LiteralPath (Join-Path $reparseTarget 'External.cs') -Value 'internal sealed class External { }'
    New-Item -ItemType Junction -Path $reparseLink -Target $reparseTarget | Out-Null

    Copy-ProofFoundation -RepositoryRoot $source -Destination $destination

    if (-not (Test-Path -LiteralPath (Join-Path $destination 'src/UntrackedInspectionInput.cs') -PathType Leaf)) {
        throw 'Foundation materialization dropped an untracked inspection input.'
    }
    if (Test-Path -LiteralPath (Join-Path $destination 'src/Feature/bin/Generated.dll') -PathType Leaf) {
        throw 'Foundation materialization copied nested build output.'
    }
    if (Test-Path -LiteralPath (Join-Path $destination 'tests/Feature/obj/project.assets.json') -PathType Leaf) {
        throw 'Foundation materialization copied nested restore output.'
    }
    if (Test-Path -LiteralPath (Join-Path $destination 'linked-output/External.cs') -PathType Leaf) {
        throw 'Foundation materialization traversed a reparse-point directory.'
    }
}

function Assert-ConformanceFailure {
    param(
        [Parameter(Mandatory)]
        [string] $Name,

        [Parameter(Mandatory)]
        [string] $ExpectedRule,

        [Parameter(Mandatory)]
        [scriptblock] $Mutate
    )

    $caseRoot = Join-Path $proofRoot $Name
    Copy-ProofFoundation -RepositoryRoot $root -Destination $caseRoot
    & $Mutate $caseRoot

    $output = (& pwsh -NoProfile -File (Join-Path $caseRoot 'eng/conformance.ps1') -RepositoryRoot $caseRoot -Quiet 2>&1) -join "`n"
    if ($LASTEXITCODE -eq 0) {
        throw "Negative proof '$Name' unexpectedly passed."
    }

    if ($output -notmatch "\[$([regex]::Escape($ExpectedRule))\]") {
        throw "Negative proof '$Name' failed for the wrong reason. Expected $ExpectedRule. Output: $output"
    }
}

function Assert-ConformanceSuccess {
    param(
        [Parameter(Mandatory)]
        [string] $Name,

        [Parameter(Mandatory)]
        [scriptblock] $Validate
    )

    $caseRoot = Join-Path $proofRoot $Name
    Copy-ProofFoundation -RepositoryRoot $root -Destination $caseRoot
    & $Validate $caseRoot

    $output = (& pwsh -NoProfile -File (Join-Path $caseRoot 'eng/conformance.ps1') -RepositoryRoot $caseRoot -Quiet 2>&1) -join "`n"
    if ($LASTEXITCODE -ne 0) {
        throw "Positive proof '$Name' unexpectedly failed. Output: $output"
    }
}

function Assert-SourceConformanceFailure {
    param(
        [Parameter(Mandatory)]
        [string] $Name,

        [Parameter(Mandatory)]
        [string] $Source
    )

    $caseRoot = Join-Path $proofRoot 'cs010-source-cases'
    if (-not (Test-Path -LiteralPath $caseRoot -PathType Container)) {
        Copy-ProofFoundation -RepositoryRoot $root -Destination $caseRoot
    }

    $testRoot = Join-Path $caseRoot 'tests/PolicyProof'
    $sourcePath = Join-Path $testRoot 'Violation.cs'
    New-Item -ItemType Directory -Path $testRoot -Force | Out-Null
    Set-Content -LiteralPath $sourcePath -Value $Source
    try {
        $output = (& pwsh -NoProfile -File (Join-Path $caseRoot 'eng/conformance.ps1') -RepositoryRoot $caseRoot -Quiet 2>&1) -join "`n"
        if ($LASTEXITCODE -eq 0) {
            throw "Negative proof '$Name' unexpectedly passed."
        }
        if ($output -notmatch '\[CS-010\]') {
            throw "Negative proof '$Name' failed for the wrong reason. Expected CS-010. Output: $output"
        }
    }
    finally {
        Remove-Item -LiteralPath $sourcePath -Force
    }
}

function Assert-IdentifierGenerationProofs {
    Assert-ConformanceSuccess -Name 'identifier-generation-exact-owner' -Validate {
        param($caseRoot)
        $path = Join-Path $caseRoot 'src/NeNeCommander.Infrastructure.Windows/Identifiers/WindowsIdentifierSource.cs'
        if (-not (Test-Path -LiteralPath $path -PathType Leaf)) {
            throw 'The exact identifier-generation owner is missing from the source tree.'
        }
        $content = Get-Content -LiteralPath $path -Raw
        if ($content -notmatch '(?i)(?<![\w@])(?:global\s*::\s*)?(?:@?System\s*\.\s*)?@?Guid\s*\.\s*@?NewGuid\s*\(') {
            throw 'The exact identifier-generation owner no longer exercises its approved direct API concern.'
        }
    }

    Assert-ConformanceFailure -Name 'identifier-generation-other-path' -ExpectedRule 'CS-010' -Mutate {
        param($caseRoot)
        $path = Join-Path $caseRoot 'tests/PolicyProof/IdentifierViolation.cs'
        New-Item -ItemType Directory -Path (Split-Path -Parent $path) -Force | Out-Null
        Set-Content -LiteralPath $path -Value 'internal sealed class IdentifierViolation { private static object Next() { return Guid.NewGuid(); } }'
    }

    Assert-ConformanceFailure -Name 'identifier-generation-sibling-same-name' -ExpectedRule 'CS-010' -Mutate {
        param($caseRoot)
        $path = Join-Path $caseRoot 'src/NeNeCommander.Infrastructure.Windows/Identifiers/Other/WindowsIdentifierSource.cs'
        New-Item -ItemType Directory -Path (Split-Path -Parent $path) -Force | Out-Null
        Set-Content -LiteralPath $path -Value 'internal sealed class OtherIdentifierSource { private static object Next() { return Guid.NewGuid(); } }'
    }

    Assert-ConformanceFailure -Name 'identifier-generation-qualified-spaced-escaped' -ExpectedRule 'CS-010' -Mutate {
        param($caseRoot)
        $path = Join-Path $caseRoot 'tests/PolicyProof/IdentifierViolation.cs'
        New-Item -ItemType Directory -Path (Split-Path -Parent $path) -Force | Out-Null
        Set-Content -LiteralPath $path -Value 'internal sealed class IdentifierViolation { private static object Next() { return global :: @System . @Guid . @NewGuid ( ); } }'
    }

    Assert-ConformanceFailure -Name 'identifier-generation-method-group-outside-owner' -ExpectedRule 'CS-010' -Mutate {
        param($caseRoot)
        $path = Join-Path $caseRoot 'tests/PolicyProof/IdentifierViolation.cs'
        New-Item -ItemType Directory -Path (Split-Path -Parent $path) -Force | Out-Null
        Set-Content -LiteralPath $path -Value 'internal sealed class IdentifierViolation { private static Func<Guid> Next() { return Guid.NewGuid; } }'
    }

    Assert-ConformanceFailure -Name 'identifier-generation-alias-outside-owner' -ExpectedRule 'CS-010' -Mutate {
        param($caseRoot)
        $path = Join-Path $caseRoot 'tests/PolicyProof/IdentifierViolation.cs'
        New-Item -ItemType Directory -Path (Split-Path -Parent $path) -Force | Out-Null
        Set-Content -LiteralPath $path -Value "using GuidAlias = global::System.Guid;`r`ninternal sealed class IdentifierViolation { private static object Next() { return GuidAlias.NewGuid(); } }"
    }

    Assert-ConformanceFailure -Name 'identifier-generation-static-import-outside-owner' -ExpectedRule 'CS-010' -Mutate {
        param($caseRoot)
        $path = Join-Path $caseRoot 'tests/PolicyProof/IdentifierViolation.cs'
        New-Item -ItemType Directory -Path (Split-Path -Parent $path) -Force | Out-Null
        Set-Content -LiteralPath $path -Value "using static global::System.Guid;`r`ninternal sealed class IdentifierViolation { private static object Next() { return NewGuid(); } }"
    }

    Assert-ConformanceFailure -Name 'identifier-generation-alias-inside-owner' -ExpectedRule 'CS-010' -Mutate {
        param($caseRoot)
        $path = Join-Path $caseRoot 'src/NeNeCommander.Infrastructure.Windows/Identifiers/WindowsIdentifierSource.cs'
        $content = Get-Content -LiteralPath $path -Raw
        Set-Content -LiteralPath $path -Value ("using GuidAlias = global::System.Guid;`r`n" + $content) -NoNewline
    }

    Assert-ConformanceFailure -Name 'identifier-generation-static-import-inside-owner' -ExpectedRule 'CS-010' -Mutate {
        param($caseRoot)
        $path = Join-Path $caseRoot 'src/NeNeCommander.Infrastructure.Windows/Identifiers/WindowsIdentifierSource.cs'
        $content = Get-Content -LiteralPath $path -Raw
        Set-Content -LiteralPath $path -Value ("using static global::System.Guid;`r`n" + $content) -NoNewline
    }

    Assert-ConformanceFailure -Name 'identifier-owner-ambient-clock' -ExpectedRule 'CS-010' -Mutate {
        param($caseRoot)
        $path = Join-Path $caseRoot 'src/NeNeCommander.Infrastructure.Windows/Identifiers/WindowsIdentifierSource.cs'
        $content = Get-Content -LiteralPath $path -Raw
        Set-Content -LiteralPath $path -Value ($content.Replace('return Guid.NewGuid();', 'DateTime now = DateTime.UtcNow; _ = now; return Guid.NewGuid();')) -NoNewline
    }

    Assert-ConformanceFailure -Name 'identifier-owner-environment-access' -ExpectedRule 'CS-010' -Mutate {
        param($caseRoot)
        $path = Join-Path $caseRoot 'src/NeNeCommander.Infrastructure.Windows/Identifiers/WindowsIdentifierSource.cs'
        $content = Get-Content -LiteralPath $path -Raw
        Set-Content -LiteralPath $path -Value ($content.Replace('return Guid.NewGuid();', 'string currentDirectory = Environment.CurrentDirectory; _ = currentDirectory; return Guid.NewGuid();')) -NoNewline
    }
}

function Assert-VerificationCadenceProof {
    Assert-ConformanceFailure -Name 'full-gate-on-push' -ExpectedRule 'QLT-015' -Mutate {
        param($caseRoot)
        $path = Join-Path $caseRoot '.github/workflows/quality.yml'
        $content = Get-Content -LiteralPath $path -Raw
        Set-Content -LiteralPath $path -Value $content.Replace('  workflow_dispatch:', "  push:`n  workflow_dispatch:") -NoNewline
    }

    Assert-ConformanceFailure -Name 'full-gate-on-commit' -ExpectedRule 'QLT-015' -Mutate {
        param($caseRoot)
        $path = Join-Path $caseRoot '.githooks/pre-commit'
        $content = Get-Content -LiteralPath $path -Raw
        Set-Content -LiteralPath $path -Value $content.Replace(' -Mode Commit', '') -NoNewline
    }

    Assert-ConformanceFailure -Name 'skipped-full-gate-job' -ExpectedRule 'QLT-015' -Mutate {
        param($caseRoot)
        $path = Join-Path $caseRoot '.github/workflows/quality.yml'
        $content = Get-Content -LiteralPath $path -Raw
        Set-Content -LiteralPath $path -Value $content.Replace('  canonical-gate:', "  canonical-gate:`n    if: false") -NoNewline
    }

    Assert-ConformanceFailure -Name 'lightweight-default-gate' -ExpectedRule 'QLT-015' -Mutate {
        param($caseRoot)
        $path = Join-Path $caseRoot 'eng/check.ps1'
        $content = Get-Content -LiteralPath $path -Raw
        Set-Content -LiteralPath $path -Value $content.Replace('[string] $Mode = ''Merge''', '[string] $Mode = ''Commit''') -NoNewline
    }

    Assert-ConformanceFailure -Name 'full-gate-on-readiness' -ExpectedRule 'QLT-015' -Mutate {
        param($caseRoot)
        $path = Join-Path $caseRoot '.github/workflows/quality.yml'
        $content = Get-Content -LiteralPath $path -Raw
        Set-Content -LiteralPath $path -Value $content.Replace('  workflow_dispatch:', "  pull_request:`n    types: [ready_for_review]") -NoNewline
    }

    Assert-ConformanceFailure -Name 'dependency-review-without-path-filter' -ExpectedRule 'QLT-015' -Mutate {
        param($caseRoot)
        $path = Join-Path $caseRoot '.github/workflows/dependency-review.yml'
        $content = Get-Content -LiteralPath $path -Raw
        Set-Content -LiteralPath $path -Value $content.Replace('    paths:', '    paths-ignore:') -NoNewline
    }

    Assert-ConformanceFailure -Name 'dependency-review-on-documents' -ExpectedRule 'QLT-015' -Mutate {
        param($caseRoot)
        $path = Join-Path $caseRoot '.github/workflows/dependency-review.yml'
        $content = Get-Content -LiteralPath $path -Raw
        Set-Content -LiteralPath $path -Value $content.Replace("      - 'global.json'", "      - 'docs/**'") -NoNewline
    }

}

function Assert-LocalizedResourceProof {
    Assert-ConformanceSuccess -Name 'existing-localized-literal' -Validate {
        param($caseRoot)
    }
    Assert-ConformanceFailure -Name 'missing-localization-catalogs' -ExpectedRule 'CS-023' -Mutate {
        param($caseRoot)
        $resourceRoot = Join-Path $caseRoot 'src/NeNeCommander.App/Resources'
        foreach ($resourceFile in (Get-ChildItem -LiteralPath $resourceRoot -Filter '*.resw' -File -Recurse)) {
            Remove-Item -LiteralPath $resourceFile.FullName
        }
    }
    Assert-ConformanceFailure -Name 'unknown-localized-literal' -ExpectedRule 'CS-023' -Mutate {
        param($caseRoot)
        $path = Join-Path $caseRoot 'src/NeNeCommander.App/Views/OperationBarView.cs'
        $content = Get-Content -LiteralPath $path -Raw
        Set-Content -LiteralPath $path -Value $content.Replace('GetString("OperationProgressSeparator")', 'GetString("_operationProgressSeparator")') -NoNewline
    }
    Assert-ConformanceFailure -Name 'case-mismatched-localized-literal' -ExpectedRule 'CS-023' -Mutate {
        param($caseRoot)
        $path = Join-Path $caseRoot 'src/NeNeCommander.App/Views/OperationBarView.cs'
        $content = Get-Content -LiteralPath $path -Raw
        Set-Content -LiteralPath $path -Value $content.Replace('GetString("OperationProgressSeparator")', 'GetString("operationProgressSeparator")') -NoNewline
    }
    Assert-ConformanceFailure -Name 'missing-translated-literal' -ExpectedRule 'CS-023' -Mutate {
        param($caseRoot)
        $path = Join-Path $caseRoot 'src/NeNeCommander.App/Resources/en-US/Resources.resw'
        $content = Get-Content -LiteralPath $path -Raw
        Set-Content -LiteralPath $path -Value $content.Replace('name="OperationProgressSeparator"', 'name="RemovedProgressSeparator"') -NoNewline
    }
    Assert-ConformanceFailure -Name 'unknown-attached-localized-key' -ExpectedRule 'CS-023' -Mutate {
        param($caseRoot)
        $path = Join-Path $caseRoot 'src/NeNeCommander.App/Views/CommanderWindow.xaml'
        $content = Get-Content -LiteralPath $path -Raw
        Set-Content -LiteralPath $path -Value $content.Replace('LocalizedText.TextKey="SettingsTitle.Text"', 'LocalizedText.TextKey="MissingSettingsTitle.Text"') -NoNewline
    }
    Assert-ConformanceFailure -Name 'missing-explicit-localization-owner' -ExpectedRule 'CS-023' -Mutate {
        param($caseRoot)
        $path = Join-Path $caseRoot 'src/NeNeCommander.App/Views/CommanderWindow.xaml'
        $content = Get-Content -LiteralPath $path -Raw
        Set-Content -LiteralPath $path -Value $content.Replace('views:LocalizedText.Resources="{StaticResource ViewTextResources}"', '') -NoNewline
    }
    Assert-ConformanceFailure -Name 'cached-localization-loader' -ExpectedRule 'CS-023' -Mutate {
        param($caseRoot)
        $path = Join-Path $caseRoot 'src/NeNeCommander.App/Views/ViewTextResources.cs'
        Add-Content -LiteralPath $path -Value '// ResourceLoader is the rejected second resource path.'
    }
    Assert-ConformanceFailure -Name 'launch-only-localization-target' -ExpectedRule 'CS-023' -Mutate {
        param($caseRoot)
        $path = Join-Path $caseRoot 'src/NeNeCommander.App/Views/CommanderWindow.xaml'
        $content = Get-Content -LiteralPath $path -Raw
        Set-Content -LiteralPath $path -Value $content.Replace('x:Name="CaptionTitle"', 'x:Name="CaptionTitle" x:Uid="CaptionTitle"') -NoNewline
    }

}

function Assert-ThemeCatalogProof {
    Assert-ConformanceSuccess -Name 'closed-theme-catalog-positive' -Validate { param($caseRoot) }
    Assert-ConformanceFailure -Name 'color-scheme-dictionary-drift' -ExpectedRule 'ARC-012' -Mutate {
        param($caseRoot)
        $path = Join-Path $caseRoot 'src/NeNeCommander.App/Themes/Schemes/dracula.xaml'
        $content = Get-Content -LiteralPath $path -Raw
        $content = $content.Replace('<Color x:Key="SelectionMarkColor">', '<Color x:Key="SelectionMarkerColor">')
        Set-Content -LiteralPath $path -Value $content -NoNewline
    }

    Assert-ConformanceFailure -Name 'color-outside-scheme-dictionary' -ExpectedRule 'ARC-012' -Mutate {
        param($caseRoot)
        $path = Join-Path $caseRoot 'src/NeNeCommander.App/Themes/DesignTokens.xaml'
        $content = Get-Content -LiteralPath $path -Raw
        $content = $content.Replace(
            '<Thickness x:Key="SpacingWindowOuter">6</Thickness>',
            "<Color x:Key=`"SurfaceWindowColor`">#FF000000</Color>`r`n    <Thickness x:Key=`"SpacingWindowOuter`">6</Thickness>")
        Set-Content -LiteralPath $path -Value $content -NoNewline
    }

    Assert-ConformanceFailure -Name 'presentation-names-unknown-scheme-resource' -ExpectedRule 'ARC-012' -Mutate {
        param($caseRoot)
        $path = Join-Path $caseRoot 'src/NeNeCommander.Presentation.WinUI/Panes/PaneFrame.cs'
        $content = Get-Content -LiteralPath $path -Raw
        $content = $content.Replace('"BorderSubtleBrush"', '"BorderInvisibleBrush"')
        Set-Content -LiteralPath $path -Value $content -NoNewline
    }


    $catalog = 'src/NeNeCommander.Application/Settings/ColorScheme.cs'
    $resources = 'src/NeNeCommander.App/Themes/ColorSchemeResources.cs'
    $presenter = 'src/NeNeCommander.Presentation.WinUI/Settings/SettingsPresenter.cs'
    foreach ($case in @(
        @{ name = 'catalog-missing'; path = $catalog; old = 'new CatalogScheme("ubuntu", ColorSchemeAppearance.Dark),'; replacement = '' },
        @{ name = 'catalog-duplicate'; path = $catalog; old = 'new CatalogScheme("ubuntu", ColorSchemeAppearance.Dark),'; replacement = 'new CatalogScheme("nene-dark", ColorSchemeAppearance.Dark),' },
        @{ name = 'catalog-extra'; path = $catalog; old = 'new CatalogScheme("ubuntu", ColorSchemeAppearance.Dark),'; replacement = 'new CatalogScheme("ubuntu", ColorSchemeAppearance.Dark), new CatalogScheme("alien", ColorSchemeAppearance.Dark),' },
        @{ name = 'catalog-open-appearance'; path = $catalog; old = 'new CatalogScheme("ubuntu", ColorSchemeAppearance.Dark),'; replacement = 'new CatalogScheme("ubuntu", appearance),' },
        @{ name = 'catalog-wrong-appearance'; path = $catalog; old = 'new CatalogScheme("ubuntu", ColorSchemeAppearance.Dark),'; replacement = 'new CatalogScheme("ubuntu", ColorSchemeAppearance.Light),' },
        @{ name = 'catalog-second-initializer'; path = $catalog; old = 'private readonly ColorScheme[] _schemes ='; replacement = 'private readonly ColorScheme[] _schemes = []; private readonly ColorScheme[] _schemes =' },
        @{ name = 'catalog-empty'; path = $catalog; old = '_schemes ='; replacement = '_notTheCatalog =' },
        @{ name = 'address-missing'; path = $resources; old = '["ubuntu"] = new Uri("ms-appx:///Themes/Schemes/ubuntu.xaml"),'; replacement = '' },
        @{ name = 'address-interpolated'; path = $resources; old = 'new Uri("ms-appx:///Themes/Schemes/ubuntu.xaml")'; replacement = 'new Uri($"ms-appx:///Themes/Schemes/{identifier}.xaml")' },
        @{ name = 'address-wrong-file'; path = $resources; old = 'new Uri("ms-appx:///Themes/Schemes/ubuntu.xaml")'; replacement = 'new Uri("ms-appx:///Themes/Schemes/dracula.xaml")' },
        @{ name = 'name-projection-drift'; path = $presenter; old = '["ubuntu"] = "ColorSchemeNameUbuntu",'; replacement = '["ubuntu"] = "ColorSchemeNameDracula",' },
        @{ name = 'fixed-source-shape'; path = 'eng/theme-catalog/source.json'; old = '"schemaVersion": 1'; replacement = '"schemaVersion": 2' },
        @{ name = 'import-parity-disconnected'; path = 'eng/check.ps1'; old = 'import-theme-catalog.ps1'; replacement = 'disconnected-import.ps1' }
    )) {
        Assert-ConformanceFailure -Name $case.name -ExpectedRule 'ARC-012' -Mutate {
            param($caseRoot)
            $path = Join-Path $caseRoot $case.path
            $content = Get-Content -LiteralPath $path -Raw
            if (-not $content.Contains($case.old, [StringComparison]::Ordinal)) { throw "Unapplied theme proof mutation: $($case.name)" }
            Set-Content -LiteralPath $path -Value $content.Replace($case.old, $case.replacement) -NoNewline
        }
    }
}

try {
    New-Item -ItemType Directory -Path $proofRoot | Out-Null
    if ($Rule -eq 'All') {
        & pwsh -NoProfile -File (Join-Path $root 'eng/prove-git-lifecycle.ps1')
        if ($LASTEXITCODE -ne 0) { throw '[GIT-004] Git lifecycle proof failed.' }
    }
    if ($Rule -eq 'All' -or $Rule -eq 'ARC-012') {
        Assert-ThemeCatalogProof
        if ($Rule -eq 'ARC-012') {
            Write-Host 'Gate proofs passed: ARC-012 valid fixed catalog and 16 malformed/projection/resource fixtures.'
            return
        }
    }
    if ($Rule -eq 'All' -or $Rule -eq 'CS-023') {
        Assert-LocalizedResourceProof
        if ($Rule -eq 'CS-023') {
            Write-Host 'Gate proofs passed: CS-023 literal localization references, including missing and case-mismatched keys.'
            return
        }
    }
    if ($Rule -eq 'All' -or $Rule -eq 'CS-002') {
        & pwsh -NoProfile -File (Join-Path $root 'eng/verify-record-closure.ps1') -RepositoryRoot $root -Mode SelfTest
        if ($LASTEXITCODE -ne 0) { throw '[CS-002] Record-closure checker self-proof failed.' }
        Assert-ConformanceFailure -Name 'record-closure-disconnected' -ExpectedRule 'CS-002' -Mutate {
            param($caseRoot)
            $path = Join-Path $caseRoot 'eng/check.ps1'
            $content = Get-Content -LiteralPath $path -Raw
            $content = $content.Replace('verify-record-closure.ps1', 'disconnected-record-closure.ps1')
            Set-Content -LiteralPath $path -Value $content -NoNewline
        }
        if ($Rule -eq 'CS-002') {
            Write-Host 'Gate proofs passed: CS-002 external record-case closure fixtures only.'
            return
        }
    }
    if ($Rule -eq 'QLT-015') {
        Assert-VerificationCadenceProof
        Write-Host 'Gate proofs passed: seven QLT-015 verification-cadence fixtures only.'
        return
    }
    if ($Rule -eq 'CS-010') {
        Assert-IdentifierGenerationProofs
        Write-Host 'Gate proofs passed: CS-010 identifier-generation boundary fixtures only.'
        return
    }
    Assert-FoundationMaterialization

    Assert-ConformanceFailure -Name 'missing-document' -ExpectedRule 'DOC-001' -Mutate {
        param($caseRoot)
        Remove-Item -LiteralPath (Join-Path $caseRoot 'docs/GLOSSARY.md')
    }

    Assert-ConformanceFailure -Name 'duplicate-rule' -ExpectedRule 'RULE-001' -Mutate {
        param($caseRoot)
        Add-Content -LiteralPath (Join-Path $caseRoot 'docs/GLOSSARY.md') -Value "`r`n### ARC-001 — Invalid duplicate`r`n`r`n- Status: **active**`r`n"
    }

    Assert-ConformanceFailure -Name 'weakened-build' -ExpectedRule 'CFG-003' -Mutate {
        param($caseRoot)
        $path = Join-Path $caseRoot 'Directory.Build.props'
        $content = Get-Content -LiteralPath $path -Raw
        $content = $content.Replace('<TreatWarningsAsErrors>true</TreatWarningsAsErrors>', '<TreatWarningsAsErrors>false</TreatWarningsAsErrors>')
        Set-Content -LiteralPath $path -Value $content -NoNewline
    }

    Assert-ConformanceFailure -Name 'mstest-sdk-pin-drift' -ExpectedRule 'CFG-002' -Mutate {
        param($caseRoot)
        $path = Join-Path $caseRoot 'global.json'
        $content = Get-Content -LiteralPath $path -Raw
        $content = $content.Replace('"MSTest.Sdk": "4.5.3"', '"MSTest.Sdk": "4.5.2"')
        Set-Content -LiteralPath $path -Value $content -NoNewline
    }

    Assert-ConformanceFailure -Name 'configuration-mismatched-restore' -ExpectedRule 'QLT-014' -Mutate {
        param($caseRoot)
        $path = Join-Path $caseRoot 'eng/check.ps1'
        $content = Get-Content -LiteralPath $path -Raw
        $content = $content.Replace('dotnet restore $solution -p:Configuration=Release --locked-mode', 'dotnet restore $solution --locked-mode')
        Set-Content -LiteralPath $path -Value $content -NoNewline
    }

    Assert-ConformanceFailure -Name 'suppression' -ExpectedRule 'CS-020' -Mutate {
        param($caseRoot)
        $testRoot = Join-Path $caseRoot 'tests/PolicyProof'
        New-Item -ItemType Directory -Path $testRoot -Force | Out-Null
        Set-Content -LiteralPath (Join-Path $testRoot 'Violation.cs') -Value "#pragma warning disable CS0168`r`ninternal sealed class Violation { }`r`n"
    }

    Assert-ConformanceFailure -Name 'production-interlock' -ExpectedRule 'STATE-003' -Mutate {
        param($caseRoot)
        $path = Join-Path $caseRoot 'docs/PROJECT_STATE.md'
        $content = Get-Content -LiteralPath $path -Raw
        $content = $content.Replace('- Stage: `implementation`', '- Stage: `policy-foundation`')
        $content = $content.Replace('- Production code: `permitted`', '- Production code: `prohibited`')
        Set-Content -LiteralPath $path -Value $content -NoNewline
    }

    Assert-ConformanceFailure -Name 'platform-api-outside-infrastructure' -ExpectedRule 'CS-018' -Mutate {
        param($caseRoot)
        $testRoot = Join-Path $caseRoot 'tests/PolicyProof'
        New-Item -ItemType Directory -Path $testRoot -Force | Out-Null
        Set-Content -LiteralPath (Join-Path $testRoot 'IoViolation.cs') -Value "using System.IO;`r`ninternal sealed class IoViolation { }`r`n"
    }

    Assert-ConformanceFailure -Name 'unsafe-enabled-outside-interop-project' -ExpectedRule 'SEC-014' -Mutate {
        param($caseRoot)
        $path = Join-Path $caseRoot 'src/NeNeCommander.Application/NeNeCommander.Application.csproj'
        $content = Get-Content -LiteralPath $path -Raw
        $content = $content.Replace('</PropertyGroup>', "    <AllowUnsafeBlocks>true</AllowUnsafeBlocks>`r`n  </PropertyGroup>")
        Set-Content -LiteralPath $path -Value $content -NoNewline
    }

    Assert-ConformanceFailure -Name 'handwritten-unsafe-interop' -ExpectedRule 'SEC-014' -Mutate {
        param($caseRoot)
        $path = Join-Path $caseRoot 'src/NeNeCommander.Infrastructure.Windows/UnsafeViolation.cs'
        Set-Content -LiteralPath $path -Value "internal unsafe sealed class UnsafeViolation { }`r`n"
    }

    Assert-ConformanceFailure -Name 'environment-outside-settings-location' -ExpectedRule 'CS-010' -Mutate {
        param($caseRoot)
        $testRoot = Join-Path $caseRoot 'tests/PolicyProof'
        New-Item -ItemType Directory -Path $testRoot -Force | Out-Null
        Set-Content -LiteralPath (Join-Path $testRoot 'EnvironmentViolation.cs') -Value "internal sealed class EnvironmentViolation { private static string Read() { return Environment.CurrentDirectory; } }`r`n"
    }

    Assert-ConformanceSuccess -Name 'environment-location-adapter' -Validate {
        param($caseRoot)
        $path = Join-Path $caseRoot 'src/NeNeCommander.Infrastructure.Windows/Settings/WindowsLocalSettingsLocation.cs'
        $content = Get-Content -LiteralPath $path -Raw
        if ($content -notmatch 'Environment\.GetFolderPath' -or
            $content -notmatch 'Environment\.SpecialFolder\.LocalApplicationData') {
            throw 'The positive environment-location adapter no longer exercises its approved API concern.'
        }
    }

    Assert-SourceConformanceFailure -Name 'ambient-alias-after-header' -Source "// Header`r`nusing DT = System.DateTime;`r`ninternal sealed class Violation { }`r`n"
    Assert-SourceConformanceFailure -Name 'ambient-alias-after-directive' -Source "#nullable enable`r`nusing DTO = System.DateTimeOffset;`r`ninternal sealed class Violation { }`r`n"
    Assert-SourceConformanceFailure -Name 'ambient-global-alias' -Source "global using TP = global::System.TimeProvider;`r`ninternal sealed class Violation { }`r`n"
    Assert-SourceConformanceFailure -Name 'ambient-escaped-alias' -Source "using @DT = global :: @System . @DateTime;`r`ninternal sealed class Violation { }`r`n"
    Assert-SourceConformanceFailure -Name 'ambient-inline-namespace-alias' -Source "namespace PolicyProof { using DTO = System.DateTimeOffset; internal sealed class Violation { } }`r`n"
    Assert-SourceConformanceFailure -Name 'ambient-system-namespace-alias' -Source "using S = System;`r`ninternal sealed class Violation { }`r`n"
    Assert-SourceConformanceFailure -Name 'ambient-diagnostics-namespace-alias' -Source "using D = System.Diagnostics;`r`ninternal sealed class Violation { }`r`n"
    Assert-SourceConformanceFailure -Name 'ambient-environment-type-alias' -Source "using E = System.Environment;`r`ninternal sealed class Violation { }`r`n"
    Assert-SourceConformanceFailure -Name 'ambient-stopwatch-type-alias' -Source "using SW = System.Diagnostics.Stopwatch;`r`ninternal sealed class Violation { }`r`n"

    Assert-SourceConformanceFailure -Name 'ambient-datetime-static-import' -Source "using static System.DateTime;`r`ninternal sealed class Violation { }`r`n"
    Assert-SourceConformanceFailure -Name 'ambient-datetime-offset-static-import' -Source "using static global::System.DateTimeOffset;`r`ninternal sealed class Violation { }`r`n"
    Assert-SourceConformanceFailure -Name 'ambient-time-provider-static-import' -Source "using static @System.@TimeProvider;`r`ninternal sealed class Violation { }`r`n"
    Assert-SourceConformanceFailure -Name 'ambient-stopwatch-static-import' -Source "using static System.Diagnostics.Stopwatch;`r`ninternal sealed class Violation { }`r`n"
    Assert-SourceConformanceFailure -Name 'ambient-environment-static-import' -Source "using static System.Environment;`r`ninternal sealed class Violation { }`r`n"

    Assert-SourceConformanceFailure -Name 'time-provider-system-access' -Source "internal sealed class Violation { private static object Read() { return TimeProvider . System; } }`r`n"
    Assert-SourceConformanceFailure -Name 'escaped-time-provider-system-access' -Source "internal sealed class Violation { private static object Read() { return @TimeProvider . @System; } }`r`n"

    Assert-SourceConformanceFailure -Name 'ambient-stopwatch-static-access' -Source "internal sealed class Violation { private static long Read() { return Stopwatch . GetTimestamp(); } }`r`n"
    Assert-SourceConformanceFailure -Name 'ambient-stopwatch-qualified-construction' -Source "internal sealed class Violation { private static object Read() { return new System.Diagnostics.Stopwatch(); } }`r`n"
    Assert-SourceConformanceFailure -Name 'ambient-stopwatch-global-construction' -Source "internal sealed class Violation { private static object Read() { return new global::System.Diagnostics.Stopwatch(); } }`r`n"
    Assert-SourceConformanceFailure -Name 'ambient-stopwatch-target-typed-construction' -Source "using System.Diagnostics;`r`ninternal sealed class Violation { private static Stopwatch Read() { Stopwatch timer = new(); return timer; } }`r`n"
    Assert-SourceConformanceFailure -Name 'ambient-stopwatch-initializer-construction' -Source "using System.Diagnostics;`r`ninternal sealed class Violation { private static object Read() { return new Stopwatch { }; } }`r`n"
    Assert-SourceConformanceFailure -Name 'ambient-stopwatch-escaped-access' -Source "using System.Diagnostics;`r`ninternal sealed class Violation { private static object Read() { return @Stopwatch . @StartNew(); } }`r`n"

    Assert-SourceConformanceFailure -Name 'interpolated-direct-wall-clock' -Source 'internal sealed class Violation { private static string Read() { return $"{DateTime . UtcNow:o}"; } }'
    Assert-SourceConformanceFailure -Name 'escaped-direct-wall-clock' -Source "internal sealed class Violation { private static object Read() { return @DateTime . @Now; } }`r`n"
    Assert-SourceConformanceFailure -Name 'ambient-environment-clock' -Source "internal sealed class Violation { private static long Read() { return Environment . TickCount64; } }`r`n"
    Assert-SourceConformanceFailure -Name 'escaped-environment-clock' -Source "internal sealed class Violation { private static long Read() { return @Environment . @TickCount64; } }`r`n"

    Assert-IdentifierGenerationProofs

    Assert-ConformanceFailure -Name 'environment-clock-inside-location-adapter' -ExpectedRule 'CS-010' -Mutate {
        param($caseRoot)
        $path = Join-Path $caseRoot 'src/NeNeCommander.Infrastructure.Windows/Settings/WindowsLocalSettingsLocation.cs'
        $content = Get-Content -LiteralPath $path -Raw
        $content = $content.Replace(
            'string localApplicationData = Environment.GetFolderPath(',
            "long tickCount = Environment.TickCount64;`r`n        string localApplicationData = Environment.GetFolderPath(")
        Set-Content -LiteralPath $path -Value $content -NoNewline
    }

    Assert-VerificationCadenceProof

    $invalidMessage = Join-Path $proofRoot 'invalid-commit-message.txt'
    Set-Content -LiteralPath $invalidMessage -Value 'Implement filesystem safety'
    & pwsh -NoProfile -File (Join-Path $root 'eng/validate-commit-message.ps1') -MessageFile $invalidMessage *> $null
    if ($LASTEXITCODE -eq 0) {
        throw 'Invalid commit message unexpectedly passed.'
    }

    $validMessage = Join-Path $proofRoot 'valid-commit-message.txt'
    Set-Content -LiteralPath $validMessage -Value 'feat(core): ファイル操作の安全境界を実装する (#1)'
    & pwsh -NoProfile -File (Join-Path $root 'eng/validate-commit-message.ps1') -MessageFile $validMessage *> $null
    if ($LASTEXITCODE -ne 0) {
        throw 'Valid commit message unexpectedly failed.'
    }

    Write-Host 'Gate proofs passed: required files, rule uniqueness, protected build and restore settings, suppressions, production interlock, platform API boundary, environment and ambient clock boundaries, color scheme dictionary parity, presentation resource keys, and commit messages.'
}
finally {
    if (Test-Path -LiteralPath $proofRoot) {
        $resolvedProofRoot = [System.IO.Path]::GetFullPath((Resolve-Path -LiteralPath $proofRoot).Path)
        if (-not $resolvedProofRoot.StartsWith($tempParent, [System.StringComparison]::OrdinalIgnoreCase) -or
            -not ([System.IO.Path]::GetFileName($resolvedProofRoot).StartsWith('NeNeCommander-GateProof-', [System.StringComparison]::Ordinal))) {
            throw 'Refusing to clean an unverified proof root.'
        }

        Remove-Item -LiteralPath $resolvedProofRoot -Recurse -Force
    }
}
