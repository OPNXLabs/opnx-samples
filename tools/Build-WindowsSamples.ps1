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
 '# Distribution notes and verification scope',
 "- SDK mode: $SdkMode. BUILD-MANIFEST.json records inputs; execution results are checked separately.",
 '- Preserve original copyright/license/NOTICE files. Complete SDK third_party_licenses directories are collected.',
 '- RtspViewer obtains the pinned FFmpeg runtime directly from its publisher when approved by the user.',
 '- libdatachannel (MPL-2.0): preserve valid source-access notices; wrapper MIT does not replace native terms. Preserve applicable OpenSSL notices.',
 '- Rebuilding every unmodified dependency yourself is not a blanket requirement.',
 '- Optional platform testing: clean Windows, browser-download/MOTW, multiple DPI/tray and physical cameras. These are separate from licensing.',
 '- WebRtcViewer requires an existing WebView2 Runtime. Generated video/map data is synthetic.',
 '# 배포 정리',
 '대부분은 원본 고지 보존입니다. RtspViewer는 FFmpeg를 원 배포처에서 받습니다. libdatachannel 소스 안내는 NATIVE-SOURCE-ACCESS.md를 확인하세요. 권장 환경 검증과 라이선스 의무는 구분합니다. DISTRIBUTION.md를 확인하세요.'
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
$bundle=Join-Path $output 'samples'
New-Item -ItemType Directory -Path $bundle | Out-Null
Copy-Item -LiteralPath @((Join-Path $repo 'LICENSE.txt'),(Join-Path $repo 'LICENSE.ko.txt'),(Join-Path $repo 'THIRD-PARTY-NOTICES.md')) -Destination $bundle
$bundleDocs=Join-Path $bundle 'docs'
New-Item -ItemType Directory -Path $bundleDocs | Out-Null
Copy-Item -LiteralPath @((Join-Path $repo 'docs/distribution.md'),(Join-Path $repo 'docs/ffmpeg-runtime.md'),(Join-Path $repo 'docs/native-source-access.md'),(Join-Path $repo 'docs/windows-x64.md'),(Join-Path $repo 'docs/native-licenses')) -Destination $bundleDocs -Recurse

@(
 '# OPNX Samples for Windows x64',
 'Extract the ZIP and open the EXE in each sample folder.',
 'RtspViewer offers to download verified FFmpeg from its publisher when needed. Internet access is required for the first download.',
 'WebRtcViewer requires an existing Microsoft Edge WebView2 Runtime.',
 '',
 'ZIP을 풀고 각 샘플 폴더의 EXE를 실행하세요.',
 'RtspViewer는 FFmpeg가 없으면 다운로드 여부를 묻습니다. 최초 다운로드에는 인터넷이 필요합니다.',
 'WebRtcViewer는 기존 WebView2 Runtime이 필요합니다.'
) | Set-Content -Encoding utf8 (Join-Path $bundle 'README.md')

