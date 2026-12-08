[CmdletBinding()]
param([string] $RepositoryRoot = (Split-Path -Parent $PSScriptRoot))

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'coverage-report.ps1')
$script:proofCount = 0
$fixture = @'
<coverage line-rate="1" branch-rate="0.5" lines-covered="1" lines-valid="1" branches-covered="1" branches-valid="2">
<packages><package name="NeNeCommander.Application" line-rate="1" branch-rate="0.5"><classes>
<class name="Example.Decision" filename="src/Decision.cs" line-rate="1" branch-rate="0.5">
<lines><line number="12" hits="1" branch="True" condition-coverage="50% (1/2)" /></lines>
</class></classes></package></packages></coverage>
'@

function Assert-CoverageProof {
    param([bool] $Condition, [string] $Message)
    if (-not $Condition) { throw "[QLT-008] Coverage proof failed: $Message" }
    $script:proofCount++
}

function Assert-InvalidCoverage {
    param([string] $Name, [scriptblock] $Mutate, [string] $Reason)
    [xml] $copy = $fixture
    & $Mutate $copy
    $failure = $null
    try { $null = Read-BranchCoverageReport $copy.OuterXml 'NeNeCommander.Application' }
    catch { $failure = $_.Exception.Message }
    Assert-CoverageProof ($null -ne $failure -and $failure.Contains($Reason, [StringComparison]::Ordinal)) "$Name refused for its intended reason: $failure"
}

$measured = Read-BranchCoverageReport $fixture 'NeNeCommander.Application'
Assert-CoverageProof ($measured.branchRate -eq 0.5 -and $measured.branchesCovered -eq 1 -and
    $measured.branchesTotal -eq 2 -and $measured.measurement -ceq 'complete' -and
    $measured.behaviorAcceptance -ceq 'requires-review') 'raw lower coverage is measured, never declared accepted'
Assert-CoverageProof ($measured.gaps.Count -eq 1 -and $measured.gaps[0].file -ceq 'src/Decision.cs' -and
    $measured.gaps[0].type -ceq 'Example.Decision' -and $measured.gaps[0].line -eq 12 -and
    $measured.gaps[0].branchesCovered -eq 1 -and $measured.gaps[0].branchesTotal -eq 2) 'exact uncovered location and branch counts retained'

$complete = $fixture.Replace('branch-rate="0.5"', 'branch-rate="1"').Replace('branches-covered="1"', 'branches-covered="2"').Replace('50% (1/2)', '100% (2/2)')
$all = Read-BranchCoverageReport $complete 'NeNeCommander.Application'
Assert-CoverageProof ($all.branchRate -eq 1 -and $all.gaps.Count -eq 0 -and
    $all.behaviorAcceptance -ceq 'requires-review') '100% is not an assertion-strength or native-input certificate'

$zero = $fixture.Replace('line-rate="1"', 'line-rate="0"').Replace('branch-rate="0.5"', 'branch-rate="0"').Replace('lines-covered="1"', 'lines-covered="0"').Replace('branches-covered="1"', 'branches-covered="0"').Replace('hits="1"', 'hits="0"').Replace('50% (1/2)', '0% (0/2)')
$none = Read-BranchCoverageReport $zero 'NeNeCommander.Application'
Assert-CoverageProof ($none.branchRate -eq 0 -and $none.lineRate -eq 0 -and $none.gaps.Count -eq 1 -and
    $none.behaviorAcceptance -ceq 'requires-review') 'zero coverage remains visible and unaccepted'

$noBranch = $zero.Replace('branch-rate="0"', 'branch-rate="1"').Replace('branches-valid="2"', 'branches-valid="0"').Replace('branch="True" condition-coverage="0% (0/2)"', 'branch="False"')
$lineOnly = Read-BranchCoverageReport $noBranch 'NeNeCommander.Application'
Assert-CoverageProof ($lineOnly.branchesTotal -eq 0 -and $lineOnly.gaps.Count -eq 1 -and
    $lineOnly.gaps[0].hits -eq 0) 'an uncovered nonbranch line is not hidden by 100% branch convention'

