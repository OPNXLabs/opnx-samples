[CmdletBinding()]
param([ValidateSet('LocalSource','Package')][string]$SdkMode='LocalSource',[string]$LibVersion='', [string]$UiVersion='', [string]$PackageFeed='', [string]$RuntimeVersion='10.0.7', [string]$OutputDirectory='')
$ErrorActionPreference='Stop'
$repo=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$artifactRoot=[IO.Path]::GetFullPath((Join-Path $repo 'artifacts'))
if(!$OutputDirectory){$OutputDirectory=Join-Path $artifactRoot ('windows-x64/'+(Get-Date -Format 'yyyyMMdd-HHmmss'))}
$output=[IO.Path]::GetFullPath($OutputDirectory)
if(!$output.StartsWith($artifactRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'OutputDirectory must be beneath repository artifacts.'}
if(Test-Path -LiteralPath $output){throw 'Choose a new output directory; existing artifacts are never deleted.'}
if($SdkMode -eq 'Package' -and (!$LibVersion -or !$UiVersion)){throw 'Package mode requires exact tested LibVersion and UiVersion; no future version is inferred.'}
New-Item -ItemType Directory -Force $output | Out-Null
$logs=Join-Path $output 'build-logs';New-Item -ItemType Directory -Force $logs | Out-Null
$names=@('RtspViewer','WebRtcViewer','PlaybackTimeline','2DMap','ControlGallery','SystemMonitoring','ProtocolChat','EntityStore')
$nugetRoot=if($env:NUGET_PACKAGES){$env:NUGET_PACKAGES}else{Join-Path $env:USERPROFILE '.nuget/packages'}
$gates=@(
 '# INTERNAL VALIDATION BUILD - NOT CLEARED FOR PUBLIC DISTRIBUTION',
 "- SDK mode: $SdkMode. BUILD-MANIFEST.json records exact inputs; check extracted-EXE test results separately. LocalSource success does not prove Package-mode compatibility.",
 '- FFmpeg: complete corresponding source/build materials and statically included dependency notices/source access require completion. Binary hashes and build configuration are included.',
 '- Native WebRTC: exact libdatachannel binary/source revision, MPL-2.0 notices and bundled OpenSSL provenance/notices require completion; managed MIT alone is insufficient.',
 '- Self-contained .NET requires no installed .NET. WebRtcViewer still needs an existing Microsoft Edge WebView2 Runtime. No system installation or security bypass is performed.',
 '- Clean Windows, fresh browser download/MOTW/SmartScreen, external browsers, multiple DPI and real cameras are not certified by this build.',
 '- Generated H.264 and maps are demonstration content, not real footage/alarms. Verification logs/screenshots can contain machine information and must not enter public ZIPs.',
 '# 내부 검증본 - 공개 배포 승인 전',
 '선택한 SDK 모드의 실행 검증 결과를 확인하세요. FFmpeg 대응 소스와 의존성, native WebRTC 출처·고지, 깨끗한 Windows 및 다운로드 보안 테스트는 별도 공개 조건입니다.'
) -join "`n"
$sourceRepos=@('opnx-samples')
if($SdkMode -eq 'LocalSource'){$sourceRepos+=@('opnx-lib','opnx-ui')}
$snapshots=@{}
foreach($component in $sourceRepos){
 $componentRoot=[IO.Path]::GetFullPath((Join-Path $repo "../$component"))
 $inputs=@(& git -C $componentRoot ls-files --cached --others --exclude-standard | Sort-Object -Unique | ForEach-Object {
  $path=Join-Path $componentRoot $_
  if(Test-Path -LiteralPath $path -PathType Leaf){@{path=$_;sha256=(Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash}}
 })
 $snapshots[$component]=@{commit=(& git -C $componentRoot rev-parse HEAD).Trim();status=@(& git -C $componentRoot status --porcelain);inputs=$inputs}
}
$records=@()
foreach($name in $names){
 $project=Join-Path $repo "src/OPNX.Samples.$name/OPNX.Samples.$name.csproj"
 $folder=Join-Path $output "OPNX.Samples.$name"
 $arguments=@('publish',$project,'-c','Release','-r','win-x64','--self-contained','true','-m:1','-v:minimal','-o',$folder,'-p:Platform=x64','-p:GeneratePackageOnBuild=false','-p:CopyOutputSymbolsToPublishDirectory=false','-p:PublishSingleFile=false','-p:PublishTrimmed=false',"-p:RuntimeFrameworkVersion=$RuntimeVersion",'-p:TargetLatestRuntimePatch=false','-p:OpnxUseCurrentSdk=true')
 if($SdkMode -eq 'LocalSource'){$arguments+=@('-p:OpnxUseLocalSdk=true','-p:SolutionName=OPNX.UI.Dev')}
 else{$arguments+=@("-p:OpnxLibVersion=$LibVersion","-p:OpnxUiWpfVersion=$UiVersion");if($PackageFeed){$arguments+="-p:RestoreAdditionalProjectSources=$PackageFeed"}}
 & dotnet @arguments *> (Join-Path $logs "$name.log")
 if($LASTEXITCODE -ne 0){throw "Publish failed: $name; see build-logs/$name.log"}
 $noticeGaps=@()
 $licenseRoot=Join-Path $folder 'licenses';New-Item -ItemType Directory -Force $licenseRoot | Out-Null
 $components=,@('samples',$repo)
 if($SdkMode -eq 'LocalSource'){$components+=@(@('opnx-lib',(Join-Path $repo '../opnx-lib')),@('opnx-ui',(Join-Path $repo '../opnx-ui')))}
 foreach($component in $components){
  $dest=Join-Path $licenseRoot $component[0];New-Item -ItemType Directory -Force $dest | Out-Null
  Get-ChildItem -LiteralPath $component[1] -File | Where-Object {$_.Name -match '^(LICENSE|License|THIRD-PARTY)'} | Copy-Item -Destination $dest
  $third=Join-Path $component[1] 'third_party_licenses';if(Test-Path $third){Copy-Item -LiteralPath $third -Destination $dest -Recurse}
 }
 $assetPath=Join-Path $repo "src/OPNX.Samples.$name/obj/$(if($SdkMode -eq 'LocalSource'){'LocalSdk/'})project.assets.json"
 $assets=Get-Content -LiteralPath $assetPath -Raw | ConvertFrom-Json
 $packages=@()
 foreach($lib in $assets.libraries.PSObject.Properties | Where-Object {$_.Value.type -eq 'package'}){
  $pieces=$lib.Name.Split('/');$id=$pieces[0];$ver=$pieces[1];$source=Join-Path $nugetRoot $lib.Value.path
  $dest=Join-Path $licenseRoot "nuget/$id/$ver";New-Item -ItemType Directory -Force $dest | Out-Null
  if(!(Test-Path -LiteralPath $source)){throw "Missing resolved package: $id/$ver"}
  $originals=@(Get-ChildItem -LiteralPath $source -File -Recurse | Where-Object {$_.Name -match '(?i)(license|notice|copying|\.nuspec$)'})
  foreach($original in $originals){$target=Join-Path $dest ([IO.Path]::GetRelativePath($source,$original.FullName));New-Item -ItemType Directory -Force ([IO.Path]::GetDirectoryName($target)) | Out-Null;Copy-Item -LiteralPath $original.FullName -Destination $target}
  if(!($originals | Where-Object {$_.Name -match '(?i)(license|notice|copying)'})){$noticeGaps+="No bundled original license/notice found: $id/$ver (review nuspec license metadata)."}
  $archive=Join-Path $source ($id.ToLowerInvariant()+'.'+$ver+'.nupkg')
  $archiveHash=if(Test-Path -LiteralPath $archive){(Get-FileHash -LiteralPath $archive -Algorithm SHA256).Hash}else{$noticeGaps+="Missing cached nupkg archive: $id/$ver";$null}
  $packages+=@{id=$id;version=$ver;nupkgSha256=$archiveHash}
 }
 $config=Get-Content (Join-Path $folder "OPNX.Samples.$name.runtimeconfig.json") -Raw | ConvertFrom-Json
 foreach($framework in $config.runtimeOptions.includedFrameworks){
  $pack=$framework.name.ToLowerInvariant()+'.runtime.win-x64';$source=Join-Path $nugetRoot "$pack/$($framework.version)"
  if(!(Test-Path -LiteralPath $source)){throw "Missing self-contained runtime pack notices: $pack/$($framework.version)"}
  if(Test-Path $source){$dest=Join-Path $licenseRoot "runtime/$pack/$($framework.version)";New-Item -ItemType Directory -Force $dest | Out-Null;Get-ChildItem $source -File | Where-Object {$_.Name -match '(?i)(license|notice|\.nuspec$)'} | Copy-Item -Destination $dest}
 }
 if($name -eq 'RtspViewer'){
  $ff=Join-Path $repo 'src/OPNX.Samples.RtspViewer/FFMpeg/Lib/x64';$dest=Join-Path $licenseRoot 'ffmpeg';New-Item -ItemType Directory -Force $dest | Out-Null
  Copy-Item "$ff/*.txt" -Destination $dest
  Copy-Item (Join-Path $repo 'src/OPNX.Samples.RtspViewer/Build/ffmpeg-runtime.json') -Destination $dest
 }
 ($gates+"`n`n## Notice collection gaps`n"+($noticeGaps -join "`n")) | Set-Content -Encoding utf8 (Join-Path $folder 'RELEASE-GATES.md')
 $start="OPNX $name - Windows x64 INTERNAL validation build`nExtract the entire ZIP and open OPNX.Samples.$name.exe.`nNo .NET installation required; WebRtcViewer requires an existing WebView2 Runtime.`nVideo viewers start GENERATED H.264 via loopback RTSP. Your camera input remains available.`nTimeline images and map alarms are generated demonstrations. Console demos wait Enter when interactive.`nReview RELEASE-GATES.md before redistribution.`n`nWindows x64 내부 검증본: ZIP 전체를 풀고 EXE를 실행하세요. WebRtcViewer는 기존 WebView2 Runtime이 필요합니다.`n영상·도면 알람은 자체 생성 데모입니다. 공개 전 RELEASE-GATES.md를 확인하세요."
 $start | Set-Content -Encoding utf8 (Join-Path $folder 'START-HERE.txt')
 $heads=@{};foreach($component in $sourceRepos){$heads[$component]=(& git -C (Join-Path $repo "../$component") rev-parse HEAD).Trim()}
 @{sample=$name;rid='win-x64';selfContained=$true;singleFile=$false;trimmed=$false;sdkMode=$SdkMode;currentSdkFeatures=$true;runtimeVersion=$RuntimeVersion;sourceCommits=$heads;sourceSnapshots=$snapshots;noticeCollectionGaps=$noticeGaps;packages=$packages;publicReleaseApproved=$false} | ConvertTo-Json -Depth 7 | Set-Content -Encoding utf8 (Join-Path $folder 'BUILD-MANIFEST.json')
 $payload=Get-ChildItem $folder -File -Recurse | ForEach-Object {@{path=[IO.Path]::GetRelativePath($folder,$_.FullName);sha256=(Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash;bytes=$_.Length}}
 $payload | ConvertTo-Json -Depth 4 | Set-Content -Encoding utf8 (Join-Path $folder 'PAYLOAD-SHA256.json')
 $zip=Join-Path $output "OPNX.Samples.$name-win-x64-internal.zip"
 [IO.Compression.ZipFile]::CreateFromDirectory($folder,$zip,[IO.Compression.CompressionLevel]::Optimal,$true)
 $hash=(Get-FileHash -LiteralPath $zip -Algorithm SHA256).Hash
 "$hash  $([IO.Path]::GetFileName($zip))" | Set-Content -Encoding ascii "$zip.sha256"
 $records+=@{sample=$name;zip=[IO.Path]::GetFileName($zip);sha256=$hash;bytes=(Get-Item $zip).Length}
 Write-Host "Prepared $name"
}
$records | ConvertTo-Json -Depth 4 | Set-Content -Encoding utf8 (Join-Path $output 'BUNDLES.json')
Write-Host "Internal bundles: $output"
