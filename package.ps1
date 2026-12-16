$ErrorActionPreference='Stop'
$solution=Get-ChildItem -Path build -Recurse -Filter *.sln | Select-Object -First 1
if(!$solution){throw 'Unity UWP solution not found'}
$dist=Join-Path $PWD 'dist';New-Item -ItemType Directory -Force $dist | Out-Null
$manifest=Get-ChildItem -Path $solution.Directory.FullName -Recurse -Filter Package.appxmanifest | Select-Object -First 1
if(!$manifest){throw 'UWP application manifest not found'}
[xml]$xml=Get-Content $manifest.FullName
$publisher='CN=DistrictMeadowRescueDev'
$xml.Package.Identity.Publisher=$publisher
$xml.Save($manifest.FullName)
$cert=New-SelfSignedCertificate -Type CodeSigningCert -Subject $publisher -CertStoreLocation Cert:\CurrentUser\My -HashAlgorithm SHA256
Export-Certificate -Cert $cert -FilePath (Join-Path $dist 'MeadowRescue.cer')|Out-Null
msbuild $solution.FullName /restore /m /p:Configuration=Release /p:Platform=x64 /p:AppxBundle=Never /p:UapAppxPackageBuildMode=SideloadOnly /p:GenerateAppxPackageOnBuild=true /p:AppxPackageSigningEnabled=true "/p:PackageCertificateThumbprint=$($cert.Thumbprint)" "/p:AppxPackageDir=$dist\"
if($LASTEXITCODE -ne 0){throw "MSBuild failed: $LASTEXITCODE"}
if(!(Get-ChildItem $dist -Recurse -File|Where-Object {$_.Extension -in '.appx','.msix' -and $_.FullName -notmatch 'Dependencies'})){throw 'No app package was produced'}
