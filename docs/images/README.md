# Image Assets / 이미지 안내

The original six previews were captured from Release builds in OPNX.V Dark / Blue. RTSP was refreshed on 2026-11-08 after bundling FFmpeg; 2DMap was refreshed on 2026-11-19; other captures are from 2026-11-07. Each full window retains its proportions on a 1280 × 960 canvas. These are actual UI screenshots, not mockups.

기존 미리보기 6개는 OPNX.V Dark / Blue 테마의 Release 실행 화면입니다. RTSP는 FFmpeg 포함 후 2026-11-08에 다시 캡처했고 2DMap은 2026-11-19에 갱신했고 나머지는 2026-11-07 화면입니다. 전체 창 비율을 유지한 1280 × 960 캔버스의 실제 화면입니다.

| File | Capture state / 캡처 상태 |
| --- | --- |
| `yolo-image-analysis.png` | YOLO26s, CUDA, AI-generated traffic scene, 2560 × 1392 / YOLO26s, CUDA, AI 생성 교통 장면, 2560 × 1392 |
| `rtsp-viewer.png` | FFmpeg initialized; empty source list and 2×2 MultiView before connection / FFmpeg 초기화 완료, 소스 등록 전 2×2 MultiView |
| `webrtc-viewer.png` | Before connection; no camera credentials or private video / 연결 전, 인증정보·비공개 영상 없음 |
| `playback-timeline.png` | Simulated recording ranges and event selection / 모의 녹화 구간·이벤트 선택 |
| `2d-map.png` | Release, public NuGet packages, generated floor plan, selected camera and polyline / Release·공개 NuGet 패키지, 자체 생성 도면·선택 카메라·폴리라인 |
| `control-gallery.png` | Basic controls and intentional port validation / 기본 컨트롤·의도된 Port 검증 예제 |
| `control-gallery-data.png` | Grouped tree and desktop integration / 계층형 트리·데스크톱 통합 |
| `system-monitoring.png` | Live resource metrics; machine name redacted / 실제 자원 수집, PC 이름 가림 |
| `opnx-v-live-monitoring.png` | Separate OPNX.V product context / 별도 OPNX.V 제품 소개 |
| `rtsp-multi-live-viewer.png` | Historical file retained for existing references / 기존 참조를 위한 과거 화면 |

Both READMEs use the same current assets. No real camera endpoints, credentials, private video or temporary player URLs are included in the new sample captures. The gallery IP address is built-in demonstration data. Verify image links and rendering after replacement.

한영 README는 같은 최신 이미지를 사용합니다. 새 샘플 캡처에는 실제 카메라 주소·인증정보·비공개 영상·임시 플레이어 URL이 없습니다. 갤러리 IP 주소는 기본 예제 데이터입니다. 교체할 때 링크와 렌더링을 확인하세요.

The starting-point table shows seven 240px previews linked to the original images. Run sections also include the representative screenshots; ControlGallery retains its additional tree capture. Console samples have no preview. / 선택 표에는 원본 이미지로 연결되는 240px 미리보기 7개를 넣고, 상세 실행 안내에도 대표 화면을 첨부합니다. ControlGallery의 트리 보조 화면은 유지하며 콘솔 샘플에는 미리보기를 넣지 않습니다.

## 2DMap preview / 2DMap 미리보기

`2d-map.png` is the actual WPF-rendered Release view captured on 2026-11-19 using public NuGet packages OPNX.UI.WPF `0.1.0-preview.20261119.3` and OPNX.Lib `0.1.0-preview.20261119.1`. Like the other previews, it uses OPNX.V Dark / Blue and a 1280 × 960 canvas; the full window keeps its proportions. The generated floor plan, camera paths and polyline contain no customer artwork or device credentials.

`2d-map.png`는 공개 NuGet 패키지 OPNX.UI.WPF `0.1.0-preview.20261119.3`과 OPNX.Lib `0.1.0-preview.20261119.1`을 사용하는 Release 화면을 2026-11-19에 WPF로 렌더링한 캡처입니다. 다른 미리보기와 같은 OPNX.V Dark / Blue 테마와 1280 × 960 캔버스에 전체 창 비율을 유지합니다. 자체 생성 도면·카메라 경로·폴리라인만 사용하며 고객 이미지나 장치 인증정보는 포함하지 않습니다.
