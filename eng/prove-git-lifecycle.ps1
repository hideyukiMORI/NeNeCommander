[CmdletBinding()]
param()

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'merge-pr-policy.ps1')
$script:proofCount = 0
$head = 'a' * 40
$base = 'b' * 40
$merged = 'c' * 40

function Assert-Proof {
    param([bool] $Condition, [string] $Message)
    if (-not $Condition) { throw "Git lifecycle proof failed: $Message" }
}

function New-Snapshot {
    $body = (Get-PullRequestEvidenceFields | ForEach-Object {
        if ($_ -ceq 'Integration acceptance') { "${_}: ready" } else { "${_}: reviewed evidence" }
    }) -join "`n"
    return @{
        PullRequest = @{ number = 42; state = 'open'; merged = $false; draft = $false;
            title = 'docs(workflow): 統合の経路を揃える (#627)'; body = "$body`n`nCloses #627";
            head = @{ sha = $head; ref = 'docs/627-git-lifecycle'; repo = @{ full_name = 'hideyukiMORI/NeNeCommander' } };
            base = @{ sha = $base; ref = 'main'; repo = @{ full_name = 'hideyukiMORI/NeNeCommander' } };
            commits = 1; mergeable = $true; mergeable_state = 'clean' }
        Issue = @{ number = 627 }
        Repository = @{ full_name = 'hideyukiMORI/NeNeCommander'; default_branch = 'main';
            allow_squash_merge = $true; allow_merge_commit = $false; allow_rebase_merge = $false; delete_branch_on_merge = $false }
        Rules = @(@{ type = 'deletion' }, @{ type = 'non_fast_forward' },
            @{ type = 'pull_request'; parameters = @{ required_review_thread_resolution = $true; allowed_merge_methods = @('squash') } })
        Commits = @(@{ commit = @{ message = 'docs(workflow): 統合の経路を揃える (#627)' } })
        CheckRuns = @(); Statuses = @(); ReviewThreads = @(); ReviewDecision = $null; ReviewsComplete = $true
    }
}

function Assert-SnapshotRefused {
    param([string] $Name, [scriptblock] $Change, [string] $Reason)
    $snapshot = New-Snapshot
    & $Change $snapshot
    $message = $null
    try { $null = Assert-MergeSnapshot -Snapshot $snapshot -Number 42 -ExpectedHead $head }
    catch { $message = $_.Exception.Message }
    Assert-Proof ($null -ne $message -and $message.Contains($Reason, [StringComparison]::Ordinal)) "$Name refused for its intended reason: $message"
    $script:proofCount++
}

$plan = Assert-MergeSnapshot -Snapshot (New-Snapshot) -Number 42 -ExpectedHead $head
Assert-Proof ($plan.Issue -ceq '627' -and $plan.Number -eq 42 -and $plan.State -ceq 'planned') 'Issue and PR numbers remain distinct'
$script:proofCount++
$partial = New-Snapshot
$partial.PullRequest.body = $partial.PullRequest.body.Replace('Closes #627', 'Refs #627')
Assert-Proof ((Assert-MergeSnapshot -Snapshot $partial -Number 42 -ExpectedHead $head).IssueDisposition -ceq 'Refs') 'partial work retains its Issue'
$script:proofCount++

