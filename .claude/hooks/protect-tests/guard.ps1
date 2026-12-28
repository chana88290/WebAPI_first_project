# guard.ps1 - runs BEFORE Claude edits or writes a file.
# Decides: allow (exit 0), block (exit 2), or ask the user (JSON "ask").
try {
    $ErrorActionPreference = 'Stop'
    [Console]::InputEncoding = [System.Text.Encoding]::UTF8
    $data = [Console]::In.ReadToEnd() | ConvertFrom-Json

    $path = $data.tool_input.file_path
    if (-not $path) { $path = $data.tool_input.notebook_path }
    if (-not $path) { exit 0 }

    if (-not [System.IO.Path]::IsPathRooted($path)) { $path = Join-Path $data.cwd $path }
    $full = [System.IO.Path]::GetFullPath($path)

    $root     = [System.IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..\..\..'))
    $hookDir  = (Join-Path $root '.claude\hooks\protect-tests') + '\'
    $testDir  = (Join-Path $root 'TestProject') + '\'
    $listFile = Join-Path $hookDir 'in-progress.txt'
    $settings = @(
        (Join-Path $root '.claude\settings.json'),
        (Join-Path $root '.claude\settings.local.json')
    )

    # Is this path in git (index or last commit)? Case-insensitive. If git fails, throw (block).
    function Test-InGit($gitPath) {
        $ErrorActionPreference = 'Continue'
        $found = & git -C $root ls-files --with-tree=HEAD -- ":(literal,icase)$gitPath" 2>$null
        if ($LASTEXITCODE -ne 0) { throw "git check failed" }
        return [bool]$found
    }

    # 1. Hook files and settings: ask the user
    if ($full.StartsWith($hookDir, 'OrdinalIgnoreCase') -or ($settings -contains $full)) {
        @{ hookSpecificOutput = @{
            hookEventName            = 'PreToolUse'
            permissionDecision       = 'ask'
            permissionDecisionReason = 'This file belongs to the protect-tests hook. The user must approve.'
        } } | ConvertTo-Json -Compress
        exit 0
    }

    # 2. Not a test file, or build output: allow
    if (-not $full.StartsWith($testDir, 'OrdinalIgnoreCase')) { exit 0 }
    $rel = $full.Substring($testDir.Length)
    if ($rel -match '^(bin|obj)\\') { exit 0 }

    # 3. File not on disk
    if (-not (Test-Path -LiteralPath $full)) {
        Get-Command git | Out-Null
        $gitPath = 'TestProject/' + ($rel -replace '\\', '/')
        if (Test-InGit $gitPath) {
            [Console]::Error.WriteLine("Test file '$rel' was deleted but is in git, so it is a locked test. Do not recreate it. Tell the user.")
            exit 2
        }
        if ($data.tool_name -eq 'Write') {
            Add-Content -LiteralPath $listFile -Value $full -Encoding UTF8
        }
        exit 0
    }

    # 4. Test still in progress: allow
    if (Test-Path -LiteralPath $listFile) {
        $list = Get-Content -LiteralPath $listFile -Encoding UTF8
        if ($list -contains $full) { exit 0 }
    }

    # 5. Locked test: block
    [Console]::Error.WriteLine("Test file '$rel' is locked because it already passed. Fix the production code, not the test, or tell the user which test fails.")
    exit 2
}
catch {
    # Any error: block (fail closed)
    [Console]::Error.WriteLine("protect-tests guard failed, so the change is blocked: $($_.Exception.Message)")
    exit 2
}
