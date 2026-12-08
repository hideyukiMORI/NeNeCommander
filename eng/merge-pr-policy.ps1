# Pure policy and one-shot orchestration. External reads/writes are supplied by merge-pr.ps1.
. (Join-Path $PSScriptRoot 'git-conventions.ps1')

function Assert-MergeSnapshot {
    param([Parameter(Mandatory)][System.Collections.IDictionary] $Snapshot,
        [Parameter(Mandatory)][int] $Number, [Parameter(Mandatory)][string] $ExpectedHead)

    $repository = 'hideyukiMORI/NeNeCommander'
    $pr = $Snapshot.PullRequest
    if ($Number -lt 1 -or $ExpectedHead -cnotmatch '\A[0-9a-f]{40}\z') {
        throw 'A positive PR number and a lowercase 40-character expected head are required.'
    }
    if ($pr.number -ne $Number -or $pr.base.repo.full_name -cne $repository -or
        $pr.head.repo.full_name -cne $repository -or $pr.base.ref -cne 'main') {
        throw 'PR number, repository, same-repository head and main base must match the requested target.'
    }
    if ($pr.head.sha -cne $ExpectedHead) { throw 'PR head differs from the reviewed expected head.' }
    if ($pr.state -cne 'open' -or $pr.merged -ne $false -or $pr.draft -ne $false) {
        throw 'PR must be open, unmerged and Ready.'
    }
    $issue = Get-CommitSubjectIssue -Subject $pr.title
    $branch = [regex]::Match($pr.head.ref, '\A(?:feat|fix|docs|refactor|test|build|ci|chore)/(?<issue>[1-9][0-9]*)-[a-z0-9]+(?:-[a-z0-9]+)*\z')
    if (-not $branch.Success -or $branch.Groups['issue'].Value -cne $issue) {
        throw 'PR branch must follow GIT-002 and name the same primary Issue as the title.'
    }
    $disposition = Get-PullRequestIssue -Body $pr.body -Issue $issue
    if ([string]$Snapshot.Issue.number -cne $issue -or $Snapshot.Issue.Contains('pull_request')) {
        throw 'The primary Issue must resolve to that actual Issue, not a PR.'
    }
    if (@($Snapshot.Commits).Count -ne $pr.commits -or $pr.commits -lt 1 -or $pr.commits -gt 250) {
        throw 'The complete candidate commit list was not obtained (GitHub limit: 250).'
    }
    foreach ($commit in $Snapshot.Commits) {
        $subject = ([string]$commit.commit.message -split '\r?\n', 2)[0]
        $null = Get-CommitSubjectIssue -Subject $subject
    }
    $settings = $Snapshot.Repository
    if ($settings.full_name -cne $repository -or $settings.default_branch -cne 'main' -or
        $settings.allow_squash_merge -ne $true -or $settings.allow_merge_commit -ne $false -or
        $settings.allow_rebase_merge -ne $false -or $settings.delete_branch_on_merge -ne $false) {
        throw 'Repository must retain main, squash-only merging and branches after merge.'
    }
    $rules = @($Snapshot.Rules)
    foreach ($type in @('pull_request', 'deletion', 'non_fast_forward')) {
        if (@($rules | Where-Object type -CEQ $type).Count -lt 1) {
            throw "Main protection '$type' was not obtained."
        }
    }
    if (@($rules | Where-Object type -CEQ 'merge_queue').Count -ne 0) { throw 'Merge queues are outside this entry.' }
    foreach ($rule in @($rules | Where-Object type -CEQ 'pull_request')) {
        if ($rule.parameters.required_review_thread_resolution -ne $true -or
            @($rule.parameters.allowed_merge_methods).Count -ne 1 -or $rule.parameters.allowed_merge_methods[0] -cne 'squash') {
            throw 'Main PR protection must require resolved threads and squash-only integration.'
        }
    }
    if (-not $Snapshot.ReviewsComplete -or $Snapshot.ReviewDecision -cin @('CHANGES_REQUESTED', 'REVIEW_REQUIRED') -or
        @($Snapshot.ReviewThreads | Where-Object { $_.isResolved -ne $true }).Count -ne 0) {
        throw 'Review data is incomplete or contains required reviews, changes requested/unresolved threads.'
    }
    $completedNames = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::Ordinal)
    foreach ($check in $Snapshot.CheckRuns) {
        if ($check.head_sha -cne $ExpectedHead -or $check.status -cne 'completed' -or
            $check.conclusion -cnotin @('success', 'neutral', 'skipped')) {
            throw "Current check '$($check.name)' is incomplete or unsuccessful."
        }
        if ($check.conclusion -ceq 'success') { $null = $completedNames.Add([string]$check.name) }
    }
    $seenContexts = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::Ordinal)
    foreach ($status in $Snapshot.Statuses) {
        # GitHub returns statuses newest first. An older result cannot override the current context.
        if ($seenContexts.Add([string]$status.context)) {
            if ($status.state -cne 'success') { throw "Current status '$($status.context)' is unsuccessful." }
            $null = $completedNames.Add([string]$status.context)
        }
    }
    foreach ($rule in @($rules | Where-Object type -CEQ 'required_status_checks')) {
        foreach ($check in $rule.parameters.required_status_checks) {
            if (-not $completedNames.Contains([string]$check.context)) {
                throw "Required check '$($check.context)' has no successful current result."
            }
        }
    }
    if ($pr.mergeable -ne $true -or $pr.mergeable_state -cne 'clean') {
        throw 'GitHub has not confirmed the PR mergeable with its current protection.'
    }
    return [ordered]@{ Repository = $repository; Number = $Number; Head = $ExpectedHead;
        Base = $pr.base.sha; Branch = $pr.head.ref; Title = $pr.title; Body = $pr.body;
        Issue = $issue; IssueDisposition = $disposition; Method = 'squash'; State = 'planned' }
}

