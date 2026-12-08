[CmdletBinding()]
param(
    [Parameter()]
    [string] $RepositoryRoot = (Split-Path -Parent $PSScriptRoot)
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'coverage-report.ps1')

$root = [IO.Path]::GetFullPath($RepositoryRoot)
$null = Invoke-BranchCoverageCollection -RepositoryRoot $root -RunTest {
    param($projectPath, $settingsPath, $reportPath)
    & dotnet test --project $projectPath --configuration Release --no-build --no-restore -- `
        --coverage `
        --coverage-settings $settingsPath `
        --coverage-output-format cobertura `
        --coverage-output $reportPath | Out-Host
    return $LASTEXITCODE
}
Write-Host 'Coverage collection and report integrity verified. Behavioral acceptance requires the QLT-008 gap review; no percentage certifies it.'
