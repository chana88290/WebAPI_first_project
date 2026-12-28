# report-tests.ps1 - runs when Claude finishes a reply (Stop).
# Only reports: committed tests that changed or were deleted, and tests not locked yet.
try {
    $ErrorActionPreference = 'Stop'
    [Console]::OutputEncoding = [System.Text.Encoding]::UTF8
    $null = [Console]::In.ReadToEnd()

    $root     = [System.IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..\..\..'))
    $listFile = Join-Path $PSScriptRoot 'in-progress.txt'
    $lines    = @()

    # 1. Committed tests that were changed, deleted or renamed
    #    Skipped: untracked (??) and staged-new (A) files, which are new tests.
    $ErrorActionPreference = 'Continue'
    $status = & git -C $root -c core.quotepath=false status --porcelain=v1 -- TestProject 2>$null
    $gitOk  = ($LASTEXITCODE -eq 0)
    $ErrorActionPreference = 'Stop'

    if (-not $gitOk) {
        $lines += 'Could not run git, so changed tests were not checked.'
    }
    else {
        $changed = @($status | Where-Object {
            $_ -notmatch '^(\?\?|A)' -and $_ -match '\.cs' -and $_ -notmatch 'TestProject/(bin|obj)/'
        })
        if ($changed.Count -gt 0) {
            $lines += 'Committed tests that were changed or deleted:'
            $lines += $changed | ForEach-Object { "  $_" }
        }
    }

    # 2. Tests still in progress (not locked yet)
    if (Test-Path -LiteralPath $listFile) {
        $open = @(Get-Content -LiteralPath $listFile -Encoding UTF8 | Where-Object { $_.Trim() })
        if ($open.Count -gt 0) {
            $lines += 'Tests not locked yet (still in in-progress.txt):'
            $lines += $open | ForEach-Object {
                if ($_.StartsWith($root, [StringComparison]::OrdinalIgnoreCase)) {
                    '  ' + $_.Substring($root.Length).TrimStart('\')
                }
                else {
                    "  $_"
                }
            }
        }
    }

    if ($lines.Count -gt 0) {
        @{ systemMessage = "protect-tests report:`n" + ($lines -join "`n") } | ConvertTo-Json -Compress
    }
    exit 0
}
catch {
    @{ systemMessage = "protect-tests report failed: $($_.Exception.Message)" } | ConvertTo-Json -Compress
    exit 0
}