$third = $fixture.Replace('branch-rate="0.5"', 'branch-rate="0.3333333333333333"').Replace('branches-valid="2"', 'branches-valid="3"').Replace('50% (1/2)', '33.33% (1/3)')
$rounding = Read-BranchCoverageReport $third 'NeNeCommander.Application'
Assert-CoverageProof ($rounding.branchesCovered -eq 1 -and $rounding.branchesTotal -eq 3) 'collector-rounded condition percent retains exact counts'

[xml] $multiple = $fixture
$extra = $multiple.coverage.packages.package.CloneNode($true)
$extra.SetAttribute('name', 'NeNeCommander.Domain')
$null = $multiple.coverage.packages.AppendChild($extra)
$multiple.coverage.SetAttribute('lines-covered', '2')
$multiple.coverage.SetAttribute('lines-valid', '2')
$multiple.coverage.SetAttribute('branches-covered', '2')
$multiple.coverage.SetAttribute('branches-valid', '4')
$selected = Read-BranchCoverageReport $multiple.OuterXml 'NeNeCommander.Application'
Assert-CoverageProof ($selected.branchesTotal -eq 2 -and $selected.gaps.Count -eq 1) 'dependent package coverage is validated but not substituted for the owning package'

Assert-InvalidCoverage 'absent package' { param($x) $x.coverage.packages.package.SetAttribute('name', 'Other') } 'Expected exactly one package'
Assert-InvalidCoverage 'duplicate package' { param($x) $null = $x.coverage.packages.AppendChild($x.coverage.packages.package.CloneNode($true)) } 'duplicate coverage package'
Assert-InvalidCoverage 'blank package' { param($x) $x.coverage.packages.package.SetAttribute('name', '') } 'Missing or duplicate coverage package'
Assert-InvalidCoverage 'empty classes' { param($x) $x.coverage.packages.package.classes.RemoveAll() } 'Empty coverage package'
Assert-InvalidCoverage 'missing source' { param($x) $x.coverage.packages.package.classes.class.SetAttribute('filename', '') } 'class identity'
Assert-InvalidCoverage 'duplicate class' { param($x) $null = $x.coverage.packages.package.classes.AppendChild($x.coverage.packages.package.classes.class.CloneNode($true)) } 'class identity'
Assert-InvalidCoverage 'duplicate line' { param($x) $null = $x.coverage.packages.package.classes.class.lines.AppendChild($x.coverage.packages.package.classes.class.lines.line.CloneNode($true)) } 'line identity'
Assert-InvalidCoverage 'zero source line' { param($x) $x.coverage.packages.package.classes.class.lines.line.SetAttribute('number', '0') } 'line identity'
Assert-InvalidCoverage 'negative hits' { param($x) $x.coverage.packages.package.classes.class.lines.line.SetAttribute('hits', '-1') } 'Invalid coverage count'
Assert-InvalidCoverage 'fractional hits' { param($x) $x.coverage.packages.package.classes.class.lines.line.SetAttribute('hits', '1.5') } 'Invalid coverage count'
Assert-InvalidCoverage 'overflow hits' { param($x) $x.coverage.packages.package.classes.class.lines.line.SetAttribute('hits', '999999999999999999999999') } 'Invalid coverage count'
Assert-InvalidCoverage 'unknown branch marker' { param($x) $x.coverage.packages.package.classes.class.lines.line.SetAttribute('branch', 'unknown') } 'branch marker'
Assert-InvalidCoverage 'missing conditions' { param($x) $x.coverage.packages.package.classes.class.lines.line.RemoveAttribute('condition-coverage') } 'condition counts'
Assert-InvalidCoverage 'covered exceeds total' { param($x) $x.coverage.packages.package.classes.class.lines.line.SetAttribute('condition-coverage', '150% (3/2)') } 'condition counts'
Assert-InvalidCoverage 'zero branch denominator' { param($x) $x.coverage.packages.package.classes.class.lines.line.SetAttribute('condition-coverage', '0% (0/0)') } 'condition counts'
Assert-InvalidCoverage 'false condition percent' { param($x) $x.coverage.packages.package.classes.class.lines.line.SetAttribute('condition-coverage', '100% (1/2)') } 'percentage/count mismatch'
Assert-InvalidCoverage 'nonbranch with counts' { param($x) $x.coverage.packages.package.classes.class.lines.line.SetAttribute('branch', 'False') } 'branch marker'
Assert-InvalidCoverage 'NaN rate' { param($x) $x.coverage.packages.package.SetAttribute('branch-rate', 'NaN') } 'Invalid coverage rate'
Assert-InvalidCoverage 'infinite rate' { param($x) $x.coverage.packages.package.SetAttribute('branch-rate', 'Infinity') } 'Invalid coverage rate'
Assert-InvalidCoverage 'out of range rate' { param($x) $x.coverage.packages.package.SetAttribute('branch-rate', '1.1') } 'Invalid coverage rate'
Assert-InvalidCoverage 'class rate mismatch' { param($x) $x.coverage.packages.package.classes.class.SetAttribute('branch-rate', '1') } 'rate/count mismatch'
Assert-InvalidCoverage 'package rate mismatch' { param($x) $x.coverage.packages.package.SetAttribute('branch-rate', '1') } 'rate/count mismatch'
Assert-InvalidCoverage 'root count mismatch' { param($x) $x.coverage.SetAttribute('branches-valid', '3') } 'Root coverage count mismatch'
Assert-InvalidCoverage 'root rate mismatch' { param($x) $x.coverage.SetAttribute('branch-rate', '1') } 'rate/count mismatch'
Assert-InvalidCoverage 'missing root count' { param($x) $x.coverage.RemoveAttribute('lines-valid') } 'Invalid coverage count'

