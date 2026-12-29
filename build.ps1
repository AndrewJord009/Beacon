param([switch]$IncludeChecks)
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
$compiler = "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$speech = (Get-ChildItem "$env:windir\Microsoft.NET\assembly\GAC_MSIL\System.Speech" -Recurse -Filter System.Speech.dll | Select-Object -First 1).FullName
& $compiler /nologo /codepage:65001 /platform:x64 /target:winexe /out:Beacon.exe "/reference:$speech" Beacon.cs Voice.cs Listening.cs Shell.cs Orb.cs Preferences.cs
if ($LASTEXITCODE) { throw 'Compilation failed' }


if ($IncludeChecks) {
    & $compiler /nologo /codepage:65001 /platform:x64 /target:exe /main:Checks /out:Checks.exe "/reference:$speech" Beacon.cs Voice.cs Listening.cs Shell.cs Orb.cs Preferences.cs Checks.cs
    if ($LASTEXITCODE) { throw 'Check compilation failed' }
}
