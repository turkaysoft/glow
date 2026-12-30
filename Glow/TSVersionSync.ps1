[CmdletBinding()]
param(
    [Parameter(Mandatory=$true)][string]$ProjectDirectory,
    [Parameter(Mandatory=$true)][string]$ApplicationName,
    [Parameter(Mandatory=$true)][string]$AssemblyPath
)
$ErrorActionPreference='Stop'
$folders=@{Astel='a_langs';Encryphix='e_langs';Glow='g_langs';VCardix='vc_langs';Vimera='v_langs';Walpa='w_langs';Yamira='y_langs';Zafuse='z_langs'}
if(-not $folders.ContainsKey($ApplicationName)){throw "Unknown application: $ApplicationName"}
$root=[IO.Path]::GetFullPath($ProjectDirectory).TrimEnd('\')
$assembly=[IO.Path]::GetFullPath($AssemblyPath)
$destination=Split-Path $assembly -Parent
$folder=$folders[$ApplicationName]
$sourceLang=Join-Path $root "bin\x64\Release\$folder"
$outputLang=Join-Path $destination $folder
$key=$ApplicationName.ToLowerInvariant()+'_version'
function Get-DeclaredVersion([string]$path,[string]$attribute){
    $text=[IO.File]::ReadAllText($path)
    $pattern='(?m)^[ \t]*\[assembly:[ \t]*'+[regex]::Escape($attribute)+'[ \t]*\([ \t]*"(\d{1,5}(?:\.\d{1,5}){1,3})"[ \t]*\)[ \t]*\]'
    $m=[regex]::Matches($text,$pattern)
    if($m.Count -ne 1){throw "Expected exactly one numeric $attribute in $path"}
    $v=[version]$m[0].Groups[1].Value
    return [version]::new($v.Major,$v.Minor,[Math]::Max(0,$v.Build),[Math]::Max(0,$v.Revision))
}
function Read-Utf8([string]$path){
    $bytes=[IO.File]::ReadAllBytes($path)
    $bom=$bytes.Length -ge 3 -and $bytes[0] -eq 239 -and $bytes[1] -eq 187 -and $bytes[2] -eq 191
    $offset=if($bom){3}else{0}
    $text=[Text.UTF8Encoding]::new($false,$true).GetString($bytes,$offset,$bytes.Length-$offset)
    return [pscustomobject]@{Text=$text;Bom=$bom}
}
function Plan-Language([string]$path,[string]$version){
    $file=Get-Item -LiteralPath $path -ErrorAction Stop
    if($file.Attributes -band [IO.FileAttributes]::ReparsePoint){throw "Unexpected linked language file: $path"}
    $data=Read-Utf8 $path
    $sections=[regex]::Matches($data.Text,'(?ims)^[ \t]*\[Main\][ \t]*\r?\n.*?(?=^[ \t]*\[|\z)')
    if($sections.Count -ne 1){throw "Expected one [Main] section: $path"}
    $section=$sections[0]
    $pattern='(?mi)^([ \t]*'+[regex]::Escape($key)+'[ \t]*=[ \t]*)([^ \t\r\n;]+)([ \t]*(?:;[^\r\n]*)?)(?=\r?$)'
    $matches=[regex]::Matches($section.Value,$pattern)
    if($matches.Count -ne 1){throw "Expected one $key in [Main]: $path"}
    $match=$matches[0]
    $replacement=$match.Groups[1].Value+'v'+$version+$match.Groups[3].Value
    $new=$data.Text.Substring(0,$section.Index+$match.Index)+$replacement+$data.Text.Substring($section.Index+$match.Index+$match.Length)
    return [pscustomobject]@{Path=$path;Text=$new;Bom=$data.Bom;Exists=$true;Changed=($new -cne $data.Text)}
}
function Write-Atomic($change){
    $directory=Split-Path $change.Path -Parent
    $stage=Join-Path $directory ('.ts-version-'+[guid]::NewGuid().ToString('N')+'.tmp')
    $backup=$stage+'.bak'
    try{
        [IO.File]::WriteAllText($stage,$change.Text,[Text.UTF8Encoding]::new([bool]$change.Bom))
        if($change.Exists){
            [IO.File]::Replace($stage,$change.Path,$backup)
            Remove-Item -LiteralPath $backup -Force
        }else{[IO.File]::Move($stage,$change.Path)}
    }finally{if(Test-Path -LiteralPath $stage -PathType Leaf){Remove-Item -LiteralPath $stage -Force}}
}
$sha=[Security.Cryptography.SHA256]::Create()
try{$identity=[BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($root.ToUpperInvariant()))).Replace('-','')}finally{$sha.Dispose()}
$mutex=[Threading.Mutex]::new($false,'Local\TSVersionSync.'+$identity)
$held=$false
try{
    try{$held=$mutex.WaitOne([TimeSpan]::FromSeconds(30))}catch [Threading.AbandonedMutexException]{$held=$true}
    if(-not $held){throw "Version synchronization is busy: $ApplicationName"}
    $actual=[Reflection.AssemblyName]::GetAssemblyName($assembly).Version
    $info=[Diagnostics.FileVersionInfo]::GetVersionInfo($assembly)
    $fileVersion=[version]::new($info.FileMajorPart,$info.FileMinorPart,$info.FileBuildPart,$info.FilePrivatePart)
    $declared=Get-DeclaredVersion (Join-Path $root 'Properties\AssemblyInfo.cs') 'AssemblyVersion'
    $declaredFile=Get-DeclaredVersion (Join-Path $root 'Properties\AssemblyInfo.cs') 'AssemblyFileVersion'
    if($actual -ne $fileVersion -or $actual -ne $declared -or $actual -ne $declaredFile){
        throw "AssemblyVersion, AssemblyFileVersion and the compiled EXE differ: $ApplicationName ($declared / $declaredFile / $actual / $fileVersion). Rebuild after aligning AssemblyInfo.cs."
    }
    $version=if($actual.Revision -gt 0){$actual.ToString(4)}elseif($actual.Build -gt 0){$actual.ToString(3)}else{$actual.ToString(2)}
    $canonical=@(Get-ChildItem -LiteralPath $sourceLang -File -Filter '*.ini' | Sort-Object Name)
    if($canonical.Count -eq 0 -or 'English.ini' -notin $canonical.Name){throw "Canonical language files missing: $sourceLang"}
    $paths=[Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
    $changes=[Collections.Generic.List[object]]::new()
    foreach($f in $canonical){
        $sourcePath=[IO.Path]::GetFullPath($f.FullName)
        $plan=Plan-Language $sourcePath $version
        if($paths.Add($sourcePath) -and $plan.Changed){$changes.Add($plan)}
        $targetPath=[IO.Path]::GetFullPath((Join-Path $outputLang $f.Name))
        if($paths.Add($targetPath)){
            $exists=Test-Path -LiteralPath $targetPath -PathType Leaf
            $needsWrite=$true
            if($exists){
                if((Get-Item -LiteralPath $targetPath).Attributes -band [IO.FileAttributes]::ReparsePoint){throw "Unexpected linked language file: $targetPath"}
                $current=Read-Utf8 $targetPath
                $needsWrite=$current.Text -cne $plan.Text -or $current.Bom -ne $plan.Bom
            }
            if($needsWrite){$changes.Add([pscustomobject]@{Path=$targetPath;Text=$plan.Text;Bom=$plan.Bom;Exists=$exists})}
        }
    }
    $versionFile=Join-Path $root 'SoftwareVersion.txt'
    if(Test-Path -LiteralPath $versionFile -PathType Leaf){
        if((Get-Item -LiteralPath $versionFile).Attributes -band [IO.FileAttributes]::ReparsePoint){throw "Unexpected linked version file: $versionFile"}
        $data=Read-Utf8 $versionFile
        $m=[regex]::Match($data.Text,'\A([ \t]*software_version[ \t]*=[ \t]*)(\d{1,5}(?:\.\d{1,5}){1,3})([ \t]*(?:\r?\n)*\z)')
        if(-not $m.Success){throw "Invalid SoftwareVersion.txt: $versionFile"}
        $new=$m.Groups[1].Value+$version+$m.Groups[3].Value
        if($new -cne $data.Text){$changes.Add([pscustomobject]@{Path=$versionFile;Text=$new;Bom=$data.Bom;Exists=$true})}
    }else{$changes.Add([pscustomobject]@{Path=$versionFile;Text="software_version = $version"+[Environment]::NewLine;Bom=$false;Exists=$false})}
    # Validate all planned edits before writing. Publish version.txt last.
    if(-not (Test-Path -LiteralPath $outputLang -PathType Container)){
        New-Item -ItemType Directory -Path $outputLang -Force | Out-Null
    }
    foreach($change in $changes){Write-Atomic $change}
    if($changes.Count -gt 0){Write-Output "[TS Version] $ApplicationName v$version : $($changes.Count) files synchronized."}
}finally{if($held){$mutex.ReleaseMutex()};$mutex.Dispose()}
