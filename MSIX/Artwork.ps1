# Original Beacon vector geometry. No source image, font, or external asset.
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$folder = Join-Path $PSScriptRoot 'Assets'
[void][IO.Directory]::CreateDirectory($folder)
function Write-BeaconMark([int]$size,[string]$name) {
    $bitmap = [Drawing.Bitmap]::new($size,$size)
    $g = [Drawing.Graphics]::FromImage($bitmap)
    $mint = [Drawing.SolidBrush]::new([Drawing.ColorTranslator]::FromHtml('#59E4C5'))
    $white = [Drawing.SolidBrush]::new([Drawing.ColorTranslator]::FromHtml('#F4FBFF'))
    $navy = [Drawing.SolidBrush]::new([Drawing.ColorTranslator]::FromHtml('#172337'))
    try {
        $g.SmoothingMode = [Drawing.Drawing2D.SmoothingMode]::AntiAlias
        $g.Clear($navy.Color)
        $g.ScaleTransform(($size/100.0),($size/100.0))
        function Draw-BeaconPolygon($brush,[int[]]$xy) {
            [Drawing.Point[]]$points = for($i=0;$i -lt $xy.Length;$i+=2) {
                [Drawing.Point]::new($xy[$i],$xy[$i+1])
            }
            $g.FillPolygon($brush,$points)
        }
        Draw-BeaconPolygon $mint @(12,17,36,27,36,33,12,40)
        Draw-BeaconPolygon $mint @(88,17,64,27,64,33,88,40)
        $g.FillEllipse($mint,41,21,18,18)
        Draw-BeaconPolygon $white @(41,47,59,47,66,78,34,78)
        Draw-BeaconPolygon $navy @(35,64,63,54,65,61,34,72)
        $g.FillRectangle($white,35,42,30,5)
        $g.FillRectangle($white,27,77,46,5)
        $bitmap.Save((Join-Path $folder $name),[Drawing.Imaging.ImageFormat]::Png)
    } finally {
        $g.Dispose(); $bitmap.Dispose(); $mint.Dispose(); $white.Dispose(); $navy.Dispose()
    }
}
Write-BeaconMark 44 'Square44x44Logo.png'
Write-BeaconMark 50 'StoreLogo.png'
Write-BeaconMark 150 'Square150x150Logo.png'
Write-BeaconMark 300 'Preview.png'