foreach ($badXml in @('<coverage', '<wrong />', '<!DOCTYPE coverage [<!ENTITY x "test">]><coverage />')) {
    $failure = $null
    try { $null = Read-BranchCoverageReport $badXml 'NeNeCommander.Application' }
    catch { $failure = $_.Exception.Message }
    Assert-CoverageProof ($null -ne $failure) 'malformed root/XML/DTD refused'
}


$wiringPaths = @{
    gate = 'eng/check.ps1'; runner = 'eng/verify-coverage.ps1'; proof = 'eng/prove-gates.ps1';
    quality = '.github/workflows/quality.yml'; deep = '.github/workflows/security-deep-review.yml'
}
$wiring = @{}
foreach ($name in $wiringPaths.Keys) {
    $wiring[$name] = Get-Content -LiteralPath (Join-Path $RepositoryRoot $wiringPaths[$name]) -Raw
}
Assert-CoverageWiring $wiring
Assert-CoverageProof $true 'current canonical entry, proof and manual CI artifact steps are connected'
foreach ($name in @('gate', 'runner', 'proof', 'quality', 'deep')) {
    $broken = $wiring.Clone()
    $broken[$name] = ''
    $failure = $null
    try { Assert-CoverageWiring $broken }
    catch { $failure = $_.Exception.Message }
    Assert-CoverageProof ($null -ne $failure -and $failure.Contains("Coverage $name", [StringComparison]::Ordinal)) "$name disconnection is rejected by the conformance-owned check"
}
$broken = $wiring.Clone()
$broken.proof = $broken.proof.Replace('$Rule -eq ''All'' -or $Rule -eq ''QLT-008''', '$Rule -eq ''QLT-008''')
$failure = $null
try { Assert-CoverageWiring $broken }
catch { $failure = $_.Exception.Message }
Assert-CoverageProof ($null -ne $failure -and $failure.Contains('both All and QLT-008', [StringComparison]::Ordinal)) 'focused-only proof cannot silently remove full-gate proof'