function Invoke-GuardedMerge {
    param([Parameter(Mandatory)][int] $Number, [Parameter(Mandatory)][string] $ExpectedHead,
        [Parameter(Mandatory)][scriptblock] $ReadSnapshot,
        [Parameter(Mandatory)][scriptblock] $WriteMerge,
        [Parameter(Mandatory)][scriptblock] $ReadMerged,
        [switch] $Execute)

    $plan = Assert-MergeSnapshot -Snapshot (& $ReadSnapshot) -Number $Number -ExpectedHead $ExpectedHead
    if (-not $Execute) { return $plan }
    $final = Assert-MergeSnapshot -Snapshot (& $ReadSnapshot) -Number $Number -ExpectedHead $ExpectedHead
    foreach ($field in @('Base', 'Branch', 'Title', 'Body', 'Issue', 'IssueDisposition')) {
        if ($final[$field] -cne $plan[$field]) { throw "PR $field changed after the first read; review the new plan." }
    }
    $payload = @{ sha = $ExpectedHead; merge_method = 'squash'; commit_title = $final.Title;
        commit_message = "$($final.IssueDisposition) #$($final.Issue)`n`nPR: https://github.com/$($final.Repository)/pull/$Number" }
    $response = $null
    $requestFailed = $false
    try { $response = & $WriteMerge $payload }
    catch { $requestFailed = $true }
    # A failed/timed-out mutation may already have taken effect. Read once; never resend it.
    try { $observed = & $ReadMerged }
    catch {
        $reportedCommit = if ($null -ne $response) { [string]$response.sha } else { 'unavailable' }
        throw "Merge request sent for PR $Number at $ExpectedHead; response commit: $reportedCommit. Readback failed. Inspect the PR; do not repeat the merge."
    }
    $pr = $observed.PullRequest
    $commit = $observed.Commit
    if ($pr.number -ne $Number -or $pr.base.repo.full_name -cne $final.Repository -or
        $pr.head.repo.full_name -cne $final.Repository -or $pr.base.ref -cne 'main' -or
        $pr.head.sha -cne $ExpectedHead -or $pr.merged -ne $true -or $pr.state -cne 'closed' -or
        $pr.merge_commit_sha -cnotmatch '\A[0-9a-f]{40}\z' -or $commit.sha -cne $pr.merge_commit_sha) {
        throw 'Merge completion is unconfirmed. Inspect this PR before any further mutation; do not repeat the merge.'
    }
    if (([string]$commit.message -split '\r?\n', 2)[0] -cne $final.Title -or
        @($commit.parents).Count -ne 1 -or $commit.parents[0].sha -cne $final.Base) {
        throw 'PR merged but commit subject/base differs from the reviewed plan; inspect main without rewriting it.'
    }
    if (-not $requestFailed -and ($response.merged -ne $true -or $response.sha -cne $commit.sha)) {
        throw 'Merge response disagrees with the observed commit; inspect the retained result.'
    }
    $final.State = 'merged'
    $final['MergeCommit'] = $commit.sha
    $final['RequestFailureResolvedByReadback'] = $requestFailed
    return $final
}
