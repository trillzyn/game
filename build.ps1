$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
$cert = New-SelfSignedCertificate -Type CodeSigningCert -Subject 'CN=DistrictSheepysWorldDev' -CertStoreLocation Cert:\CurrentUser\My -HashAlgorithm SHA256
$out = Join-Path $PSScriptRoot 'dist'
New-Item -ItemType Directory -Force $out | Out-Null
New-Item -ItemType Directory -Force (Join-Path $PSScriptRoot 'Assets') | Out-Null
Export-Certificate -Cert $cert -FilePath (Join-Path $out 'SheepysWorld.cer') | Out-Null
Add-Type -AssemblyName System.Drawing
$im = $null
try {
  $icon = Join-Path $env:TEMP 'sheepy-world-icon.png'
  Invoke-WebRequest -Uri 'https://sheepys-world-xbox-preview.juvilu-platform.workers.dev/sheepys-world/icon.png' -OutFile $icon
  $im = [System.Drawing.Image]::FromFile($icon)
} catch { Write-Warning 'Generating fallback tile art.' }
$sizes = @{'StoreLogo'= @(50,50);'Square150x150Logo'=@(150,150);'Square44x44Logo'=@(44,44);'Wide310x150Logo'=@(310,150);'SplashScreen'=@(620,300)}
foreach ($name in $sizes.Keys) {
  $w,$h = $sizes[$name]; $bitmap = [System.Drawing.Bitmap]::new($w,$h); $g = [System.Drawing.Graphics]::FromImage($bitmap)
  $g.Clear([System.Drawing.ColorTranslator]::FromHtml('#203C34')); $g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
  if ($im) { $s = [Math]::Min($w/$im.Width,$h/$im.Height); $iw = [int]($im.Width*$s); $ih=[int]($im.Height*$s); $g.DrawImage($im,[int](($w-$iw)/2),[int](($h-$ih)/2),$iw,$ih) }
  else { $g.FillEllipse([System.Drawing.Brushes]::WhiteSmoke, [int]($w*.3),[int]($h*.28),[int]($w*.4),[int]($h*.44)) }
  $g.Dispose(); $bitmap.Save((Join-Path $PSScriptRoot "Assets\$name.png"),[System.Drawing.Imaging.ImageFormat]::Png); $bitmap.Dispose()
}
if ($im) { $im.Dispose() }
$pkg = Join-Path $out 'packages'
msbuild SheepysWorld.csproj /restore /m /p:Configuration=Release /p:Platform=x64 /p:AppxBundle=Never /p:UapAppxPackageBuildMode=SideloadOnly /p:GenerateAppxPackageOnBuild=true /p:AppxPackageSigningEnabled=true "/p:PackageCertificateThumbprint=$($cert.Thumbprint)" "/p:AppxPackageDir=$pkg\"
if ($LASTEXITCODE -ne 0) { throw "MSBuild failed: $LASTEXITCODE" }
$packages = Get-ChildItem $pkg -Recurse -File | Where-Object { $_.Extension -in '.appx','.msix','.appxbundle','.msixbundle' -and $_.FullName -notmatch 'Dependencies' }
if (-not $packages) { throw 'No application package was produced.' }
$packages | Get-FileHash -Algorithm SHA256 | Format-List | Out-String | Set-Content (Join-Path $out 'SHA256.txt')
