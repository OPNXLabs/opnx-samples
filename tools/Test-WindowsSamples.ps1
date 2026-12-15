[CmdletBinding()]
param([Parameter(Mandatory)][string]$BundleRoot,[switch]$FromZip)
$ErrorActionPreference='Stop'
$repo=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$root=[IO.Path]::GetFullPath($BundleRoot)
$artifactRoot=[IO.Path]::GetFullPath((Join-Path $repo 'artifacts'))
if(!$root.StartsWith($artifactRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'BundleRoot must be beneath repository artifacts.'}
$run=Join-Path $root ('verification/'+(Get-Date -Format 'yyyyMMdd-HHmmss'));New-Item -ItemType Directory -Force $run | Out-Null
$reports=@{RtspViewer='rtsp-verification.txt';WebRtcViewer='webrtc-verification.txt';PlaybackTimeline='timeline-verification.txt';'2DMap'='verification.txt';ControlGallery='control-gallery-verification.txt';SystemMonitoring='system-monitoring-verification.txt';ProtocolChat='protocol-verification.txt';EntityStore='entitystore-verification.txt'}
$results=@()
foreach($bundle in (Get-Content (Join-Path $root 'BUNDLES.json') -Raw | ConvertFrom-Json)){
 $name=$bundle.sample;$folder=Join-Path $root "OPNX.Samples.$name"
 if($FromZip){
  $zip=Join-Path $root $bundle.zip
  if((Get-FileHash $zip -Algorithm SHA256).Hash -ne $bundle.sha256){throw "ZIP checksum mismatch: $name"}
  $unpack=Join-Path $run "unpacked/$name";New-Item -ItemType Directory -Force $unpack | Out-Null
  [IO.Compression.ZipFile]::ExtractToDirectory($zip,$unpack)
  $folder=Join-Path $unpack "OPNX.Samples.$name"
 }
 foreach($entry in (Get-Content (Join-Path $folder 'PAYLOAD-SHA256.json') -Raw | ConvertFrom-Json)){
  $path=Join-Path $folder $entry.path
  if((Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash -ne $entry.sha256){throw "Payload checksum mismatch: $name/$($entry.path)"}
 }
 $dest=Join-Path $run $name;New-Item -ItemType Directory -Force $dest | Out-Null
 $process=Start-Process -FilePath (Join-Path $folder "OPNX.Samples.$name.exe") -WorkingDirectory $folder -ArgumentList @('--verify',('"'+$dest+'"')) -PassThru -WindowStyle Hidden -RedirectStandardOutput (Join-Path $dest 'stdout.log') -RedirectStandardError (Join-Path $dest 'stderr.log')
 $timeout= !$process.WaitForExit(55000)
 if($timeout){Stop-Process -Id $process.Id -ErrorAction SilentlyContinue}
 $code=if($timeout){-1}else{$process.ExitCode}
 $report=Join-Path $dest $reports[$name]
 $reportPassed=(Test-Path -LiteralPath $report) -and ((Get-Content -LiteralPath $report -Raw).TrimStart().StartsWith('PASS'))
 $results+=@{sample=$name;exitCode=$code;passed=(!$timeout -and $code -eq 0 -and $reportPassed);functionalReportPassed=$reportPassed;extracted=$FromZip.IsPresent;reportDirectory=$name}
 Write-Host "$name exit=$code"
}
$results | ConvertTo-Json | Set-Content -Encoding utf8 (Join-Path $run 'RESULTS.json')
Write-Host "Verification: $run"
if($results | Where-Object {!$_.passed}){exit 1}