foreach($name in $names){
 $project=Join-Path $repo "src/OPNX.Samples.$name/OPNX.Samples.$name.csproj"
 $folder=Join-Path $bundle "OPNX.Samples.$name"
 $arguments=@('publish',$project,'-c','Release','-r','win-x64','--self-contained','true','-m:1','-v:minimal','-o',$folder,'-p:Platform=x64','-p:GeneratePackageOnBuild=false','-p:CopyOutputSymbolsToPublishDirectory=false','-p:PublishSingleFile=false','-p:PublishTrimmed=false',"-p:RuntimeFrameworkVersion=$RuntimeVersion",'-p:TargetLatestRuntimePatch=false','-p:OpnxUseCurrentSdk=true')
 if($SdkMode -eq 'LocalSource'){$arguments+=@('-p:OpnxUseLocalSdk=true','-p:SolutionName=OPNX.UI.Dev')}
 else{$arguments+=@("-p:OpnxLibVersion=$LibVersion","-p:OpnxUiWpfVersion=$UiVersion");if($PackageFeed){$arguments+="-p:RestoreAdditionalProjectSources=$PackageFeed"}}
 if($name -eq 'RtspViewer'){$arguments+='-p:FFmpegExternalRuntime=true'}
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
  $originals=@(Get-ChildItem -LiteralPath $source -File -Recurse | Where-Object {$_.Name -match '(?i)(license|notice|copying|\.nuspec$)' -or [IO.Path]::GetRelativePath($source,$_.FullName) -match '(?i)(^|[\\/])third_party_licenses[\\/]'})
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
  $runtimeManifest=Join-Path $folder 'Build/ffmpeg-runtime.json'
  $runtime=Get-Content -LiteralPath $runtimeManifest -Raw | ConvertFrom-Json
  $ffmpegDlls=@($runtime.files.PSObject.Properties.Name)
  if(Get-ChildItem -LiteralPath $folder -File -Recurse | Where-Object Name -In $ffmpegDlls){throw 'Release payload unexpectedly includes FFmpeg DLLs.'}
  Copy-Item -LiteralPath $runtimeManifest -Destination $dest
 }
 ($gates+"`n`n## Notice collection gaps`n"+($noticeGaps -join "`n")) | Set-Content -Encoding utf8 (Join-Path $folder 'RELEASE-GATES.md')
 Copy-Item -LiteralPath (Join-Path $repo 'docs/distribution.md') -Destination (Join-Path $folder 'DISTRIBUTION.md')
 Copy-Item -LiteralPath (Join-Path $repo 'docs/native-source-access.md') -Destination (Join-Path $folder 'NATIVE-SOURCE-ACCESS.md')
 Copy-Item -LiteralPath (Join-Path $repo 'docs/native-licenses') -Destination (Join-Path $folder 'native-licenses') -Recurse
 $start="OPNX $name - Windows x64`nExtract the entire ZIP and open OPNX.Samples.$name.exe.`nNo .NET installation required; WebRtcViewer requires an existing WebView2 Runtime.`nVideo viewers start GENERATED H.264 via loopback RTSP. Your camera input remains available.`nTimeline images and map alarms are generated demonstrations. Console demos wait Enter when interactive.`nRtspViewer prompts for FFmpeg setup if needed.`n`nWindows x64: ZIP 전체를 풀고 EXE를 실행하세요. WebRtcViewer는 기존 WebView2 Runtime이 필요합니다.`n영상·도면 알람은 자체 생성 데모입니다. RtspViewer는 FFmpeg가 없으면 다운로드 여부를 묻습니다."
 $start | Set-Content -Encoding utf8 (Join-Path $folder 'START-HERE.txt')
 $heads=@{};foreach($component in $sourceRepos){$heads[$component]=(& git -C (Join-Path $repo "../$component") rev-parse HEAD).Trim()}
 @{sample=$name;rid='win-x64';selfContained=$true;singleFile=$false;trimmed=$false;sdkMode=$SdkMode;currentSdkFeatures=$true;runtimeVersion=$RuntimeVersion;sourceCommits=$heads;sourceSnapshots=$snapshots;noticeCollectionGaps=$noticeGaps;packages=$packages;ffmpegRuntimeBundled=$false} | ConvertTo-Json -Depth 7 | Set-Content -Encoding utf8 (Join-Path $folder 'BUILD-MANIFEST.json')
 $payload=Get-ChildItem $folder -File -Recurse | ForEach-Object {@{path=[IO.Path]::GetRelativePath($folder,$_.FullName);sha256=(Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash;bytes=$_.Length}}
 $payload | ConvertTo-Json -Depth 4 | Set-Content -Encoding utf8 (Join-Path $folder 'PAYLOAD-SHA256.json')
 Write-Host "Prepared $name"
}
$zip=Join-Path $output 'OPNX.Samples-win-x64.zip'
[IO.Compression.ZipFile]::CreateFromDirectory($bundle,$zip,[IO.Compression.CompressionLevel]::Fastest,$false)
$hash=(Get-FileHash -LiteralPath $zip -Algorithm SHA256).Hash
"$hash  $([IO.Path]::GetFileName($zip))" | Set-Content -Encoding ascii "$zip.sha256"
Write-Host "Bundle: $zip"