Assert-SnapshotRefused 'foreign repository' { param($s) $s.PullRequest.head.repo.full_name = 'other/repo' } 'repository'
Assert-SnapshotRefused 'foreign number' { param($s) $s.PullRequest.number = 43 } 'PR number'
Assert-SnapshotRefused 'foreign base' { param($s) $s.PullRequest.base.ref = 'other' } 'main base'
Assert-SnapshotRefused 'stale head' { param($s) $s.PullRequest.head.sha = 'd' * 40 } 'expected head'
Assert-SnapshotRefused 'draft' { param($s) $s.PullRequest.draft = $true } 'Ready'
Assert-SnapshotRefused 'closed' { param($s) $s.PullRequest.state = 'closed' } 'open'
Assert-SnapshotRefused 'already merged' { param($s) $s.PullRequest.merged = $true } 'unmerged'
Assert-SnapshotRefused 'English subject' { param($s) $s.PullRequest.title = 'docs: English only (#627)' } 'Japanese'
Assert-SnapshotRefused 'missing Issue' { param($s) $s.PullRequest.title = 'docs: 規約を揃える' } 'Issue number'
Assert-SnapshotRefused 'long subject' { param($s) $s.PullRequest.title = 'docs: ' + ('長' * 95) + ' (#627)' } '100 characters'
Assert-SnapshotRefused 'Unicode newline' { param($s) $s.PullRequest.title += [char]0x2028 + 'extra' } 'one logical line'
Assert-SnapshotRefused 'branch Issue mismatch' { param($s) $s.PullRequest.head.ref = 'docs/42-wrong' } 'same primary Issue'
Assert-SnapshotRefused 'main head' { param($s) $s.PullRequest.head.ref = 'main' } 'GIT-002'
Assert-SnapshotRefused 'body Issue mismatch' { param($s) $s.PullRequest.body = $s.PullRequest.body.Replace('Closes #627', 'Closes #42') } 'primary Closes'
Assert-SnapshotRefused 'additional closing reference' { param($s) $s.PullRequest.body += "`nFixes other/repo#9" } 'additional Issue-closing'
Assert-SnapshotRefused 'additional closing URL' { param($s) $s.PullRequest.body += "`nFixes https://github.com/other/repo/issues/9" } 'additional Issue-closing'
Assert-SnapshotRefused 'absent evidence' { param($s) $s.PullRequest.body = $s.PullRequest.body.Replace('Verification commands/results: reviewed evidence', 'Verification commands/results: ') } 'evidence field'
Assert-SnapshotRefused 'duplicate empty field' { param($s) $s.PullRequest.body += "`nPurpose:" } 'evidence field'
Assert-SnapshotRefused 'acceptance blocked' { param($s) $s.PullRequest.body = $s.PullRequest.body.Replace('acceptance: ready', 'acceptance: blocked') } 'Integration acceptance'
Assert-SnapshotRefused 'Issue is a PR' { param($s) $s.Issue.pull_request = @{} } 'actual Issue'
Assert-SnapshotRefused 'commit list truncated' { param($s) $s.PullRequest.commits = 2 } 'complete candidate commit list'
Assert-SnapshotRefused 'bad commit' { param($s) $s.Commits[0].commit.message = 'bad subject' } 'Conventional Commits'
Assert-SnapshotRefused 'auto branch deletion' { param($s) $s.Repository.delete_branch_on_merge = $true } 'retain main'
Assert-SnapshotRefused 'rebase enabled' { param($s) $s.Repository.allow_rebase_merge = $true } 'squash-only'
Assert-SnapshotRefused 'missing protection' { param($s) $s.Rules = @($s.Rules | Where-Object type -NE 'non_fast_forward') } 'non_fast_forward'
Assert-SnapshotRefused 'queue' { param($s) $s.Rules += @{ type = 'merge_queue' } } 'queues'
Assert-SnapshotRefused 'thread protection absent' { param($s) $s.Rules[2].parameters.required_review_thread_resolution = $false } 'resolved threads'
Assert-SnapshotRefused 'unresolved thread' { param($s) $s.ReviewThreads = @(@{ isResolved = $false }) } 'unresolved'
Assert-SnapshotRefused 'incomplete review pagination' { param($s) $s.ReviewsComplete = $false } 'incomplete'
Assert-SnapshotRefused 'required approval' { param($s) $s.ReviewDecision = 'REVIEW_REQUIRED' } 'required reviews'
Assert-SnapshotRefused 'changes requested' { param($s) $s.ReviewDecision = 'CHANGES_REQUESTED' } 'changes requested'
Assert-SnapshotRefused 'failed current check' { param($s) $s.CheckRuns = @(@{ head_sha = $head; name = 'check'; status = 'completed'; conclusion = 'failure' }) } 'unsuccessful'
Assert-SnapshotRefused 'pending current check' { param($s) $s.CheckRuns = @(@{ head_sha = $head; name = 'check'; status = 'in_progress'; conclusion = $null }) } 'incomplete'
Assert-SnapshotRefused 'wrong check head' { param($s) $s.CheckRuns = @(@{ head_sha = $base; name = 'check'; status = 'completed'; conclusion = 'success' }) } 'incomplete or unsuccessful'
Assert-SnapshotRefused 'failed status' { param($s) $s.Statuses = @(@{ context = 'legacy'; state = 'failure' }) } 'Current status'
Assert-SnapshotRefused 'missing required check' { param($s) $s.Rules += @{ type = 'required_status_checks'; parameters = @{ required_status_checks = @(@{ context = 'required' }) } } } 'Required check'
Assert-SnapshotRefused 'unknown mergeability' { param($s) $s.PullRequest.mergeable = $null } 'not confirmed'

$passing = New-Snapshot
$passing.CheckRuns = @(@{ head_sha = $head; name = 'required'; status = 'completed'; conclusion = 'success' })
$passing.Statuses = @(@{ context = 'legacy'; state = 'success' }, @{ context = 'legacy'; state = 'failure' })
$passing.Rules += @{ type = 'required_status_checks'; parameters = @{ required_status_checks = @(@{ context = 'required' }) } }
$null = Assert-MergeSnapshot -Snapshot $passing -Number 42 -ExpectedHead $head
$script:proofCount++

function New-MergedObservation {
    $s = New-Snapshot
    $s.PullRequest.state = 'closed'
    $s.PullRequest.merged = $true
    $s.PullRequest.merge_commit_sha = $merged
    return @{ PullRequest = $s.PullRequest; Commit = @{ sha = $merged; message = $s.PullRequest.title; parents = @(@{ sha = $base }) } }
}

