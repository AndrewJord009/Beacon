# Default invocation is read-only. -Stage requires a finalized local manifest.
[CmdletBinding()]
param([switch]$Stage)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$parent = Split-Path $PSScriptRoot -Parent
& (Join-Path $parent 'Inspect.ps1')
$logos = [ordered]@{'StoreLogo.png'=50;'Square44x44Logo.png'=44;'Square150x150Logo.png'=150}
foreach($name in $logos.Keys){
    $file = Join-Path $PSScriptRoot "Assets\$name"
    $png = [Drawing.Image]::FromFile($file)
    try {
        if($png.RawFormat.Guid -ne [Drawing.Imaging.ImageFormat]::Png.Guid -or
           $png.Width -ne $logos[$name] -or $png.Height -ne $logos[$name]){throw "Invalid artwork: $name"}
    } finally { $png.Dispose() }
}
Write-Output 'All three PNG formats and dimensions passed.'
$exe = Join-Path $parent 'Beacon.exe'
$binary = [IO.BinaryReader]::new([IO.File]::OpenRead($exe))
try {
    if($binary.ReadUInt16() -ne 0x5a4d){throw 'Missing MZ header'}
    $binary.BaseStream.Position=60
    $offset=$binary.ReadInt32()
    $binary.BaseStream.Position=$offset
    if($binary.ReadUInt32() -ne 0x4550 -or $binary.ReadUInt16() -ne 0x8664){throw 'Expected x64 PE'}
} finally { $binary.Dispose() }
Write-Output 'Beacon.exe x64 PE header passed. Application was not launched.'
$template = Get-Content -Raw -LiteralPath (Join-Path $PSScriptRoot 'AppxManifest.template.xml')
[xml]$xml = $template
$v = $xml.Package.Applications.Application.VisualElements
if($xml.Package.Properties.Logo -cne 'Assets\StoreLogo.png' -or
   $v.Square44x44Logo -cne 'Assets\Square44x44Logo.png' -or
   $v.Square150x150Logo -cne 'Assets\Square150x150Logo.png'){throw 'Unexpected logo reference'}
$tool = Get-Command MakeAppx.exe -CommandType Application -ErrorAction SilentlyContinue
if(!$tool){Write-Warning 'MakeAppx.exe unavailable on PATH. No SDK validation.'}
$inputs = Join-Path $PSScriptRoot 'Identity.local.json'
if(!(Test-Path -LiteralPath $inputs -PathType Leaf)){
    if($Stage){throw 'Missing Identity.local.json. Staging refused.'}
    Write-Warning 'No local identity inputs. Template only.'
    return
}
$data = Get-Content -Raw -LiteralPath $inputs | ConvertFrom-Json
foreach($key in 'Name','Publisher','PublisherDisplayName','DisplayName','Version','MaxVersionTested'){
    $value = $data.$key
    if($value -isnot [string] -or [string]::IsNullOrWhiteSpace($value) -or $value -match '__|[\r\n]' -or $value.Trim() -cne $value){throw "Missing or placeholder value: $key"}
}
if($data.Name -cnotmatch '^[A-Za-z0-9.-]{3,50}$' -or $data.Publisher -notmatch '^CN=.+'){throw 'Check assigned identity name and publisher'}
foreach($key in 'Version','MaxVersionTested'){
    if($data.$key -notmatch '^\d+\.\d+\.\d+\.\d+$'){throw "Invalid $key"}
    foreach($part in $data.$key.Split('.')){if([int]$part -gt 65535){throw "Out-of-range $key"}}
}
if(([version]$data.Version).Revision -ne 0 -or ([version]$data.Version).Major -lt 1 -or
   [version]$data.MaxVersionTested -lt [version]$xml.Package.Dependencies.TargetDeviceFamily.MinVersion){throw 'Review package or OS version'}
$xml.Package.Identity.SetAttribute('Name',$data.Name)
$xml.Package.Identity.SetAttribute('Publisher',$data.Publisher)
$xml.Package.Identity.SetAttribute('Version',$data.Version)
$xml.Package.Properties.DisplayName=$data.DisplayName
$xml.Package.Properties.PublisherDisplayName=$data.PublisherDisplayName
$v.SetAttribute('DisplayName',$data.DisplayName)
$xml.Package.Dependencies.TargetDeviceFamily.SetAttribute('MaxVersionTested',$data.MaxVersionTested)
if($xml.OuterXml.Contains('__')){throw 'Unresolved placeholders'}
Write-Output 'Local fields passed format checks only. Store assignment and test claims are unverified.'
if(!$Stage){return}
$dest = Join-Path $PSScriptRoot 'Stage'
if(Test-Path -LiteralPath $dest){throw 'Existing Stage will not be overwritten.'}
[void](New-Item -ItemType Directory -Path $dest)
[void](New-Item -ItemType Directory -Path (Join-Path $dest 'Assets'))
foreach($name in $logos.Keys){
    Copy-Item -LiteralPath (Join-Path $PSScriptRoot "Assets\$name") -Destination (Join-Path $dest "Assets\$name")
}
Copy-Item -LiteralPath $exe -Destination (Join-Path $dest 'Beacon.exe')
$xml.Save((Join-Path $dest 'AppxManifest.xml'))
Write-Output 'Staged five files. No package produced or signed.'
