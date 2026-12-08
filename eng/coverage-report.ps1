Set-StrictMode -Version Latest

function Read-CoverageCount {
    param([string] $Text, [string] $Field)
    [long] $value = 0
    if ($Text -cnotmatch '^[0-9]+$' -or
        -not [long]::TryParse($Text, [Globalization.NumberStyles]::None,
            [Globalization.CultureInfo]::InvariantCulture, [ref] $value)) {
        throw "[QLT-008] Invalid coverage count '$Field'."
    }
    return $value
}

function Assert-CoverageRate {
    param([string] $Text, [long] $Covered, [long] $Total, [string] $Field)
    [double] $rate = 0
    if (-not [double]::TryParse($Text, [Globalization.NumberStyles]::Float,
            [Globalization.CultureInfo]::InvariantCulture, [ref] $rate) -or
        -not [double]::IsFinite($rate) -or $rate -lt 0 -or $rate -gt 1) {
        throw "[QLT-008] Invalid coverage rate '$Field'."
    }
    $expected = if ($Total -eq 0) { 1.0 } else { $Covered / [double] $Total }
    if ([Math]::Abs($rate - $expected) -gt 0.000000001) {
        throw "[QLT-008] Coverage rate/count mismatch '$Field'."
    }
    return $rate
}

function Read-BranchCoverageReport {
    param([string] $XmlText, [string] $Package)
    $settings = [Xml.XmlReaderSettings]::new()
    $settings.DtdProcessing = [Xml.DtdProcessing]::Prohibit
    $settings.XmlResolver = $null
    $reader = [Xml.XmlReader]::Create([IO.StringReader]::new($XmlText), $settings)
    try {
        $document = [Xml.XmlDocument]::new()
        $document.XmlResolver = $null
        $document.Load($reader)
    }
    catch [Xml.XmlException] { throw "[QLT-008] Invalid coverage XML: $($_.Exception.Message)" }
    finally { $reader.Dispose() }
    $root = $document.DocumentElement
    if ($null -eq $root -or $root.Name -cne 'coverage' -or $root.NamespaceURI.Length -ne 0) {
        throw '[QLT-008] Expected one Cobertura coverage root.'
    }
    $packages = @($root.SelectNodes('packages/package'))
    $names = [Collections.Generic.HashSet[string]]::new([StringComparer]::Ordinal)
    $selected = $null
    [long] $allLines = 0
    [long] $allLinesCovered = 0
    [long] $allBranches = 0
    [long] $allBranchesCovered = 0

    foreach ($entry in $packages) {
        $name = $entry.GetAttribute('name')
        if ([string]::IsNullOrWhiteSpace($name) -or -not $names.Add($name)) {
            throw '[QLT-008] Missing or duplicate coverage package.'
        }
        $classes = @($entry.SelectNodes('classes/class'))
        if ($classes.Count -eq 0) { throw "[QLT-008] Empty coverage package '$name'." }
        $classKeys = [Collections.Generic.HashSet[string]]::new([StringComparer]::Ordinal)
        $gaps = [Collections.Generic.List[object]]::new()
        [long] $lines = 0
        [long] $linesCovered = 0
        [long] $branches = 0
        [long] $branchesCovered = 0
        foreach ($class in $classes) {
            $className = $class.GetAttribute('name')
            $file = $class.GetAttribute('filename')
            if ([string]::IsNullOrWhiteSpace($className) -or [string]::IsNullOrWhiteSpace($file) -or
                -not $classKeys.Add("$file|$className")) {
                throw '[QLT-008] Missing or duplicate coverage class identity.'
            }
            $lineNumbers = [Collections.Generic.HashSet[long]]::new()
            [long] $classLines = 0
            [long] $classLinesCovered = 0
            [long] $classBranches = 0
            [long] $classBranchesCovered = 0
            foreach ($line in $class.SelectNodes('lines/line')) {
                $number = Read-CoverageCount $line.GetAttribute('number') 'line number'
                $hits = Read-CoverageCount $line.GetAttribute('hits') 'line hits'
                if ($number -eq 0 -or -not $lineNumbers.Add($number)) {
                    throw '[QLT-008] Missing or duplicate coverage line identity.'
                }
                $classLines++
                if ($hits -gt 0) { $classLinesCovered++ }
                [long] $covered = 0
                [long] $total = 0
                $branch = $line.GetAttribute('branch')
                if ($branch -ieq 'true') {
                    $condition = [regex]::Match($line.GetAttribute('condition-coverage'),
                        '^([0-9]+(?:\.[0-9]+)?)% \(([0-9]+)/([0-9]+)\)$')
                    if (-not $condition.Success) { throw '[QLT-008] Invalid branch condition counts.' }
                    $covered = Read-CoverageCount $condition.Groups[2].Value 'covered branches'
                    $total = Read-CoverageCount $condition.Groups[3].Value 'total branches'
                    if ($total -eq 0 -or $covered -gt $total) {
                        throw '[QLT-008] Invalid branch condition counts.'
                    }
                    $percent = [double]::Parse($condition.Groups[1].Value,
                        [Globalization.CultureInfo]::InvariantCulture)
                    if ($percent -gt 100 -or [Math]::Abs($percent - (100.0 * $covered / $total)) -gt 0.00501) {
                        throw '[QLT-008] Branch percentage/count mismatch.'
                    }
                    $classBranches += $total
                    $classBranchesCovered += $covered
                }
                elseif ($branch -ine 'false' -or $line.HasAttribute('condition-coverage')) {
                    throw '[QLT-008] Invalid coverage branch marker.'
                }
                if ($hits -eq 0 -or $covered -lt $total) {
                    $gaps.Add([ordered]@{ file = $file; type = $className; line = $number;
                        hits = $hits; branchesCovered = $covered; branchesTotal = $total })
                }
            }
            $null = Assert-CoverageRate $class.GetAttribute('line-rate') $classLinesCovered $classLines "$className lines"
            $null = Assert-CoverageRate $class.GetAttribute('branch-rate') $classBranchesCovered $classBranches "$className branches"
            $lines += $classLines
            $linesCovered += $classLinesCovered
            $branches += $classBranches
            $branchesCovered += $classBranchesCovered
        }
        if ($lines -eq 0) { throw "[QLT-008] Empty measured coverage package '$name'." }
        $lineRate = Assert-CoverageRate $entry.GetAttribute('line-rate') $linesCovered $lines "$name lines"
        $branchRate = Assert-CoverageRate $entry.GetAttribute('branch-rate') $branchesCovered $branches "$name branches"
        if ($name -ceq $Package) {
            $selected = [ordered]@{ schemaVersion = 1; package = $name; measurement = 'complete';
                behaviorAcceptance = 'requires-review'; lineRate = $lineRate; branchRate = $branchRate;
                linesCovered = $linesCovered; linesTotal = $lines; branchesCovered = $branchesCovered;
                branchesTotal = $branches; gaps = $gaps.ToArray() }
        }
        $allLines += $lines
        $allLinesCovered += $linesCovered
        $allBranches += $branches
        $allBranchesCovered += $branchesCovered
    }
    if ($null -eq $selected) { throw "[QLT-008] Expected exactly one package named '$Package'." }
    $counts = @{
        'lines-covered' = $allLinesCovered; 'lines-valid' = $allLines;
        'branches-covered' = $allBranchesCovered; 'branches-valid' = $allBranches
    }
    foreach ($attribute in $counts.Keys) {
        if ((Read-CoverageCount $root.GetAttribute($attribute) $attribute) -ne $counts[$attribute]) {
            throw "[QLT-008] Root coverage count mismatch '$attribute'."
        }
    }
    $null = Assert-CoverageRate $root.GetAttribute('line-rate') $allLinesCovered $allLines 'report lines'
    $null = Assert-CoverageRate $root.GetAttribute('branch-rate') $allBranchesCovered $allBranches 'report branches'
    return $selected
}

