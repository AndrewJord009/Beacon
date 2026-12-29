$ErrorActionPreference = 'Stop'
$source = Get-Content -Raw -LiteralPath (Join-Path $PSScriptRoot Beacon.cs)
$source += Get-Content -Raw -LiteralPath (Join-Path $PSScriptRoot Listening.cs)
$source += Get-Content -Raw -LiteralPath (Join-Path $PSScriptRoot Voice.cs)
$shell = Get-Content -Raw -LiteralPath (Join-Path $PSScriptRoot Shell.cs)
$orb = Get-Content -Raw -LiteralPath (Join-Path $PSScriptRoot Orb.cs)
if($orb -match 'SpeechRecognitionEngine|CopyFromScreen|SendInput|new Timer'){throw 'Review orb access'}
if($shell -notmatch '(?s)void MinimizeToOrb\(\).*?Stop\("Ready. Microphone off."\);\s*SelectTab\(false\);\s*orb=new BeaconOrb'){throw 'Review orb cancellation'}
if($shell -match 'System\.Net|Process\.Start|Clipboard\.|GetEnvironmentVariable'){throw 'Review shell API'}
$checks = @(
 'FormBorderStyle=FormBorderStyle.None;',
 'if (command != null && !(confidence >= 0.80f && confidence <= 1f))',
 'timer.Stop();gate.Stop();approved=null;literal=null;',
 'if(!gate.Consume(same && consent.Checked,Native.GetForegroundWindow()==root,Native.Clear()&&elapsed<5500))',
 'if(elapsed<5000)return;',
 'if(!hot){Stop("Global Escape unavailable. Operation cancelled.");return false;}',
 'if(!Gate.Literal(s)) throw new ArgumentException();',
 'if(engine!=speech)return;',
 'engine.RecognizeAsync(RecognizeMode.Multiple)',
 'string result=session.Accept(phrase,confidence);',
 'if(Listening.TimedOut(elapsed,idle))',
 'session=null;SetVoiceActive(false);',
 'if(((expected[i]^current[i]) & 0xffffff)!=0)return false;',
 'readonly IPlanner planner=new Mock();',
 'if(!consent.Checked || gate.Armed)return;',
 'info.focus==field && info.capture==IntPtr.Zero && Editable(field)',
 'name.ToString()=="Edit"',
 '(style & (0x20|0x800|0x08000000))==0',
 'frame=new Bitmap(original,view.ClientSize);',
 'selected=ReadPixels(original,RegionAt(p));',
 'if(value==null && !Unchanged())',
 'if(!Unchanged() || Native.WindowFromPoint(point)!=child || Native.GetForegroundWindow()!=root',
 '!Native.Clear() || !consent.Checked || (literal==null && Cursor.Position!=point) || clock.ElapsedMilliseconds>=5500',
 'PeekMessage(out msg,IntPtr.Zero,0x312,0x312,0)',
 'PeekMessage(out msg,IntPtr.Zero,0x201,0x201,0)'
)
foreach($fragment in $checks){
 if(!$source.Contains($fragment)){ throw "Missing source guard $fragment" }
}
if(([regex]::Matches($source,'Native\.SendInput\(')).Count -ne 1){ throw 'Unexpected input dispatch count' }
if($source -match 'System\.Net|System\.IO|Process\.Start|Clipboard\.|GetEnvironmentVariable'){throw 'Review unexpected API'}
Write-Output "$($checks.Count + 5) static source checks passed"
[xml]$template = Get-Content -Raw -LiteralPath (Join-Path $PSScriptRoot 'MSIX\AppxManifest.template.xml')
$p = $template.Package
$a = $p.Applications.Application
if($p.Identity.Name -cne '__STORE_IDENTITY_NAME__' -or $p.Identity.Publisher -cne '__STORE_PUBLISHER__' -or
   $p.Identity.Version -cne '__PACKAGE_VERSION__' -or $p.Identity.ProcessorArchitecture -cne 'x64' -or
   $p.Properties.PublisherDisplayName -cne '__STORE_PUBLISHER_DISPLAY_NAME__' -or
   $p.Properties.DisplayName -cne '__STORE_DISPLAY_NAME__' -or $a.VisualElements.DisplayName -cne '__STORE_DISPLAY_NAME__' -or
   $p.Dependencies.TargetDeviceFamily.MaxVersionTested -cne '__TESTED_OS_VERSION__'){throw 'Template placeholders or architecture changed'}
if($a.Executable -cne 'Beacon.exe' -or $a.EntryPoint -cne 'Windows.FullTrustApplication' -or
   $p.Capabilities.Capability.Name -cne 'runFullTrust' -or $p.Capabilities.DeviceCapability.Name -cne 'microphone' -or
   $p.Capabilities.ChildNodes.Count -ne 2){throw 'Review entry point or capabilities'}
Write-Output 'Template XML parsed. Placeholder, architecture, entry point and capability checks passed. No schema validation.'

