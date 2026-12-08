[CmdletBinding()]
param([Parameter(Mandatory)][string] $MessageFile)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'git-conventions.ps1')

if (-not (Test-Path -LiteralPath $MessageFile -PathType Leaf)) {
    throw 'Commit message file does not exist.'
}
$subject = Get-Content -LiteralPath $MessageFile -TotalCount 1
if ([string]::IsNullOrEmpty($subject)) {
    throw 'Commit subject is missing.'
}
$null = Get-CommitSubjectIssue -Subject $subject
Write-Host 'Commit message convention passed.'
