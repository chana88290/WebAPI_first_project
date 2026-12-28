# guard-shell.ps1 - runs BEFORE Claude runs a shell command.
# Asks the user when a command may change tests, hook files or settings.
try {
    $ErrorActionPreference = 'Stop'
    [Console]::InputEncoding = [System.Text.Encoding]::UTF8
    $data = [Console]::In.ReadToEnd() | ConvertFrom-Json

    $cmd = $data.tool_input.command
    if (-not $cmd) { exit 0 }

    $root      = [System.IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..\..\..'))
    $testDir   = (Join-Path $root 'TestProject') + '\'
    $claudeDir = (Join-Path $root '.claude') + '\'

    # Is the current folder inside TestProject or .claude (hook folder and settings)?
    $cwdSensitive = $false
    if ($data.cwd) {
        $cwd = [System.IO.Path]::GetFullPath($data.cwd).TrimEnd('\') + '\'
        $cwdSensitive = $cwd.StartsWith($testDir, 'OrdinalIgnoreCase') -or
                        $cwd.StartsWith($claudeDir, 'OrdinalIgnoreCase')
    }

    # Remove redirections that do not write a file: 2>&1, >$null, 2>/dev/null, *>NUL
    $clean = $cmd -replace '\d?>&\d', ''
    $clean = $clean -replace '[\d*]?>>?\s*(\$null|/dev/null|NUL)\b', ''

    $sensitive = 'TestProject|protect-tests|in-progress\.txt|\.claude[\\/]settings'
    $writes    = '>|\b(Set-Content|Add-Content|Out-File|Clear-Content|New-Item|Remove-Item|Copy-Item|Move-Item|Rename-Item|Tee-Object|sc|ac|ni|ri|cpi|mi|rni|cp|mv|rm|del|erase|rd|rmdir|copy|move|ren|tee|xcopy|robocopy|mklink)\b|\bsed\b.*\s-i|WriteAll|\.Write\('
    $gitWrite  = '\bgit\b.*\b(checkout|restore|reset|stash|clean|apply|rm)\b'
    $gitCommit = '\bgit\b.*\bcommit\b'
    $newBranch = '^\s*git\s+(checkout\s+-b|switch\s+-c)\s+[\w./-]+\s*$'
    $format    = '\bdotnet\s+format\b'

    # Was an existing (committed) test changed, deleted or renamed?
    # Same rules as report-tests.ps1. If git fails: $true, so the user is asked.
    function Test-TestsChanged {
        $ErrorActionPreference = 'Continue'
        $status = & git -C $root -c core.quotepath=false status --porcelain=v1 -- TestProject 2>$null
        if ($LASTEXITCODE -ne 0) { return $true }
        $changed = @($status | Where-Object {
            $_ -notmatch '^(\?\?|A)' -and $_ -match '\.cs' -and $_ -notmatch 'TestProject/(bin|obj)/'
        })
        return ($changed.Count -gt 0)
    }

    $reason = $null
    if (($cwdSensitive -or $clean -match $sensitive) -and $clean -match $writes) {
        $reason = 'This command may change tests, hook files or settings.'
    }
    elseif ($clean -match $gitWrite -and $clean -notmatch $newBranch) {
        $reason = 'This git command may change files.'
    }
    elseif ($clean -match $gitCommit -and (Test-TestsChanged)) {
        $reason = 'An existing test was changed, deleted or renamed. After the commit, the report will not show it.'
    }
    elseif ($clean -match $format) {
        $reason = 'dotnet format can rewrite test files.'
    }

    if ($reason) {
        @{ hookSpecificOutput = @{
            hookEventName            = 'PreToolUse'
            permissionDecision       = 'ask'
            permissionDecisionReason = "protect-tests: $reason The user must approve."
        } } | ConvertTo-Json -Compress
    }
    exit 0
}
catch {
    [Console]::Error.WriteLine("protect-tests shell guard failed, so the command is blocked: $($_.Exception.Message)")
    exit 2
}