function Invoke-BranchCoverageCollection {
    param([string] $RepositoryRoot, [scriptblock] $RunTest)
    $artifactRoot = Join-Path $RepositoryRoot 'artifacts/coverage'
    $runRoot = Join-Path $artifactRoot ([Guid]::NewGuid().ToString('N'))
    # A new directory per invocation prevents reuse of a prior successful report.
    $null = New-Item -ItemType Directory -Path $runRoot
    $settingsPath = Join-Path $RepositoryRoot 'eng/coverage.settings'
    $summaries = [Collections.Generic.List[object]]::new()
    foreach ($name in @('Domain', 'Application', 'Infrastructure.Windows', 'Presentation.WinUI')) {
        $package = "NeNeCommander.$name"
        $projectPath = Join-Path $RepositoryRoot "tests/$package.Tests/$package.Tests.csproj"
        $reportPath = Join-Path $runRoot ($name.ToLowerInvariant() + '.cobertura.xml')
        $exitCode = & $RunTest $projectPath $settingsPath $reportPath
        if ($exitCode -isnot [int] -or $exitCode -ne 0) {
            throw "[QLT-008] $name coverage test run failed."
        }
        if (-not (Test-Path -LiteralPath $reportPath -PathType Leaf)) {
            throw "[QLT-008] $name did not produce a current coverage report."
        }
        $summary = Read-BranchCoverageReport ([IO.File]::ReadAllText($reportPath)) $package
        $summary['reportPath'] = $reportPath
        $summaryPath = [IO.Path]::ChangeExtension($reportPath, 'summary.json')
        $summary | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath $summaryPath -Encoding utf8
        $summaries.Add($summary)
        Write-Host ("MEASURED: {0} branch coverage {1:P2}; {2} uncovered source locations. Review: {3}" -f
            $name, $summary.branchRate, $summary.gaps.Count, $summaryPath)
    }
    return $summaries.ToArray()
}

