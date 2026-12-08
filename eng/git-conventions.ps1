# One subject grammar for the commit hook and the reviewed PR integration boundary.
function Get-CommitSubjectIssue {
    param([Parameter(Mandatory)][string] $Subject)

    if ($Subject -match '[\r\n\v\f\u0085\u2028\u2029]') {
        throw 'Commit subject must be one logical line.'
    }
    $pattern = '\A(?:feat|fix|docs|refactor|test|build|ci|chore)(?:\([a-z0-9][a-z0-9.-]*\))?!?: (?<description>.+) \(#(?<issue>[1-9][0-9]*)\)\z'
    $match = [regex]::Match($Subject, $pattern)
    if (-not $match.Success) {
        throw 'Commit subject must follow Conventional Commits and end with an Issue number.'
    }
    if ($Subject.Length -gt 100) {
        throw 'Commit subject must contain at most 100 characters.'
    }
    if ($match.Groups['description'].Value -notmatch '[\u3040-\u30ff\u3400-\u9fff]') {
        throw 'Commit description must contain Japanese text.'
    }
    return $match.Groups['issue'].Value
}

function Get-PullRequestEvidenceFields {
    return @('Purpose', 'Canonical path used', 'Rule IDs', 'Verification scope and reason',
        'Verification commands/results', 'Evidence reused (inputs unchanged)', 'Waivers',
        'Remaining risks and unfinished acceptance', 'Integration acceptance')
}

function Get-PullRequestIssue {
    param([Parameter(Mandatory)][string] $Body, [Parameter(Mandatory)][string] $Issue)

    $references = [regex]::Matches($Body, '(?m)^(?<kind>Closes|Refs) #(?<issue>[1-9][0-9]*)\r?$')
    if ($references.Count -ne 1 -or $references[0].Groups['issue'].Value -cne $Issue) {
        throw 'PR body must contain one primary Closes #Issue or Refs #Issue matching its title.'
    }
    $closing = [regex]::Matches($Body, '(?i)\b(?:close[sd]?|fix(?:e[sd])?|resolve[sd]?)\b:?[ \t]+((?:[\w.-]+/[\w.-]+)?#\d+|https?://\S+/(?:issues|pull)/\d+)')
    $expectedClosing = if ($references[0].Groups['kind'].Value -ceq 'Closes') { 1 } else { 0 }
    if ($closing.Count -ne $expectedClosing) {
        throw 'PR body contains an additional Issue-closing instruction.'
    }
    foreach ($field in Get-PullRequestEvidenceFields) {
        $values = [regex]::Matches($Body, '(?m)^' + [regex]::Escape($field) + ':[ \t]*(?<value>[^\r\n]*\S)[ \t]*\r?$')
        $labels = [regex]::Matches($Body, '(?m)^' + [regex]::Escape($field) + ':')
        if ($values.Count -ne 1 -or $labels.Count -ne 1) {
            throw "PR evidence field '$field' must appear once with its value on the same line."
        }
        if ($field -ceq 'Integration acceptance' -and $values[0].Groups['value'].Value.Trim() -cne 'ready') {
            throw 'Integration acceptance must be ready after the selected evidence and review are complete.'
        }
    }
    return $references[0].Groups['kind'].Value
}
