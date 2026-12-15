# Windows x64 evaluation / 실행·검증

These are internal validation artifacts. Do not redistribute until each bundle's `RELEASE-GATES.md` is resolved. / 내부 검증본이며 공개 승인 전입니다.

## Published package build / 공개 패키지 빌드

Lib and UI `0.1.0-preview.20261215.1` are the verified public packages. All eight self-contained EXEs passed functional checks after ZIP extraction on the current development PC. / 두 공개 패키지로 생성한 8개 ZIP의 압축 해제본 기능 검증을 통과했습니다.

```powershell
dotnet build OPNX.Samples.slnx -c Release -p:GeneratePackageOnBuild=false -p:Platform=x64
pwsh -NoProfile -File tools/Build-WindowsSamples.ps1 -SdkMode Package -LibVersion 0.1.0-preview.20261215.1 -UiVersion 0.1.0-preview.20261215.1
pwsh -NoProfile -File tools/Test-WindowsSamples.ps1 -BundleRoot <absolute-artifact-directory> -FromZip
```

This verifies current-PC execution, not public redistribution clearance or clean-Windows/download behavior. / 현재 PC의 실행 검증이며 공개 재배포 승인·깨끗한 Windows·다운로드 검증을 의미하지는 않습니다.

## Source build / 로컬 소스

Place opnx-samples, opnx-lib and opnx-ui side by side. No NuGet package is generated or patched. Normal builds use the public package pins; camera input remains available.

```powershell
dotnet build OPNX.Samples.slnx -p:OpnxUseLocalSdk=true -p:SolutionName=OPNX.UI.Dev -p:GeneratePackageOnBuild=false -p:Platform=x64 -m:1
dotnet run --project src/OPNX.Samples.PlaybackTimeline -p:OpnxUseLocalSdk=true -p:SolutionName=OPNX.UI.Dev -p:GeneratePackageOnBuild=false -p:Platform=x64
pwsh -NoProfile -File tools/Build-WindowsSamples.ps1 -SdkMode LocalSource
pwsh -NoProfile -File tools/Test-WindowsSamples.ps1 -BundleRoot <absolute-artifact-directory>
pwsh -NoProfile -File tools/Test-WindowsSamples.ps1 -BundleRoot <absolute-artifact-directory> -FromZip
```

Use matching properties for restore/build. Source outputs use bin/LocalSdk and obj/LocalSdk. Build script defaults to runtime 10.0.7; explicitly select an available supported runtime with `-RuntimeVersion`. Artifacts must remain below ignored `artifacts`; choose a new directory each time. SHA256 and exact resolved dependencies, source commit/status/input hashes are recorded. Verification reports/screenshots stay outside ZIPs and may contain local machine information.

로컬 빌드 속성은 Restore/Build에 동일하게 사용하세요. 스크립트는 자체 포함 폴더·샘플별 ZIP·SHA256을 생성하고 기존 출력은 삭제하지 않습니다. 검증 보고서·화면에는 로컬 시스템 정보가 포함될 수 있으므로 공개하지 마세요.

## Run / 실행

Extract the entire ZIP, then double-click the named EXE. No .NET SDK/runtime installation is required. WebRtcViewer needs an **already installed Microsoft Edge WebView2 Runtime**. The scripts do not install system software or alter security settings.

| Sample | Camera-free experience / 장비 없는 체험 | `--verify <directory>` assertion |
|---|---|---|
| RtspViewer | Generated moving H.264, real 127.0.0.1 RTSP/TCP → decoder → WPF; camera input retained | At least 3 rendered frames, cleanup |
| WebRtcViewer | Same generated RTSP → existing WebRTC relay → embedded browser | At least 3 browser-decoded video frames |
| PlaybackTimeline | Overlapping selectable Motion/Sensor; click recorded area, move horizontally within row | Generated image, latest request only, closed preview rejects late result |
| 2DMap | Edit mode off; choose target, Simulate alarm, Clear alarm; editor retained | Read-only selection/blink/clear and unchanged saved document |
| ControlGallery | Paging/search/grouping, validation and theme controls | Control behavior and bound validation |
| SystemMonitoring | Actual local CPU/memory/storage/network/GPU where available | Multiple snapshots, stop/late-response/restart |
| ProtocolChat | No arguments: real loopback TCP hello and correlated echo; Enter to close | Finite real transport round-trip |
| EntityStore | In-memory CRUD/change tracking; Enter to close | Identity, notification, update/delete assertions |

Generated H.264 is produced by sample C# code (160×96 baseline I_PCM), with no downloaded footage or encoder executable. It is a small interoperability demo, not a compression benchmark or RTSP server product. RTSP listener binds loopback only; signaling remains local. Timeline images and map alarms are synthetic. Timeline click does not seek; horizontal movement updates only the same camera row, drag/row exit closes preview.

ZIP 전체를 풀고 EXE를 실행하세요. 두 영상 샘플은 실제 루프백 영상 경로를 사용하며 일반 카메라 입력도 가능합니다. 타임라인 이미지는 생성 이미지, 지도 알람은 모의 데이터입니다. 콘솔 기본 데모는 Enter로 종료합니다.

## Updating package versions / 패키지 버전 변경

For later SDK updates, use **actual uploaded versions**, without guessing dates:

```powershell
pwsh -NoProfile -File tools/Build-WindowsSamples.ps1 -SdkMode Package -LibVersion <actual-version> -UiVersion <actual-version>
```

Optional `-PackageFeed` selects a verified local feed. Package mode enables current SDK APIs via `OpnxUseCurrentSdk=true`; it does not use sibling source references. Current package pins enable generated RTSP/new thumbnail APIs by default. For older SDK experiments, explicitly disable current APIs with `-p:OpnxUseCurrentSdk=false`. Source-mode success does not prove public-package success. Repeat all folder and extracted-ZIP checks after upload.

공개 NuGet 업로드 후 실제 버전으로 Package 모드를 실행하고 폴더·압축 해제본 검증을 반복해야 합니다. 소스 모드 성공은 공개 패키지 검증이 아닙니다.

## Remaining gates / 남은 한계

- FFmpeg: complete corresponding source/build instructions and dependency originals; native WebRTC/libdatachannel/OpenSSL binary provenance and original notices. Collected notices are not a legal clearance.
- No clean Windows machine, fresh browser download/MOTW/SmartScreen, multiple DPI/manual tray placement, external browser or physical camera interoperability test was performed.
- ONVIF, new Remux/RTSP product features, product-source changes and public publishing are outside this update.
- Self-contained binaries are larger because the aggregate SDK resolves native transitive assets even in samples that do not exercise them.
