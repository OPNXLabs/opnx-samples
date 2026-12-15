[CmdletBinding()]
param([Parameter(Mandatory)][string]$BundleRoot,[switch]$FromZip,[string]$FFmpegArchive='')
$ErrorActionPreference='Stop'
$repo=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$root=[IO.Path]::GetFullPath($BundleRoot)
$artifactRoot=[IO.Path]::GetFullPath((Join-Path $repo 'artifacts'))
if(!$root.StartsWith($artifactRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'BundleRoot must be beneath repository artifacts.'}
$run=Join-Path $root ('verification/'+(Get-Date -Format 'yyyyMMdd-HHmmss'));New-Item -ItemType Directory -Force $run | Out-Null
$reports=@{RtspViewer='rtsp-verification.txt';WebRtcViewer='webrtc-verification.txt';PlaybackTimeline='timeline-verification.txt';'2DMap'='verification.txt';ControlGallery='control-gallery-verification.txt';SystemMonitoring='system-monitoring-verification.txt';ProtocolChat='protocol-verification.txt';EntityStore='entitystore-verification.txt'}
$results=@()
$samples=Join-Path $root 'samples'
if($FromZip){
 $zip=Join-Path $root 'OPNX.Samples-win-x64.zip'
 $expected=(Get-Content -LiteralPath "$zip.sha256" -Raw).Trim().Split(' ')[0]
 if((Get-FileHash -LiteralPath $zip -Algorithm SHA256).Hash -ne $expected){throw 'ZIP checksum mismatch.'}
 $samples=Join-Path $run 'unpacked'
 [IO.Compression.ZipFile]::ExtractToDirectory($zip,$samples)
}
foreach($name in $reports.Keys){
 $folder=Join-Path $samples "OPNX.Samples.$name"
 foreach($entry in (Get-Content (Join-Path $folder 'PAYLOAD-SHA256.json') -Raw | ConvertFrom-Json)){
  $path=Join-Path $folder $entry.path
  if((Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash -ne $entry.sha256){throw "Payload checksum mismatch: $name/$($entry.path)"}
 }
 if($name -eq 'RtspViewer'){
  if(!$FromZip){
   Copy-Item -LiteralPath $folder -Destination $run -Recurse
   $folder=Join-Path $run "OPNX.Samples.$name"
  }
  $restore=Join-Path $repo 'src/OPNX.Samples.RtspViewer/Build/Restore-FFmpeg.ps1'
  if($FFmpegArchive){
   & $restore -Destination (Join-Path $folder 'FFMpeg/Lib/x64') -ArchivePath $FFmpegArchive
  }else{
   & $restore -Destination (Join-Path $folder 'FFMpeg/Lib/x64')
  }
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
