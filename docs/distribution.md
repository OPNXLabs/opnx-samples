# Distribution notes / 배포 정리

## English

The separate-download Windows x64 ZIP contains RtspViewer and its pinned download manifest. Users obtain FFmpeg directly from its publisher. The FFmpeg source review below applies to output that redistributes the DLLs. See the [Windows x64 guide](windows-x64.md).

These notes separate dependency-license obligations from optional platform testing. The original licenses control.

| Component | Distribution requirements to address |
| --- | --- |
| MIT/BSD | Preserve original copyright, license text and applicable disclaimers. |
| Apache-2.0, including OpenSSL 3 | Preserve the license, existing copyright/attribution and applicable upstream NOTICE; identify changes if made. |
| libdatachannel — MPL-2.0 | Preserve notices and tell recipients how to obtain the covered library source under MPL. Valid upstream instructions can be retained for an unchanged redistribution; confirm that they apply to the library supplied and that the source is available. |
| FFmpeg — selected LGPLv3 shared build | Preserve LGPL/GPL and copyright notices, meet applicable corresponding-source access requirements for covered components, and preserve library modification/replacement and related debugging rights. Use a source-provision method allowed by the license. Third-party hosting may be used where that method permits, with availability confirmed. |

There is no blanket requirement here to rebuild every unmodified dependency yourself or reproduce every binary bit-for-bit. Applicable corresponding-source/build-material obligations still apply. MIT binaries do not require source delivery merely because they are redistributed. OPNX-owned code and dependency terms remain separate.

### Current status

- The collector now includes SDK `third_party_licenses` directories in full, including MIT/Apache/BSD filenames. Existing ZIPs do not update automatically.
- FFmpeg version/configuration and LGPL/GPL texts are included. Source access for the selected library build and covered dependencies still needs confirmation.
- The libdatachannel source route has been identified: the exact package commit and matching native DLL are available in a public repository, and the introducing commit identifies v0.24.1. Original native/submodule/OpenSSL notices and source hashes are preserved; see the native source-access guide.
- OpenSSL DLL resources identify 3.6.0. Preserve its Apache license and applicable original notices; generic license text does not replace existing copyright/NOTICE material.

### Optional platform checks

All eight samples passed current-PC functional/shutdown checks. Clean Windows, browser-download/MOTW, multiple DPI, manual tray/notification placement and physical devices are separate release-quality checks, not additional MIT/MPL/LGPL obligations. Pre-release labels do not replace license conditions. No blanket legal clearance is asserted.

## 한국어

Windows x64 실행 ZIP의 별도 다운로드 구성은 RtspViewer와 고정 버전 정보를 제공합니다. 사용자는 원 배포처에서 FFmpeg를 받습니다. 아래 FFmpeg 검토 내용은 DLL을 포함해 재배포하는 출력물에 적용됩니다. [실행 안내](windows-x64.md)를 확인하세요.

대부분의 MIT·BSD 구성요소는 원래 저작권·라이선스·면책 고지를 보존하면 됩니다. Apache-2.0 구성요소는 라이선스와 원래 저작권·표시·해당 NOTICE를 유지하고 수정했다면 그 사실을 표시합니다.

추가로 확인할 대상은 두 가지입니다.

1. **libdatachannel(MPL-2.0):** 고지와 해당 라이브러리의 소스 취득 안내를 보존합니다. 수정하지 않은 배포본의 적절한 상위 배포자 안내를 유지하는 방법도 가능하며, 실제 배포 라이브러리에 적용되는 안내이고 소스를 취득할 수 있는지 확인합니다.
2. **FFmpeg(현재 LGPLv3 shared):** 라이선스·저작권 고지, 적용 구성요소의 대응 소스 접근과 라이브러리 교체·수정·관련 디버깅 권리를 유지합니다. 원문이 허용하는 소스 제공 방식을 사용해야 하며 제3자 제공을 활용할 수 있는 방식에서는 실제 이용 가능성을 확인합니다. 대응 소스에 필요한 빌드 자료의 의무는 남습니다.

모든 미수정 라이브러리를 직접 재빌드하거나 비트 단위 재현을 완료해야 한다는 일괄 요구는 두지 않습니다. MIT 바이너리를 배포한다는 이유만으로 해당 소스 제공을 요구하지도 않습니다. 원문 의무와 OPNX 자체 조건은 각각 적용됩니다.

**반영:** SDK의 `third_party_licenses` 전체를 수집하도록 수정하고 누락된 MIT·Apache·BSD 원본을 실행 폴더에 보완했습니다. 기존 ZIP은 자동 갱신되지 않습니다.

**확인 필요:** FFmpeg와 적용 의존성의 대응 소스 제공 정리가 남아 있습니다. libdatachannel은 현재 DLL과 일치하는 공개 패키지 커밋 및 v0.24.1 소스 경로를 확인했고, 하위 라이브러리·OpenSSL 원본 고지를 보완했습니다. 상세 내용은 네이티브 소스 안내를 확인하세요.

**권장 검증:** 깨끗한 Windows·브라우저 다운로드·다중 DPI·트레이·실장비 테스트는 품질 검증으로 따로 관리합니다. 현재 PC에서 8개 EXE의 기능·종료는 통과했습니다. 이를 MIT/MPL/LGPL이 추가로 요구하는 조건처럼 취급하지 않습니다.

## References / 근거

- [MIT](https://opensource.org/license/mit)
- [Apache-2.0](https://www.apache.org/licenses/LICENSE-2.0)
- [Mozilla MPL FAQ Q7/Q8](https://www.mozilla.org/en-US/MPL/2.0/FAQ/)
- [MPL-2.0](https://www.mozilla.org/en-US/MPL/2.0/)
- [FFmpeg legal guidance](https://ffmpeg.org/legal.html)
- [LGPLv3](https://www.gnu.org/licenses/lgpl-3.0.html)
- [GPLv3 section 6](https://www.gnu.org/licenses/gpl-3.0.html#section6)


## Follow-up — 2026-12-15

Native source access: [guide](native-source-access.md), [exact source manifest](native-licenses/SOURCE-MANIFEST.json). libdatachannel is resolved; FFmpeg remains separate. The old repository URL is retained as package provenance, not used as the only source link.

FFmpeg: exact core source `7adfbe40dcde598f93a6963d2f7b22cd75202ccc` and builder `5031c6f1082414e53688d39e521849905071070d` were retrieved. Selected recipe sources were inspected and original notices collected. A source archive of a parent repository does not automatically include nested submodules, Cargo vendored dependencies, Meson downloads or Opus external model data. These must not be mislabeled as a complete corresponding-source bundle.

FFmpeg 본체와 빌드 자료·다수 의존성 소스는 확보했습니다. 하위 모듈·Cargo 의존성·Meson 추가 다운로드·Opus 외부 모델 등을 포함하는 전체 소스 묶음은 아직 완성되지 않았으므로 이 항목은 완료로 표시하지 않습니다. 직접 재빌드가 필수라는 뜻이 아니라, 선택한 소스 제공 방법이 실제 포함 소스까지 적용되는지의 확인입니다.
