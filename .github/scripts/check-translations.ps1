param(
    [string] $LanguageDirectory = (Join-Path $PSScriptRoot '../../Glow/bin/x64/Release/g_langs')
)

$ErrorActionPreference = 'Stop'

function Read-Translation([System.IO.FileInfo] $File) {
    $entries = [System.Collections.Generic.Dictionary[string, string]]::new([StringComparer]::OrdinalIgnoreCase)
    $section = $null
    $lineNumber = 0
    foreach ($rawLine in Get-Content -LiteralPath $File.FullName) {
        $lineNumber++
        $line = $rawLine.Trim()
        if (-not $line -or $line.StartsWith(';') -or $line.StartsWith('#')) { continue }
        if ($line -match '^\[([^\]]+)\]$') {
            $section = $Matches[1].Trim()
            continue
        }

        $separator = $line.IndexOf('=')
        if (-not $section -or $separator -lt 1) {
            throw "$($File.Name):$lineNumber is not a key within an INI section."
        }
        $key = "[$section] $($line.Substring(0, $separator).Trim())"
        if ($entries.ContainsKey($key)) {
            throw "$($File.Name):$lineNumber contains a duplicate key: $key"
        }

        $value = $line.Substring($separator + 1)
        # Ignore escaped braces; compare the sets of .NET composite-format indices.
        $indices = foreach ($match in [regex]::Matches($value, '\{\{|\}\}|\{(?<index>[0-9]+)(?:\s*,\s*-?[0-9]+)?(?::[^{}]*)?\}')) {
            if ($match.Groups['index'].Success) { [int] $match.Groups['index'].Value }
        }
        $entries.Add($key, (($indices | Sort-Object -Unique) -join ','))
    }
    if ($entries.Count -eq 0) { throw "$($File.Name) has no translation keys." }
    return ,$entries
}

$english = Get-Item -LiteralPath (Join-Path $LanguageDirectory 'English.ini')
$baseline = Read-Translation $english
$files = Get-ChildItem -LiteralPath $LanguageDirectory -Filter '*.ini' -File | Sort-Object Name
foreach ($file in $files) {
    if ($file.Name -eq $english.Name) { continue }
    $translation = Read-Translation $file
    foreach ($key in ($baseline.Keys | Sort-Object)) {
        if (-not $translation.ContainsKey($key)) { throw "$($file.Name) is missing $key" }
        if ($translation[$key] -ne $baseline[$key]) {
            throw "$($file.Name) has different formatting placeholder indices for $key."
        }
    }
    foreach ($key in ($translation.Keys | Sort-Object)) {
        if (-not $baseline.ContainsKey($key)) { throw "$($file.Name) has an unknown key: $key" }
    }
}

Write-Output "Validated $($files.Count) translation files ($($baseline.Count) keys each)."
