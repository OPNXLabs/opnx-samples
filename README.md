# OPNX Samples

[한국어](README.ko.md)

**C#/.NET samples to start developing VMS and custom monitoring solutions.**

Explore YOLO image analysis, RTSP/WebRTC video presentation, multi-channel timelines, 2D maps, system monitoring, and themeable UI controls including tree views. Run examples of the screens and behaviors that connect video, maps and device status, then add your application workflows to build your own VMS or integrated monitoring solution.

**Build on OPNX. Focus on your domain.**

Build video solutions for your industry with your C#/.NET skills, even with limited video experience. Use public source code, NuGet packages and runnable samples with your preferred coding AI to build on reusable OPNX foundations and focus on your business logic.

Use the external coding AI tools you prefer; OPNX does not include an AI coding assistant.

**[Download Windows x64 samples](https://github.com/OPNXLabs/opnx-samples/releases/tag/samples-20261215)**

Open a release and select `OPNX.Samples-win-x64.zip` under **Assets**.

For a camera-free trial, **extract the entire ZIP**, then run the EXE in a sample folder. Choose **Generated RTSP demo** in RtspViewer or **Demo** in WebRtcViewer; use **Open in default browser** to try your default browser. WebView2 Runtime must already be installed. A real camera URL is optional. RtspViewer requests consent to download FFmpeg if missing; the complete first-download-to-playback path on an external PC has not been verified. If video setup is unavailable, try PlaybackTimeline with simulated events and generated thumbnails.

There are nine source samples; the December 15 ZIP contains the original eight. Run the added [YOLO image sample](https://github.com/OPNXLabs/opnx-samples#run-yolo-image-analysis) from source with the .NET 10 SDK and an ONNX model/image you are entitled to use. Models, weights and tracking are not included.

[Choose a sample](#choose-a-starting-point) · [Build](#build) · [Discuss a project](#video-integration-and-custom-development)

![RTSPViewer four-tile live monitoring layout](docs/images/rtsp-viewer.png)

**Live monitoring UI:** RTSPViewer device navigation and a four-tile video layout. No video source is connected in this static screenshot; the GIF in the RTSPViewer run instructions below demonstrates actual connection and playback.

![PlaybackTimeline multi-channel recording ranges and event navigation UI](docs/images/playback-timeline.png)

**Recorded-video navigation UI:** PlaybackTimeline presents multi-channel recording ranges and events on a shared time axis. This sample uses simulated data, without an actual recording backend. Motion GIFs remain with the run instructions; the OPNX.V product demonstration is presented separately.

## What You Can Build

| Foundation | Screens and features you can build |
| --- | --- |
| RTSP/WebRTC viewers | Multi-channel live monitoring and browser video viewing |
| PlaybackTimeline | Recording/event navigation and thumbnail preview UI |
| 2D maps | Floor-plan device placement, status and alarms |
| System monitoring | Server/device resource dashboards |
| Themeable UI and tree views | Device navigation, configuration, search and result lists |

The samples demonstrate how to connect individual building blocks. Implement or integrate recording/search backends, remote-device resource collection, application permissions and storage policies for your system. Timeline recording ranges/events and thumbnails are simulated/generated; 2D-map alarms use simulated input.

### Application Scenarios

| Domain | Features you can develop |
| --- | --- |
| VMS/NVR | Camera connectivity and control, multi-channel live views, recording/event navigation and video review workflows |
| AI video security | Frame-to-inference pipelines, object overlays, detection-event views and alarm workflows |
| Parking and access | Lane and entrance video, recognition-event displays and device-linked entry/exit workflows |
| Traffic and road safety | Road-camera views, sensor/weather event displays and location-based video review |
| Smart factories and machine vision | Frame conversion, inspection/inference integration and equipment-status video dashboards |
| RTSP–WebRTC | RTSP video relays and browser viewing interfaces |
| IoT monitoring and maps | Floor-plan device placement, sensor/status displays and event-linked video views |

These scenarios illustrate what you can build. OPNX.AI provides YOLO inference for image analysis. Each project supplies the required backends, business logic, external device/AI model integrations and field validation; check generated code against the selected package APIs. OPNX.UI provides presentation and interaction, while OPNX.Lib supplies video, communication and data foundations. OPNX.V's private product implementation and operational technology are not included.

## Choose A Starting Point

- **RTSP desktop player:** `RtspViewer` decodes RTSP video with FFmpeg and displays it in a WPF MultiView.
- **WebRTC browser player:** `WebRtcViewer` bridges an H.264 RTSP source to WebRTC for playback in WebView2 or an external browser on the same machine.
- **YOLO image analysis:** `Yolo` runs an ONNX model and overlays object locations and confidence scores on an image.
- **Recording/event timeline UI:** `PlaybackTimeline` demonstrates time navigation, selection and appearance settings using simulated recordings and events; it does not play recorded media files.

| Sample | Preview | What it demonstrates | Requirements |
| --- | --- | --- | --- |
| [`RtspViewer`](#run-rtsp-viewer) | <a href="docs/images/rtsp-viewer.png"><img src="docs/images/rtsp-viewer.png" alt="OPNX RtspViewer" width="240"></a> | RTSP input, FFmpeg decoding, WPF video presentation, camera navigation, and configurable MultiView | Windows, .NET 10, automatically restored x64 FFmpeg runtime, RTSP source |
| [`WebRtcViewer`](#run-webrtc-viewer) | <a href="docs/images/webrtc-viewer.png"><img src="docs/images/webrtc-viewer.png" alt="OPNX WebRtcViewer" width="240"></a> | RTSP → WebRTC → WebView2 / browser video, live receive statistics | Windows, .NET 10, WebView2 Runtime, H.264 RTSP source |
| [`Yolo`](#run-yolo-image-analysis) | <a href="docs/images/yolo-image-analysis.png"><img src="docs/images/yolo-image-analysis.png" alt="OPNX YOLO" width="240"></a> | Object detection, segmentation, pose, oriented boxes and classification with compatible ONNX models | Windows x64, .NET 10, ONNX model and image |
| [`PlaybackTimeline`](#run-playback-timeline) | <a href="docs/images/playback-timeline.png"><img src="docs/images/playback-timeline.png" alt="OPNX PlaybackTimeline" width="240"></a> | Multi-channel recording ranges, events, time navigation, selection, and timeline styling | Windows and .NET 10 |
| [`2DMap`](#run-2d-map) | <a href="docs/images/2d-map.png"><img src="docs/images/2d-map.png" alt="OPNX 2DMap editor" width="240"></a> | Floor-plan editing, shapes/images/text/polylines, rotation, undo/redo and JSON | Windows, .NET 10, the OPNX.UI.WPF package selected by the project |
| [`ControlGallery`](#run-control-gallery) | <a href="docs/images/control-gallery.png"><img src="docs/images/control-gallery.png" alt="OPNX ControlGallery" width="240"></a> | Basic/operational controls, live themes and accents, tree/list search and paging | Windows and .NET 10 |
| [`SystemMonitoring`](#run-system-monitoring) | <a href="docs/images/system-monitoring.png"><img src="docs/images/system-monitoring.png" alt="OPNX SystemMonitoring" width="240"></a> | Local CPU, memory, process, network, disk and GPU metrics with OPNX.UI controls | Windows and .NET 10 |
| [`ProtocolChat`](#run-protocol-chat) | — | TCP / Named Pipe / SharedMemory with common chat, request/response, timeout, and cancellation logic | .NET 10; SharedMemory requires Windows |
| [`EntityStore`](#run-entitystore) | — | In-memory entity CRUD, lookup, copy/update, and change notifications | .NET 10 |

The three GIFs show actual samples built against current local SDK sources. RTSP/WebRTC use synthetic road input over real local RTSP; the timeline uses simulated events and generated thumbnails. [RTSP source](src/OPNX.Samples.RtspViewer) · [WebRTC source](src/OPNX.Samples.WebRtcViewer) · [Timeline source](src/OPNX.Samples.PlaybackTimeline). The OPNX.V clip below is a separate product demonstration.

> **License:** OPNX Samples is source-available, not open-source. Learning, research, testing, and non-commercial evaluation are permitted under [LICENSE.txt](LICENSE.txt). Commercial use, production use, redistribution, and OEM integration require prior written permission from OPNX. The samples do not grant additional rights to OPNX.Lib, OPNX.UI or OPNX.AI.
> Internal non-production evaluation, proof of concept, and technical review by commercial organizations are also permitted. See the evaluation guidance below and the English license for scope.

The samples demonstrate individual SDK capabilities and provide starting points for application development. They are not complete VMS, NVR or parking-management products. A complete solution also needs application-specific workflows, device integrations, permissions, storage policies and operational configuration. License-plate recognition, barrier control and payment functions for parking-management projects require separate development or integration.

## OPNX.V: A Separate Product

### Components And Project Scope

| Component | Role |
| --- | --- |
| [OPNX.Lib](https://github.com/OPNXLabs/opnx-lib) | C#/.NET video pipelines, streaming, networking and data infrastructure |
| [OPNX.UI](https://github.com/OPNXLabs/opnx-ui) | Windows WPF controls for monitoring and video review |
| [OPNX.AI](https://github.com/OPNXLabs/opnx-ai) | ONNX YOLO inference with detection, segmentation, pose, oriented boxes and classification results |
| [OPNX Samples](https://github.com/OPNXLabs/opnx-samples) | Runnable entry points for evaluating individual SDK capabilities |
| OPNX.V | A closed-source distributed VMS/NVR product with its core v1.0 functionality implemented, demonstrating the practical application of OPNX SDK |

The core functionality of OPNX.V 1.0 has been implemented. License management, installation packaging, deployment, and field validation are currently being prepared. Initial product configurations and commercialization plans will be refined based on customer requirements and deployment environments. Its source remains private; public availability, pricing, advertising model and release dates are not committed here.

### OPNX.V Product Demonstration

OPNX.V demonstrates how the same foundations are composed into actual live-monitoring, recording, search and alarm workflows.

![Actual OPNX.V live monitoring and recorded playback with synthetic road footage](docs/images/opnx-v-live-record-playback.gif)

Synthetic road footage travels over local RTSP into actual OPNX.V live monitoring, recording files and timeline playback. A separate demo database, account and storage were used. The 12-second clip cuts from live to recorded playback and omits the recording wait. It was captured from the app visual tree and video-capture API, without the desktop. This is a product demonstration, separate from the SDK samples and not an installer or a public release.

## Samples

- `OPNX.Samples.RtspViewer`: A WPF RTSP multi-live viewer sample using OPNX.Lib and OPNX.UI.WPF.
- `OPNX.Samples.WebRtcViewer`: A WPF RTSP-to-WebRTC bridge with an embedded WebView2 player and a shared external-browser player.
- `OPNX.Samples.PlaybackTimeline`: A WPF playback timeline sample using OPNX.Lib data models and OPNX.UI.WPF timeline controls.
- `OPNX.Samples.ControlGallery`: Interactive basic and operational controls with live palette switching, a searchable tree/list, paging, notifications, and optional tray integration.
- `OPNX.Samples.Yolo`: A WPF sample that runs ONNX models with OPNX.AI and displays the results in an OPNX.UI viewer.
- `OPNX.Samples.SystemMonitoring`: Local resource monitoring with live OPNX.UI gauges, themed tabs, and resource lists.
- `OPNX.Samples.ProtocolChat`: A console chat sample sharing packet and message handling across TCP, Named Pipe, and SharedMemory.
- `OPNX.Samples.EntityStore`: A console EntityStore sample using OPNX.Lib in-memory entity CRUD, lookup, copy/update, and change events.

- `OPNX.Samples.2DMap`: An English WPF floor-plan editor using the standalone `Opnx2DMapControl`, generated demo artwork and a NuGet package reference.

## UI Layout And First Actions

The original five WPF samples share a title bar, cards/panels, status feedback, and OPNX.UI input and command controls. Switch **OPNX.V Dark / Graphite / Light** and **Blue / Teal / Amber** from the upper-right selectors. Each project links `src/Shared/Themes/SampleTheme.cs` and `Controls.xaml`; none references OPNX.V projects.

| Screen | Layout and purpose | Try first |
| --- | --- | --- |
| **RtspViewer** | Left camera list and `Add camera`; layout toolbar above MultiView; status below. Registration dialog and video headers share the palette | Add a camera → double-click the source → split/merge → wheel zoom and right-click capture. `Save layout`/`Restore` last only for the current application session |
| **WebRtcViewer** | RTSP URL, account, password and `Connect`/`Stop`/`Open browser` above an embedded player with connection state, resolution, FPS and bitrate | Connect an H.264 source → play → open the same player in an external browser. `Stop` stops the source for all viewers; `Stop player` stops only that player |
| **PlaybackTimeline** | Simulated playback and rate above recording/event rows; selection details below; Appearance inspector on the right | Select an event → navigate time → `Simulate play` → change row/bar dimensions and colors. This is simulated data, not video playback |
| **2DMap** | Drawing toolbar above the floor plan, properties on the right and status below | Select Polyline → Add item → click vertices → Finish line → Save/Open; no camera or server required |
| **ControlGallery** | Cards group input, selection, dates/time, buttons, navigation, progress, tree/list data and desktop integration | Validate the port → toggle `Tree mode` → search/page → preview a notification. The tray icon is opt-in |
| **SystemMonitoring** | Collection controls and timestamp, CPU/memory/current-process/GPU summaries, and network/disk/GPU detail tabs | Change the 1–60 second interval → stop/restart → filter interfaces. Disk values are capacity; unavailable GPU values show `N/A` |

Video surfaces remain black. The embedded WebRtcViewer HTML player receives palette messages from WPF; an external browser uses its default dark palette. OPNX.UI supplies the desktop controls, while the browser's native `<video>` presents WebRTC media.

Release screenshots appear in the starting-point previews and run instructions, using OPNX.V Dark / Blue and a common image canvas. Machine name and local path are redacted. See the [image notes](docs/images/README.md) for capture states.

## Used OPNX Components

The samples show how to use OPNX.Lib, OPNX.UI and OPNX.AI in small applications.

They do not depend on OPNX.V server, storage, user, permission, device-management, or recording models.

`OPNX.Samples.2DMap` demonstrates:

- `OPNX.UI.WPF.Controls.Opnx2DMapControl`: background/item editing, polylines, zoom/pan and JSON persistence.
- `Map2DItem` / `Map2DItemKind`: shape, image, text and path models and styling.
- OPNX.UI window/button/input controls and shared SampleTheme resources, with the same Dark / Blue default as the other WPF samples.

`OPNX.Samples.RtspViewer` demonstrates:

- `OPNX.Lib.Streaming.RTSP`: RTSP connection, stream configuration, and NAL unit delivery.
- `OPNX.Lib.Media.FFMpeg`: FFmpeg initialization and decoded video frame handling.
- `OPNX.UI.WPF.Controls.OpnxMultiView`: live-view tile layout, selected-cell placement, split, and merge.
- `OPNX.UI.WPF.Controls.OpnxTreeListView`: camera list presentation.

- `OPNX.UI.WPF.Controls.OpnxTitlebar`: custom borderless WPF window title bar.
- `OPNX.UI.WPF.Controls.OpnxButton`, `OpnxTextBox`, `OpnxPasswordBox`, `OpnxComboBox`, and `OpnxNumericBox`: common input and command controls styled with OPNX UI resources.

`OPNX.Samples.WebRtcViewer` connects `RTSPClient` → `RTPPacketMaker` → `DataChannelPeerConnection`. A loopback Kestrel host serves `Player.html` and exchanges SDP/ICE over WebSocket. It uses the public OPNX.Lib API and has no dependency on OPNX.V camera entities or servers.

`OPNX.Samples.ProtocolChat` demonstrates three transports with one `ChatPeer` message handler and one console input loop:

| Transport | SDK components | Connection setup |
| --- | --- | --- |
| TCP | `OPNXTcpServer`, `OPNXTcpClient` | IP address and port; one accepted client per run |
| Named Pipe | `OPNXNPipeServer`, `OPNXNPipeClient` | Matching local pipe name |
| SharedMemory | `OPNXSMProducer`, `OPNXSMConsumer` | Two named one-way channels, reversed for server/client |

TCP and Named Pipe clients share `OPNXClientBase`. The Named Pipe server and SharedMemory endpoints expose matching packet events and send operations but do not all implement one SDK interface. The sample supplies their send operations to `ChatPeer` as delegates; no extra transport interface is introduced. Only connection setup and lifetime differ. `PacketHeader`, payload types, serialization, text handling, request IDs, response waiting, timeouts, and cancellation are shared.

SharedMemory uses Windows named maps in this SDK and has no socket-style connected/disconnected event. A small common readiness exchange confirms that the other sample process is running before input starts. Startup waits up to 30 seconds; request timeout is three seconds. Run only one server and one client for each endpoint name; restart both after a session. TCP can connect separate machines; the sample's Named Pipe and SharedMemory modes are local IPC. Named Pipe clients should be started after their server; SharedMemory can start in either order.

`OPNX.Samples.EntityStore` demonstrates:

- `OPNX.Lib.Data.ORM.Entity`: defining a small sample entity.
- `OPNX.Lib.Data.ORM.Datas.Attributes.EntityColumnAttribute`: describing entity fields for ORM-style mapping.
- `OPNX.Lib.Data.ORM.EntityStore`: in-memory insert, update, delete, lookup, and collection access.
- `EntityChanged` events for insert, update, delete, and property-change notification.

`EntityStore` is not intended to be an EF Core replacement.

It provides an OPNX-oriented entity store pattern for keeping stateful entities in memory and raising entity change events.

It also describes fields with attributes and can optionally synchronize with database services such as MySQL or PostgreSQL.

This sample keeps database setup out of the default path so it can run without external infrastructure.

`OPNX.Samples.PlaybackTimeline` demonstrates:

- `OPNX.UI.WPF.Controls.OpnxPlaybackTimeline`: playback range, current time, selection, and timeline visualization.
- OPNX.Lib-backed record and event models bound to playback UI controls.
- Timeline layout, styling, zoom/range selection, and recorded-media review interaction.


## Interactions In The Updated Samples

- **RTSP viewer:** drag tile boundaries to resize. Use the mouse wheel over video for digital zoom; right-click to reset zoom or save the displayed frame as PNG. `Save layout` stores geometry for the current application session; `Restore layout` reuses available connections and stops videos beyond the saved capacity. `Detach video` moves the selected video to another window without reconnecting. Closing that window returns it to an empty tile, or stops it if no tile is available. Layout presets, split, and merge stop affected videos before changing their cells. No camera credentials are written to disk.
- **Timeline:** eight simulated channels contain recording intervals, gaps, and motion events. Click a channel, bar, or event to inspect selection details; pan or change the range to query mock data for that range. `Simulate play` and 0.25x–8x rates move the timeline only; no media files or video player are attached.
- **EntityStore:** run the console sample to inspect CRUD, immutable row changes, direct property notifications, and tracked-instance identity. It requires no database.
- **Protocol chat:** normal text remains a notice packet. `/request <text>` sends a correlated echo request; `/timeout` deliberately receives no response and times out after three seconds; `/cancel` cancels a no-response request after 250 ms. Ctrl+C exits. Request IDs and waiting logic are implemented in this sample on top of the SDK packet types.

## Build

Use the .NET 10 SDK on Windows with the ASP.NET Core 10 shared framework. The full solution includes WPF projects. RtspViewer automatically downloads and extracts its x64 FFmpeg runtime on the first build; the WebView2 Runtime is needed to run WebRtcViewer.

```powershell
dotnet build .\OPNX.Samples.slnx -c Debug
```

## Run RTSP Viewer

![RTSP Viewer demo](docs/images/rtsp-viewer.gif)

Synthetic road footage passes through actual local RTSP and WPF decoding/display.

![OPNX RTSP Viewer](docs/images/rtsp-viewer.png)

FFmpeg initialized; source registration and MultiView before connection.

```powershell
dotnet run --project src/OPNX.Samples.RtspViewer
```

## Run WebRTC Viewer

![WebRTC Viewer demo](docs/images/webrtc-open-default-browser.gif)

Synthetic road input passes from local RTSP to actual WebRTC playback in the embedded viewer and a separate browser on the same PC.

![OPNX WebRTC Viewer](docs/images/webrtc-viewer.png)

RTSP input and browser player before connection.

```powershell
dotnet run --project src/OPNX.Samples.WebRtcViewer
```

Windows, .NET 10 and the Microsoft Edge WebView2 Runtime are required. Enter an `rtsp://` URL, optional account and password, then choose **Connect**. Use **Stop** to disconnect the source and all players. **Open in default browser** opens the same player in your default browser (Chrome/Edge recommended); the desktop application must remain running.

This sample uses OPNX.Lib RTSP-over-TCP input and WebRTC H.264 output, with a native HTML `<video>` player embedded through WebView2. It requires no FFmpeg binaries. Select an H.264 camera stream compatible with the negotiated browser profile; H.265 transcoding and audio forwarding are not included. The player shows received resolution, FPS and bitrate. A newly connected player waits for the next keyframe. Up to four local players can connect.

The relay binds to `127.0.0.1` on an automatically selected port and uses an ephemeral player path. Camera credentials remain in memory in the desktop process and are not placed in browser URLs or saved to configuration. Remote access, TURN and production authentication are outside this sample. Closing the application stops the relay and streams. Native DataChannelDotnet dependencies are supplied by OPNX.Lib; Windows x64 is recommended.

## Run YOLO Image Analysis

![YOLO26s detecting vehicles and pedestrians in an AI-generated traffic scene](docs/images/yolo-image-analysis.png)

This sample uses the [OPNX.AI](https://github.com/OPNXLabs/opnx-ai) NuGet package. The screenshot shows 31 detections from YOLO26s on an AI-generated traffic scene. The log reports model loading, image preparation, prediction and drawing times.

Install the .NET 10 SDK on Windows x64 and run the command from the repository root. Bring your own ONNX model and image. See [supported models and licensing](https://github.com/OPNXLabs/opnx-ai#models).

```powershell
dotnet run --project src/OPNX.Samples.Yolo
```

Choose the model version and task. Select `None` to use the model default. Choose CPU or CUDA, select the ONNX file, then open the image to start inference. CUDA requires compatible NVIDIA libraries. Click **Analyze** to repeat the run with the same settings.

## Run Playback Timeline

![Playback Timeline demo](docs/images/playback-timeline.gif)

This UI sample uses simulated events and generated thumbnails, without a camera or recording backend.

![OPNX Playback Timeline](docs/images/playback-timeline.png)

Simulated recording ranges, motion event selection and appearance settings.

```powershell
dotnet run --project src/OPNX.Samples.PlaybackTimeline
```

## Run 2D Map

![OPNX 2DMap editor](docs/images/2d-map.png)

A standalone floor-plan editor using the WPF 2D map control and the OPNX.UI.WPF NuGet package selected by its project.

```powershell
dotnet run --project src/OPNX.Samples.2DMap
```

- Choose **Background**, then add shapes, images, text, SVG paths or **Polyline**. The demo plan and camera path are generated by the sample; a camera, GIS key and database are not needed.
- For a polyline, select it in the shape list and click **Add item**, click vertices, then use **Finish line**, Enter or double-click. **Cancel line** / Esc cancels; Backspace removes the last vertex.
- Drag items and their resize/rotation handles. Use the right-hand property panel, **Apply properties**, stacking order, locking, undo/redo and blinking controls.
- The wheel zooms around the cursor. Drag an empty area, use the middle button or Space+drag to pan. **Fit to view** and **100%** reset the view; **Edit mode** switches editing on/off.
- **Save** / **Open** use `.opnxmap` JSON with embedded image data. This standalone sample does not implement V-specific device binding, alarms, server persistence or video popups.

## Run Control Gallery

![OPNX Control Gallery](docs/images/control-gallery.png)

Input, selection, date/time, command, navigation and progress controls.

![OPNX Control Gallery tree and paging](docs/images/control-gallery-data.png)

Grouped tree, search and desktop integration area.

```powershell
dotnet run --project src/OPNX.Samples.ControlGallery
```

One window groups input, selection, dates/time, buttons, navigation, progress, data, and desktop integration. Change `Theme` (OPNX.V Dark / Graphite / Light) and `Accent` (Blue / Teal / Amber) to update existing controls immediately; `Reset theme` restores the defaults. The sample uses independent palettes following OPNX.V's common-brush and control-style resource approach and does not reference OPNX.V projects.

The data section includes a searchable, paged flat list and a tree grouped by server; switch `Tree mode` to compare them. Enter a valid port to clear the validation error. Notifications use the current palette. The tray icon is opt-in, keeps the gallery visible, and is removed on exit. The current package's internal DateRangeSelector styles are adapted in the sample after its visual children are generated. Video controls remain covered by the existing viewer/timeline samples. No FFmpeg setup is needed for this gallery.

## Run System Monitoring

![OPNX System Monitoring](docs/images/system-monitoring.png)

Live local resource collection; the machine name is redacted.

```powershell
dotnet run --project src/OPNX.Samples.SystemMonitoring
```

Collection starts automatically at a two-second interval. `Stop` retains the last successful snapshot and timestamp; `Start collecting` resumes with a new collector. Set an interval from 1 to 60 seconds; changing it during collection restarts the monitor. CPU/process usage and network rates show a sampling state until a baseline is available. A newly appearing network interface also needs its own baseline.

The OPNX.UI dashboard uses `OpnxTitlebar`, `OpnxComboBox`, `OpnxNumericBox`, `OpnxButton`, `OpnxRadialProgressBar`, `OpnxTabControl`/`OpnxTabItem`, `OpnxCheckBox`, and `OpnxTreeListView`. Network, disk-volume capacity, and GPU details have separate tabs. Network rates are bytes per second; the list may include virtual/filter/loopback interfaces, so it is not summed into a potentially duplicated total. `Active interfaces only` filters by operational status. The process card describes this sample process, not every running process.

Missing nullable GPU values appear as `N/A`, meaning unsupported or unavailable; the SDK does not distinguish every missing-value cause. An empty GPU list means no data was returned, not necessarily that no GPU exists. Whole-collection errors retain the last successful values and show an error message. GPU support depends on the OS and driver; this WPF sample runs on Windows. Disk usage is capacity, not I/O throughput. It does not modify system settings, query remote machines, or require FFmpeg binaries.

The gallery, monitoring, RTSP viewer, timeline, and WebRTC viewer apps link the same `src/Shared/Themes/SampleTheme.cs` and `Controls.xaml` sources. Theme/accent changes update existing controls without restarting collection. No private OPNX.V project is referenced. WebRtcViewer additionally uses Microsoft WebView2 for browser playback.

## Run Protocol Chat

Open two terminals in the repository directory. Choose one transport and run its server command in the first terminal and client command in the second:

```powershell
# TCP (default: 127.0.0.1:9000)
dotnet run --project src/OPNX.Samples.ProtocolChat -- tcp server
dotnet run --project src/OPNX.Samples.ProtocolChat -- tcp client

# Local Named Pipe (default name: opnx-protocol-chat)
dotnet run --project src/OPNX.Samples.ProtocolChat -- pipe server
dotnet run --project src/OPNX.Samples.ProtocolChat -- pipe client

# Local SharedMemory (Windows only; default name: opnx-protocol-chat)
dotnet run --project src/OPNX.Samples.ProtocolChat -- shm server
dotnet run --project src/OPNX.Samples.ProtocolChat -- shm client
```

Both processes print `peer ready` when the common readiness exchange completes. Enter text to send a message. Use `/request hello` for an echo response, `/timeout` for a deliberately unanswered request, `/cancel` for cancellation, and `exit` or Ctrl+C to stop.

Optional arguments are `tcp server|client [IP] [port]`, `pipe server|client [pipe-name]`, and `shm server|client [channel-name]`. Both peers must select the same transport and endpoint. Bare `server`/`client` remains shorthand for TCP, but the project path is now `OPNX.Samples.ProtocolChat`.

## Run EntityStore

```powershell
dotnet run --project src/OPNX.Samples.EntityStore
```

## Shared UI Appearance

All five WPF samples use the same common-brush palettes and control styles from `src/Shared/Themes`. Switch theme and accent from the upper-right controls. The RTSP viewer uses a source panel, layout toolbar, and persistent status line; its registration dialog and video headers follow the same palette. Video surfaces remain black. The timeline keeps playback and selection in the main workspace and exposes dimensions, visibility, and colors in its right-hand appearance panel. Changing its theme preserves timeline data, selection, and playback state. Theme-aware recording colors maintain contrast in both light and dark modes. The current package's fixed timeline header labels are adapted inside the sample.

## FFmpeg Native Binaries

On its first build, RtspViewer downloads a Windows x64 FFmpeg 9.0-series LGPL shared ZIP directly from the upstream binary publisher, verifies checksums and automatically extracts seven DLLs. Visual Studio and `dotnet build` copy them to `FFMpeg/Lib/x64` in Debug and Release output; local `dotnet publish` output includes them too. No manual ZIP extraction or DLL copy is required. The first download needs internet access; later builds use the local cache.

The pinned version is `n9.0.2-39-g7adfbe40dc-20261031`. The repository contains restoration scripts and license/build information rather than DLLs. The URL, filename and SHA-256 are fixed instead of using `latest`; upstream monthly builds have a two-year retention policy. See [offline builds, download errors and replacement DLLs](docs/ffmpeg-runtime.md) and [third-party notices](THIRD-PARTY-NOTICES.md).

`Add camera` starts with the actual name `Lobby Camera`. Enter an RTSP URL; missing names/URLs and malformed URLs produce a validation dialog. Supply account/password only if required by the camera.

WebRtcViewer, PlaybackTimeline, ControlGallery and SystemMonitoring do not require native FFmpeg DLLs. If `FFMPEG initialize failed` appears, check for missing/blocked DLLs in the output directory and confirm x64 execution. Using a replaceable LGPL DLL does not by itself require publishing OPNX application source. Redistributing output that includes the DLLs requires compliance with the actual FFmpeg/dependency licenses, including applicable notices, corresponding-source access and library-replacement rights.

## Package Dependencies

All samples use NuGet package references rather than local OPNX source projects.

- `OPNX.Lib`: `0.1.0-preview.20261215.1`
- `OPNX.UI.WPF`: `0.1.0-preview.20261215.1`
- `OPNX.AI`: `0.1.0-preview.20261230.1` — YOLO source sample only

Both versions are published on NuGet.org. Default builds use their current APIs, including selectable timeline events, generated thumbnail previews and the generated loopback RTSP demo. Sibling-source references remain opt-in.

- `Microsoft.Web.WebView2`: `1.0.4258.31` — WebRtcViewer only; the WebView2 Runtime is a separate prerequisite.

Default OPNX package versions are managed centrally in [Directory.Build.props](Directory.Build.props). `2DMap` uses the same central UI version and obtains Lib transitively from that UI package. The WebView2 SDK version is pinned in the WebRtcViewer project.

## Evaluation And Code Reuse

- Personal learning, research, testing, and non-commercial evaluation are permitted.
- Internal non-production evaluation, proof of concept, and technical review by a commercial organization are also permitted under the license without separate written permission.
- Production use, customer-facing services, commercial/OEM integration, and redistribution require prior written permission.
- Permission to modify evaluation code does not grant permission to include it in a commercial product or redistribute modified copies.
- OPNX-owned code and dependencies have separate licenses. The repository's English license controls the final terms.

## Current SDK And Sample Versions

This repository provides nine source samples using NuGet packages; the December 15 ZIP contains the original eight. Available APIs depend on the selected package versions; the samples do not demonstrate every feature in current Lib/UI source.

| Current SDK source capability | This sample repository |
| --- | --- |
| RTSP input, decoding, and MultiView | `RtspViewer` |
| Multi-channel playback timeline | `PlaybackTimeline` |
| SkiaSharp 2D floor plans, item editing and polylines | `2DMap` |
| TCP / Named Pipe / SharedMemory messaging | `ProtocolChat` |
| In-memory EntityStore CRUD | `EntityStore` using the pinned package API |
| WebRTC media and Kestrel signaling | `WebRtcViewer`: H.264 video and local browser signaling |
| TCP file transfer and SharedMemory raw buffers | No dedicated runnable sample |
| Notifications, tray, and date/time input | `ControlGallery` |
| Remux and subtitles | No dedicated runnable sample |

The EntityStore sample uses `EntityColumn`, explicit entity/key types, and `FindCurrent<TEntity, TKey>`. It prints changed properties and original/current values, demonstrates direct property notifications, and shows that updates preserve the tracked object. In-memory inserts assign IDs explicitly. A direct property notification may not contain an original value; the output marks it as unavailable.

The selected packages use `FFmpeg.AutoGen 9.0.1.1`; supply compatible native FFmpeg libraries for the process architecture. The aggregate Lib package requires the ASP.NET Core 10 shared framework and brings DataChannelDotnet native assets. These dependencies also apply when a particular sample does not exercise WebRTC.

## Current SDK and Windows x64 evaluation

The Windows x64 ZIP verification below covers the eight original samples. Run the YOLO sample from source as described above.

All eight samples passed Windows x64 self-contained package builds and automated functional checks from extracted ZIPs using published Lib/UI `0.1.0-preview.20261215.1`. Tests ran on the current development PC; clean Windows, browser-downloaded archives and real-device ONVIF interoperability were not tested.

The eight original samples restore the published SDK packages by default and retain opt-in sibling-source builds. See [Windows x64 build, run and verification guide](docs/windows-x64.md) for package/source commands, EXE verification and remaining distribution gates.

Current builds add generated H.264 over real loopback RTSP to both viewers, individually selectable overlapping timeline events and generated click thumbnails, read-only map monitoring with simulated alarms, and finite functional verification for all eight samples. Camera input and existing map editing remain available. Demonstration images/alarms are explicitly synthetic.

Extract the Windows x64 samples ZIP. Run the EXE in each sample folder. Open the RtspViewer EXE and approve the FFmpeg download when prompted. The first download requires internet access. The app verifies the pinned FFmpeg runtime from the original distributor. After setup, the EXE can run offline. WebRtcViewer requires an existing WebView2 Runtime. See the [Windows x64 guide](docs/windows-x64.md) for offline setup.

## License

OPNX Samples is source-available, but it is not licensed as permissive open-source software.

The OPNX-owned sample code may be used for learning, evaluation, research, testing, and other non-commercial purposes. Commercial use, redistribution, OEM integration, or inclusion in commercial products or services requires prior written permission from OPNX.

Publishing these samples does not grant commercial or redistribution rights to OPNX.Lib, OPNX.UI, OPNX.AI, FFmpeg, or any other dependency. Each component remains subject to its own license.

See [LICENSE.txt](LICENSE.txt) for full terms. A Korean reference translation is available at [LICENSE.ko.txt](LICENSE.ko.txt). See [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) for dependency notices.

## Related Projects

- [OPNX.AI](https://github.com/OPNXLabs/opnx-ai)
- [OPNX.Lib](https://github.com/OPNXLabs/opnx-lib)
- [OPNX.UI](https://github.com/OPNXLabs/opnx-ui)

## Video Integration And Custom Development

OPNX works with customers to connect video to their existing systems and operator workflows. Start with a scoped paid proof of concept (PoC), then agree the development, integration, OEM supply or joint-development scope that the results support.

| Project need | Scope to discuss |
| --- | --- |
| VMS/NVR or an existing monitoring system | Camera connectivity, live viewing, recording/search and operator UI integration |
| RTSP/WebRTC streaming | Desktop or browser delivery, signaling and deployment constraints |
| AI or sensor events | Mapping external events to devices and timestamps, then connecting alarms and video review |
| Weather data and road-risk events | Data-source integration, event mapping and development/validation collaboration |

Object detection, black-ice detection and weather-linked road-risk handling are examples of potential project or validation work. They are not claims of completed field deployments, certification, validated safety performance or generally available OPNX features.

### From A Paid PoC To Delivery

1. Share the existing system, video/data interfaces, operator scenario and deployment constraints.
2. Agree a narrow paid PoC, inputs, deliverables and acceptance criteria before work begins.
3. Use the results to agree the implementation, delivery, source-code rights, support and commercial permissions in writing.

For a project discussion, contact **opnx@opnx.kr** or visit [OPNX](https://www.opnx.kr/). A useful first brief names the system to integrate, the expected input/output and one workflow to demonstrate. Do not send credentials or private footage in the initial inquiry.

Public SDK code and samples provide a technical evaluation entry point. Internal non-production evaluation is distinct from paid customer work; the public license does not authorize production, customer-facing use, commercial integration or redistribution. SDK-only licensing can also be discussed where it fits the project.

## Commercial And OEM Inquiries

Discuss video integration, scoped paid PoCs, custom development, OEM delivery or joint development for your existing system. Development deliverables, permitted use/distribution, source-code delivery and modification rights, and support are agreed separately in writing. A project inquiry or PoC discussion does not itself grant these rights.

- Website: [OPNX](https://www.opnx.kr/)
- Project inquiries: **opnx@opnx.kr**

Source-available OPNX code is not open-source software. The public license permits learning, evaluation, research, testing and non-commercial use within its terms, including internal non-production evaluation, proof-of-concept work and technical review by commercial organizations. It does not permit production, customer-facing or revenue-generating use, redistribution, sublicensing or inclusion in a commercial product or service. Commercial use and redistribution require prior written permission. The English license controls; dependencies and third-party notices remain separate.

## Security And Contributions

- Report security issues privately as described in [SECURITY.md](https://github.com/OPNXLabs/opnx-samples/blob/master/SECURITY.md).
- Review [CONTRIBUTING.md](https://github.com/OPNXLabs/opnx-samples/blob/master/CONTRIBUTING.md) before opening an issue or proposing a change.

## AI Development Assistance

These samples were developed with assistance from AI coding tools. Builds and selected runtime scenarios have been verified, but behavior may vary across environments. Review and test the samples in your target environment before use.