function Invoke-OrchestrationProof {
    param([string] $Name, [switch] $Execute, [scriptblock] $ChangeFinal = {},
        [switch] $RequestFails, [scriptblock] $ChangeReadback = {}, [string] $Refusal,
        [int] $Writes = 0, [int] $Readbacks = 0)

    $observations = @{ Reads = 0; Writes = 0; Readbacks = 0; Payload = $null }
    $read = {
        $observations.Reads++
        $s = New-Snapshot
        if ($observations.Reads -eq 2) { & $ChangeFinal $s }
        return $s
    }
    $write = {
        param($payload)
        $observations.Writes++
        $observations.Payload = $payload
        if ($RequestFails) { throw 'Simulated transport failure after dispatch.' }
        return @{ merged = $true; sha = $merged }
    }
    $readback = {
        $observations.Readbacks++
        $result = New-MergedObservation
        & $ChangeReadback $result
        return $result
    }
    $failure = $null
    try { $result = Invoke-GuardedMerge -Number 42 -ExpectedHead $head -ReadSnapshot $read -WriteMerge $write -ReadMerged $readback -Execute:$Execute }
    catch { $failure = $_.Exception.Message }
    if ($Refusal) { Assert-Proof ($null -ne $failure -and $failure.Contains($Refusal, [StringComparison]::Ordinal)) "$Name refused for expected reason: $failure" }
    else { Assert-Proof ($null -eq $failure) "$Name succeeds: $failure" }
    Assert-Proof ($observations.Writes -eq $Writes -and $observations.Readbacks -eq $Readbacks) "$Name has exact write/readback counts"
    if ($Writes -eq 1) {
        Assert-Proof ($observations.Payload.sha -ceq $head -and $observations.Payload.merge_method -ceq 'squash' -and
            $observations.Payload.commit_title -ceq 'docs(workflow): 統合の経路を揃える (#627)') "$Name preserves expected head and title"
    }
    if (-not $Execute) { Assert-Proof ($observations.Reads -eq 1 -and $result.State -ceq 'planned') 'plan has one read and no mutations' }
    if ($Execute -and -not $Refusal) { Assert-Proof ($result.State -ceq 'merged' -and $result.RequestFailureResolvedByReadback -eq [bool]$RequestFails) "$Name confirms completion" }
    $script:proofCount++
}

Invoke-OrchestrationProof 'read-only plan'
Invoke-OrchestrationProof 'normal integration' -Execute -Writes 1 -Readbacks 1
Invoke-OrchestrationProof 'head race' -Execute -ChangeFinal { param($s) $s.PullRequest.head.sha = $base } -Refusal 'expected head'
Invoke-OrchestrationProof 'title race' -Execute -ChangeFinal { param($s) $s.PullRequest.title = 'docs: 別の判断を記録する (#627)' } -Refusal 'Title changed'
Invoke-OrchestrationProof 'body race' -Execute -ChangeFinal { param($s) $s.PullRequest.body += "`nChanged note." } -Refusal 'Body changed'
Invoke-OrchestrationProof 'base race' -Execute -ChangeFinal { param($s) $s.PullRequest.base.sha = 'd' * 40 } -Refusal 'Base changed'
Invoke-OrchestrationProof 'late unresolved review' -Execute -ChangeFinal { param($s) $s.ReviewThreads = @(@{ isResolved = $false }) } -Refusal 'unresolved'
Invoke-OrchestrationProof 'request error with confirmed merge' -Execute -RequestFails -Writes 1 -Readbacks 1
Invoke-OrchestrationProof 'request error with open PR' -Execute -RequestFails -Writes 1 -Readbacks 1 -ChangeReadback { param($s) $s.PullRequest.merged = $false } -Refusal 'unconfirmed'
Invoke-OrchestrationProof 'readback transport failure' -Execute -Writes 1 -Readbacks 1 -ChangeReadback { param($s) throw 'Simulated readback failure.' } -Refusal 'Readback failed'
Invoke-OrchestrationProof 'wrong merged subject' -Execute -Writes 1 -Readbacks 1 -ChangeReadback { param($s) $s.Commit.message = 'wrong' } -Refusal 'subject/base differs'
Invoke-OrchestrationProof 'wrong merged head' -Execute -Writes 1 -Readbacks 1 -ChangeReadback { param($s) $s.PullRequest.head.sha = $base } -Refusal 'unconfirmed'
Invoke-OrchestrationProof 'merge base raced at server' -Execute -Writes 1 -Readbacks 1 -ChangeReadback { param($s) $s.Commit.parents[0].sha = 'd' * 40 } -Refusal 'subject/base differs'

$template = Get-Content -LiteralPath (Join-Path $PSScriptRoot '../.github/pull_request_template.md') -Raw
foreach ($field in Get-PullRequestEvidenceFields) {
    Assert-Proof ([regex]::Matches($template, '(?m)^' + [regex]::Escape($field) + ':').Count -eq 1) "template mirrors $field"
}
$script:proofCount++
Write-Host "PASS: $script:proofCount Git lifecycle positive/negative proofs; no network, product tests or remote mutations."