$proofParent = [IO.Path]::GetFullPath((Join-Path $RepositoryRoot 'artifacts/coverage-proof'))
$proofRoot = Join-Path $proofParent ([Guid]::NewGuid().ToString('N'))
$null = New-Item -ItemType Directory -Path $proofRoot
$proofPassed = $false
try {
    $calls = [Collections.Generic.List[string]]::new()
    $summaries = @(Invoke-BranchCoverageCollection $proofRoot {
        param($project, $settings, $report)
        $calls.Add($project)
        $name = [IO.Path]::GetFileNameWithoutExtension($project).Replace('.Tests', '')
        $fixture.Replace('NeNeCommander.Application', $name) | Set-Content -LiteralPath $report -Encoding utf8
        return 0
    })
    Assert-CoverageProof ($calls.Count -eq 4 -and $summaries.Count -eq 4 -and
        @($summaries | Where-Object { $_.behaviorAcceptance -cne 'requires-review' }).Count -eq 0) 'all four packages collected once with no acceptance shortcut'
    Assert-CoverageProof (@(Get-ChildItem -LiteralPath (Split-Path $summaries[0].reportPath) -Filter '*.summary.json').Count -eq 4) 'reviewable summaries saved beside each raw report'

    foreach ($testCase in @('test-failure', 'missing-current', 'malformed-current')) {
        $failure = $null
        try {
            $null = Invoke-BranchCoverageCollection $proofRoot {
                param($project, $settings, $report)
                if ($testCase -ceq 'test-failure') {
                    $fixture.Replace('NeNeCommander.Application', 'NeNeCommander.Domain') | Set-Content -LiteralPath $report -Encoding utf8
                    return 1
                }
                if ($testCase -ceq 'malformed-current') {
                    '<coverage' | Set-Content -LiteralPath $report -Encoding utf8
                }
                return 0
            }
        }
        catch { $failure = $_.Exception.Message }
        $reason = switch ($testCase) {
            'test-failure' { 'coverage test run failed' }
            'missing-current' { 'did not produce a current coverage report' }
            'malformed-current' { 'Invalid coverage XML' }
        }
        Assert-CoverageProof ($null -ne $failure -and $failure.Contains($reason, [StringComparison]::Ordinal)) "$testCase refused without substituting earlier successful output: $failure"
    }

    $script:partialReport = $null
    $failure = $null
    try {
        $null = Invoke-BranchCoverageCollection $proofRoot {
            param($project, $settings, $report)
            if ([IO.Path]::GetFileName($project) -ceq 'NeNeCommander.Domain.Tests.csproj') {
                $script:partialReport = $report
                $fixture.Replace('NeNeCommander.Application', 'NeNeCommander.Domain') | Set-Content -LiteralPath $report -Encoding utf8
                return 0
            }
            return 1
        }
    }
    catch { $failure = $_.Exception.Message }
    $partialSummary = [IO.Path]::ChangeExtension($script:partialReport, 'summary.json')
    Assert-CoverageProof ($null -ne $failure -and $failure.Contains('Application coverage test run failed', [StringComparison]::Ordinal) -and
        (Test-Path -LiteralPath $script:partialReport -PathType Leaf) -and
        (Test-Path -LiteralPath $partialSummary -PathType Leaf)) 'a later owning-project failure preserves earlier raw measurement and review-required summary'

    $proofPassed = $true
    Write-Host "PASS: $script:proofCount coverage-tool proofs; no product suite executed."
}
finally {
    if ($proofPassed) {
        $resolved = [IO.Path]::GetFullPath((Resolve-Path -LiteralPath $proofRoot).Path)
        if ($resolved -cne [IO.Path]::GetFullPath($proofRoot) -or
            -not $resolved.StartsWith($proofParent + [IO.Path]::DirectorySeparatorChar, [StringComparison]::OrdinalIgnoreCase)) {
            throw 'Refusing cleanup outside the exact coverage proof root.'
        }
        Remove-Item -LiteralPath $resolved -Recurse -Force
    }
    else { Write-Host "Coverage proof fixture retained: $proofRoot" }
}
