# lock.ps1 - runs AFTER Claude runs a shell command.
# If "dotnet test" passed, the new tests it covered are locked (removed from in-progress.txt).
try {
    $ErrorActionPreference = 'Stop'
    [Console]::InputEncoding = [System.Text.Encoding]::UTF8
    $data = [Console]::In.ReadToEnd() | ConvertFrom-Json

    $cmd = $data.tool_input.command
    if (-not $cmd -or $cmd -notmatch '\bdotnet\s+test\b') { exit 0 }

    $listFile = Join-Path $PSScriptRoot 'in-progress.txt'
    if (-not (Test-Path -LiteralPath $listFile)) { exit 0 }
    $list = @(Get-Content -LiteralPath $listFile -Encoding UTF8 | Where-Object { $_.Trim() })
    if ($list.Count -eq 0) { exit 0 }

    # The command's output, as text
    $output = $data.tool_response
    if ($output -isnot [string]) { $output = $output | ConvertTo-Json -Depth 5 }

    # Lock only if the tests passed
    if ($output -notmatch 'Passed!' -or $output -match 'Failed!') { exit 0 }

    if ($cmd -match '--filter\s+("([^"]*)"|''([^'']*)''|(\S+))') {
        # With --filter: lock only the tests whose class name appears in the filter
        $filter = $Matches[2] + $Matches[3] + $Matches[4]
        $keep = @($list | Where-Object {
            $class = [System.IO.Path]::GetFileNameWithoutExtension($_)
            $filter.IndexOf($class, [StringComparison]::OrdinalIgnoreCase) -lt 0
        })
    }
    else {
        # Without --filter: lock all of them
        $keep = @()
    }

    if ($keep.Count -eq 0) {
        [System.IO.File]::WriteAllText($listFile, '')   # truly empty file (0 bytes)
    }
    else {
        Set-Content -LiteralPath $listFile -Value $keep -Encoding UTF8
    }
    exit 0
}
catch {
    [Console]::Error.WriteLine("protect-tests lock failed, nothing was locked: $($_.Exception.Message)")
    exit 1
}
