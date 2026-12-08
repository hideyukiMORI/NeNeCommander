[CmdletBinding()]
param(
    [Parameter(Mandatory)][ValidateRange(1, 2147483647)][int] $Number,
    [Parameter(Mandatory)][ValidatePattern('\A[0-9a-f]{40}\z')][string] $ExpectedHead,
    [switch] $Execute
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'merge-pr-policy.ps1')
$apiRoot = 'repos/hideyukiMORI/NeNeCommander'

function Invoke-GitHubJson {
    param([Parameter(Mandatory)][string[]] $Arguments, [string] $InputJson)

    $cliArguments = @('api', '--hostname', 'github.com') + $Arguments
    $output = if ($PSBoundParameters.ContainsKey('InputJson')) {
        $InputJson | & gh @cliArguments
    }
    else { & gh @cliArguments }
    if ($LASTEXITCODE -ne 0) { throw "GitHub request failed with exit code $LASTEXITCODE." }
    $parsed = ($output -join "`n") | ConvertFrom-Json -AsHashtable -Depth 100 -NoEnumerate
    if ($null -eq $parsed) { throw 'GitHub returned no JSON object.' }
    return ,$parsed
}

function Get-MergeSnapshot {
    $pr = Invoke-GitHubJson -Arguments @("$apiRoot/pulls/$Number")
    $issueNumber = Get-CommitSubjectIssue -Subject $pr.title
    $commits = Invoke-GitHubJson -Arguments @("$apiRoot/pulls/$Number/commits?per_page=100", '--paginate', '--slurp')
    $checkPages = Invoke-GitHubJson -Arguments @("$apiRoot/commits/$ExpectedHead/check-runs?per_page=100&filter=latest", '--paginate', '--slurp')
    $checks = @(foreach ($page in $checkPages) { $page.check_runs })
    if (@($checkPages).Count -lt 1 -or $checks.Count -ne $checkPages[0].total_count) {
        throw 'The complete current check-run list was not obtained.'
    }
    $statuses = Invoke-GitHubJson -Arguments @("$apiRoot/commits/$ExpectedHead/statuses?per_page=100", '--paginate', '--slurp')
    $query = 'query($number:Int!, $endCursor:String) { repository(owner:"hideyukiMORI", name:"NeNeCommander") { pullRequest(number:$number) { reviewDecision reviewThreads(first:100, after:$endCursor) { nodes { isResolved } pageInfo { hasNextPage endCursor } } } } }'
    $reviewPages = Invoke-GitHubJson -Arguments @('graphql', '-f', "query=$query", '-F', "number=$Number", '--paginate', '--slurp')
    if (@($reviewPages).Count -lt 1) { throw 'Review pagination returned no page.' }
    foreach ($page in $reviewPages) {
        if ($page.Contains('errors') -or $null -eq $page.data.repository.pullRequest) {
            throw 'Review GraphQL response is incomplete.'
        }
    }
    $lastReview = $reviewPages[-1].data.repository.pullRequest
    return @{
        PullRequest = $pr
        Issue = Invoke-GitHubJson -Arguments @("$apiRoot/issues/$issueNumber")
        Repository = Invoke-GitHubJson -Arguments @($apiRoot)
        Rules = Invoke-GitHubJson -Arguments @("$apiRoot/rules/branches/main")
        Commits = @(foreach ($page in $commits) { foreach ($commit in $page) { $commit } })
        CheckRuns = $checks
        Statuses = @(foreach ($page in $statuses) { foreach ($status in $page) { $status } })
        ReviewThreads = @(foreach ($page in $reviewPages) { $page.data.repository.pullRequest.reviewThreads.nodes })
        ReviewDecision = $lastReview.reviewDecision
        ReviewsComplete = $lastReview.reviewThreads.pageInfo.hasNextPage -eq $false
    }
}

$read = { Get-MergeSnapshot }
$write = {
    param($payload)
    Invoke-GitHubJson -Arguments @('--method', 'PUT', "$apiRoot/pulls/$Number/merge", '--input', '-') `
        -InputJson ($payload | ConvertTo-Json -Compress)
}
$readback = {
    $pr = Invoke-GitHubJson -Arguments @("$apiRoot/pulls/$Number")
    $commit = if ($pr.merged -eq $true -and $pr.merge_commit_sha -cmatch '\A[0-9a-f]{40}\z') {
        Invoke-GitHubJson -Arguments @("$apiRoot/git/commits/$($pr.merge_commit_sha)")
    }
    else { @{} }
    return @{ PullRequest = $pr; Commit = $commit }
}

Invoke-GuardedMerge -Number $Number -ExpectedHead $ExpectedHead -ReadSnapshot $read `
    -WriteMerge $write -ReadMerged $readback -Execute:$Execute | ConvertTo-Json -Depth 8
