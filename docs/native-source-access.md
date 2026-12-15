# Native source access / 네이티브 소스 취득 안내

## English

DataChannelDotnet 1.3.1 wraps libdatachannel. Its old package repository URL currently returns 404. The package's exact commit is available in the public repository below; the Windows x64 `datachannel.dll` Git blob `877257a58d386f13e97ac8bdcf77b30d09744938` matches the installed NuGet DLL. The introducing commit identifies libdatachannel v0.24.1. No native library changes were made by OPNX.

- [DataChannelDotnet package commit and MIT source](https://github.com/cephalofi/DataChannelDotnet/tree/c4d8a94a083cd2acffe253762afcecb72c079210)
- [Native update commit identifying v0.24.1](https://github.com/cephalofi/DataChannelDotnet/commit/6345e3cf125ffa8ea34676754f6a7932b0a6979c)
- [libdatachannel v0.24.1 covered source under MPL-2.0](https://github.com/paullouisageneau/libdatachannel/tree/v0.24.1)
- [Original native build workflow](https://github.com/cephalofi/DataChannelDotnet/blob/c4d8a94a083cd2acffe253762afcecb72c079210/.github/workflows/Update-Bindings.yml)
- [OpenSSL 3.6.0 source and original Apache-2.0 license](https://github.com/openssl/openssl/tree/openssl-3.6.0)

The accompanying `native-licenses/SOURCE-MANIFEST.json` identifies the exact submodule revisions for plog, usrsctp, libjuice, libsrtp and JSON, with downloadable upstream source archives and SHA-256 hashes. Preserve the original texts in `native-licenses/`; those third-party terms govern their components independently of OPNX. The covered source is available under the upstream licenses, including MPL-2.0 for libdatachannel. Do not apply OPNX restrictions to those source rights.

Source checkout including the pinned submodules (Git required):

```text
git clone --branch v0.24.1 --recurse-submodules https://github.com/paullouisageneau/libdatachannel.git
```

The native workflow records the upstream Release build configuration; reconstructing every binary bit-for-bit is not a condition asserted by these notes. Source archives and license texts were retrieved and hashed locally on 2026-12-15. No replacement binaries were introduced.

This resolves the previously unidentified native-source route. FFmpeg's separate source/build/dependency review is described in DISTRIBUTION.md (or docs/distribution.md in the source repository); these native notices do not clear FFmpeg.

## 한국어

DataChannelDotnet 1.3.1의 예전 저장소 URL은 404이지만 같은 패키지 커밋이 남아 있는 공개 저장소를 확인했습니다. 현재 NuGet의 Windows x64 DLL과 공개 저장소 DLL의 Git blob이 일치하며, DLL 추가 커밋은 libdatachannel v0.24.1 업데이트임을 명시합니다. OPNX가 네이티브 라이브러리를 수정하거나 교체하지 않았습니다.

위 링크에서 MPL-2.0이 적용되는 libdatachannel v0.24.1 원본 소스와 원래 빌드 워크플로를 취득할 수 있습니다. 하위 라이브러리의 정확한 커밋·원본 소스 URL·SHA-256은 SOURCE-MANIFEST.json에 있으며, 원본 라이선스·고지는 native-licenses 폴더에 보존했습니다. OpenSSL 3.6.0 원본 고지도 함께 제공합니다. 제3자 소스에 대한 원래 권리를 OPNX 조건으로 제한하지 않습니다.

이전의 libdatachannel 소스 경로 미확인 항목은 해결했습니다. FFmpeg의 별도 의존성·대응 소스 검토까지 완료했다는 의미는 아닙니다.