function Get-CoverageArtifactStep {
    return @'
      - name: Preserve coverage evidence
        if: always()
        uses: actions/upload-artifact@cf430e030ddbb5b0abf93d22962f4752f3646cd9 # v7.0.2
        with:
          name: coverage
          path: artifacts/coverage/
          if-no-files-found: ignore
          retention-days: 30
'@
}

function Assert-CoverageWiring {
    param([hashtable] $Files)
    $patterns = @{
        gate = '(?m)^\s*& pwsh -NoProfile -File \(Join-Path \$PSScriptRoot ''verify-coverage.ps1''\) -RepositoryRoot \$root\s*$'
        runner = '(?m)^\$null = Invoke-BranchCoverageCollection -RepositoryRoot \$root -RunTest \{\s*$'
        proof = '(?m)^\s*& pwsh -NoProfile -File \(Join-Path \$root ''eng/prove-coverage.ps1''\) -RepositoryRoot \$root\s*$'
    }
    foreach ($name in $patterns.Keys) {
        if (-not $Files.ContainsKey($name) -or $Files[$name] -cnotmatch $patterns[$name]) {
            throw "[QLT-008] Coverage $name wiring is missing."
        }
    }
    if ($Files.proof -cnotmatch '\$Rule -eq ''All'' -or \$Rule -eq ''QLT-008''') {
        throw '[QLT-008] Coverage proof must run in both All and QLT-008 scope.'
    }
    $step = (Get-CoverageArtifactStep).Replace("`r`n", "`n")
    foreach ($name in @('quality', 'deep')) {
        if (-not $Files.ContainsKey($name) -or
            -not $Files[$name].Replace("`r`n", "`n").Contains($step, [StringComparison]::Ordinal)) {
            throw "[QLT-008] Coverage $name artifact retention is missing."
        }
    }
}
