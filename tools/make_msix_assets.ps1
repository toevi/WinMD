# Generates the MSIX tile/logo images (Assets\) from Resources\AppIcon\icon.png.
# Only needed when the icon changes. Run: powershell -File tools\make_msix_assets.ps1
Add-Type -AssemblyName System.Drawing
$root = Split-Path $PSScriptRoot
$src = [Drawing.Image]::FromFile((Join-Path $root 'Resources\AppIcon\icon.png'))
$out = Join-Path $root 'Assets'
New-Item -ItemType Directory -Force $out | Out-Null

# Background of the icon itself, used to pad the non-square images.
$bg = ([Drawing.Bitmap]$src).GetPixel(4, 4)

function Save-Image([string]$name, [int]$w, [int]$h, [bool]$pad = $true, [double]$fill = 1.0) {
    $bmp = New-Object Drawing.Bitmap $w, $h
    $g = [Drawing.Graphics]::FromImage($bmp)
    $g.InterpolationMode = 'HighQualityBicubic'; $g.SmoothingMode = 'AntiAlias'; $g.PixelOffsetMode = 'HighQuality'
    if ($pad) { $g.Clear($bg) } else { $g.Clear([Drawing.Color]::Transparent) }
    $s = [int]([Math]::Min($w, $h) * $fill)
    $g.DrawImage($src, [int](($w - $s) / 2), [int](($h - $s) / 2), $s, $s)
    $g.Dispose()
    $bmp.Save((Join-Path $out $name), [Drawing.Imaging.ImageFormat]::Png)
    $bmp.Dispose()
}

foreach ($scale in 100, 200) {
    $k = $scale / 100
    Save-Image "Square44x44Logo.scale-$scale.png"   (44 * $k)  (44 * $k)
    Save-Image "Square150x150Logo.scale-$scale.png" (150 * $k) (150 * $k)
    Save-Image "Wide310x150Logo.scale-$scale.png"   (310 * $k) (150 * $k) $true 0.9
    Save-Image "StoreLogo.scale-$scale.png"         (50 * $k)  (50 * $k)
    Save-Image "SplashScreen.scale-$scale.png"      (620 * $k) (300 * $k) $true 0.6
}
# Taskbar / Start list icons: the plain and unplated variants share one image.
foreach ($t in 16, 24, 32, 48, 256) {
    foreach ($suffix in '', '_altform-unplated', '_altform-lightunplated') {
        Save-Image "Square44x44Logo.targetsize-$t$suffix.png" $t $t
    }
}
$src.Dispose()
Write-Host "Assets written to $out"
