# Báo cáo bóc tách mã nguồn & tài nguyên — Business Tour (iOS IPA v2.21.1)

## 1. Định danh mục tiêu & Kiểm chứng (Target Fingerprint)

- **File nguồn:** `c:\Users\MD15\Downloads\com.eightfloor.businesstour.f2p.appstore-2.21.1-Decrypted.ipa`
  - **Kích thước:** 389,117,182 bytes (`3,243` entries trong archive)
  - **SHA-256 (REA `open_binary`):** `0b21a1fbe26028de114b85ed3bdf77a4ea012e7ab43fc01741a905096d7faa51`
- **Bundle ID:** `com.eightfloor.businesstour.f2p.appstore` (`Info.plist.json`)
- **Phiên bản:** `2.21.1` (`CFBundleVersion: 0`), `MinimumOSVersion: 15.0`, `DTPlatformVersion: 26.2`, `DTXcodeBuild: 17C529`
- **Engine & Runtime:** **Unity `6000.0.58f2` (IL2CPP v31, iOS ARM64)**
  - `Payload/BusinessTour.app/BusinessTour`: `87,952` bytes, Mach-O 64-bit ARM64 (`cputype=0x100000C`, `filetype=2` `MH_EXECUTE`), `cryptid=0` (đã giải mã).
  - `Payload/BusinessTour.app/Frameworks/UnityFramework.framework/UnityFramework`: `116,974,112` bytes, Mach-O 64-bit ARM64 (`filetype=6` `MH_DYLIB`), `cryptid=0` (đã giải mã, chứa toàn bộ mã máy biên dịch từ C# IL2CPP).
  - `Payload/BusinessTour.app/Frameworks/EOSSDK.framework/EOSSDK`: `11,799,840` bytes, Mach-O 64-bit ARM64 (`filetype=6` `MH_DYLIB`), `cryptid=0` (đã giải mã).
  - `Payload/BusinessTour.app/Data/Managed/Metadata/global-metadata.dat`: `18,540,328` bytes, magic `0xFAB11BAF`, version `31` (không mã hóa).

---

## 2. Kết quả & Giới hạn của REA MCP Server trên Windows x64

### Đã thực thi thành công qua REA
- `open_binary` trên file `.ipa`: xác nhận `format: ipa`, `kind: archive`, SHA-256 khớp.
- `inspect_artifact`: Evidence ID `ev_b4cc5fd1c1a050844425b87f3eb9c6fcad1194593d65c899fbf3d879f1000f1e` (`0` integrity contradictions; liên kết `inventory_artifact` `ev_f33d7a7396cb74bd1b2e6a91503f75f9bb7709fcf3bc4b263e50808161b63380` gồm `3,236` nodes, `3,243` edges).
- `extract_artifact`: Evidence ID `ev_55029ec2d587d3bf51b41aa0884e59acc68550e9fa137c281a6d6172327de9de`, giải nén an toàn `3,243` file vào thư mục tạm REA (`containment_verified: true`, `0` integrity contradictions).
- `export_evidence_bundle`: xuất toàn bộ bundle chứng cứ (`8,941,977` bytes, `3` records) ra `businesstour_re/rea_ipa_evidence.json`.
- `trace_dylib_resolution` (`architecture: arm64`):
  - `BusinessTour` (`ev_fd9ec9442f3df8b59632605886304f88b0e906da25a4db5782be22e65cd7baf4`): `6` `LC_LOAD_DYLIB` system edges (`StoreKit`, `Foundation`, `CoreFoundation`, `libobjc.A`, `libc++.1`, `libSystem.B`), `rpaths: ["@executable_path/Frameworks"]`, `0` findings.
  - `UnityFramework` (`ev_a7324558efc2697e6917ce3eb04342708a50f58e96167e3e422681c6da250ea`): `58` `LC_LOAD_DYLIB` edges (bao gồm `@executable_path/Frameworks/EOSSDK.framework/EOSSDK` và các framework iOS/Swift chuẩn), `0` findings. Đã lưu tóm tắt tại `businesstour_re/rea_dylib_trace.json`.
- `close_binary`: đã đóng session REA sạch sẽ.

### Giới hạn host Windows x64 của REA (Quan sát từ `binary_session`)
- Các công cụ macOS-only của REA (`inspect_macho`, `inspect_plist`, `inspect_asset_catalog`, `inspect_signature`, `list_architectures`, `hopper`) trả về `unsupported_host` trên Windows (`win32`).
- Provider `ghidra` ở trạng thái `not_configured` (`GHIDRA_INSTALL_DIR` chưa cấu hình; hơn nữa bản Windows Ghidra P0 của REA chỉ nhận PE x86/x64, không nhận Mach-O ARM64).
- Provider `ida` ở trạng thái `not_configured` (`REA_IDA_MCP_CONFIG` chưa cấu hình).
- **Hệ quả kỹ thuật:** Không thể decompile phần thân hàm ARM64 (machine code) trong `UnityFramework` trực tiếp bằng REA trên môi trường hiện tại. Toàn bộ phần cấu trúc C# (assemblies, namespaces, class/struct/interface/enum, fields, properties, events, method signatures, tokens) và string literals được tái tạo đầy đủ từ `global-metadata.dat`, và toàn bộ cấu hình/ngôn ngữ/Mach-O headers được bóc tách qua script Python trong `businesstour_re/scripts/`.

---

## 3. Cấu trúc mã nguồn C# đã bóc tách (`metadata/`)

Tổng cộng trong `global-metadata.dat` (IL2CPP v31):
- **130** assemblies (`images`)
- **21,500** type definitions (`types`)
- **139,829** methods
- **82,042** fields
- **29,334** properties
- **2,330** events
- **136,462** parameters
- **28,922** string literals (`metadata/string_literals.json`)

### Các Assembly cốt lõi của game (đã tái tạo header `.cs` tại `metadata/cs_headers/` & `metadata/dump_game_all.cs`)
| Assembly | Types | Methods | Fields | Vai trò chính |
| --- | ---: | ---: | ---: | --- |
| `Assembly-CSharp.dll` | 5,623 | 36,429 | 17,823 | Logic game chính (`BusinessTour` 2,547 types, `Navigation` 59, `BusinessTour.Offers` 42, `BusinessTour.VoiceChat` 16, `BusinessTour.UserGeneratedContent` 15, `BusinessTour.BuildingConfig` 13, `BusinessTour.Defs` 13, MessagePack formatters/decoders) |
| `Assembly-CSharp-firstpass.dll` | 947 | 4,995 | 2,787 | UniRx (`337+` types), `IngameDebugConsole`, `DG.Tweening`, `CodeStage.AdvancedFPSCounter`, `UnityEngine.SignInWithApple` |
| `Creobit.Backend.Core.dll` | 68 | 203 | 120 | Giao diện lõi backend (`Store`, `User`, `Inventory`, `Wallet`, `Auth`, `Link`) |
| `Creobit.Backend.PlayFab.dll` | 63 | 282 | 130 | Triển khai PlayFab backend |
| `Creobit.Backend.Unity.dll` | 29 | 134 | 73 | Tích hợp Unity IAP / Store |
| `ResourceManagement.dll` | 23 | 65 | 42 | Quản lý AssetPacks / Resource loading |
| `Creobit.Localization.dll` | 22 | 74 | 35 | Hệ thống đa ngôn ngữ (`AssetLoaderResources`, v.v.) |
| `Creobit.Backend.AppStorePlayFab.dll` | 16 | 57 | 42 | Cầu nối App Store IAP <-> PlayFab |
| `Creobit.Advertising.Core.dll` | 15 | 24 | 22 | Core quảng cáo |
| `Creobit.Adverising.Dummy.dll` | 11 | 26 | 14 | Stub/Dummy quảng cáo |
| `Creobit.Backend.IosPlayFab.dll` | 11 | 17 | 14 | Auth/Link iOS PlayFab |
| `Creobit.Backend.AppStore.dll` | 8 | 5 | 7 | Store AppStore |
| `Creobit.Adverising.Unity.dll` | 7 | 7 | 12 | Unity Ads adapter |

### Các SDK bên thứ ba nổi bật trong game
- **Networking & Voice:** `Photon3Unity3D.dll`, `PhotonRealtime.dll`, `PhotonUnityNetworking.dll`, `PhotonVoice.API.dll`, `EOSSDK.framework` (Epic Online Services).
- **Backend & Analytics & Auth:** `PlayFab.dll`, `Firebase.App.dll`, `Firebase.Analytics.dll`, `Firebase.Crashlytics.dll`, `Firebase.Messaging.dll`, `UnityEngine.SignInWithApple`, Google Sign-In.
- **Serialization & Anti-Cheat:** `MessagePack` (sinh mã sẵn trong `Assembly-CSharp`), `Newtonsoft.Json.dll`, `ACTk.Runtime.dll` (Anti-Cheat Toolkit — quan sát thấy `ObscuredInt` trong `GameConfig.json`).
- **UI & Animation:** `DOTween.dll`, `spine-csharp.dll`, `spine-unity.dll`, `GAF.dll`, `FancyScrollView.dll`, `Coffee.SoftMaskForUGUI.dll`.

---

## 4. Cấu hình & Dữ liệu đã trích xuất (`configs/`)

Quét `16` Unity AssetBundles / `.assets` (`Data/Raw/*.unity3d` và `Data/resources.assets`):
- **33 MonoBehaviour configs** từ `configs_bundle.unity3d` đã giải mã thành JSON đầy đủ tại `configs/bundles/configs_bundle/`:
  - `GameConfig.json`, `PricesConfig.json`, `BetValuesConfig.json`, `LeagueRequirementConfig.json`, `TournamentCustomizationConfig.json`, `TutorialConfig.json`, `TutorialConfigBTKids.json`, `CustomItemSet.json`, `DailyTasksDescriptions.json`, `UIScreensConfig.json`, `CameraConfig.json`, `ColorsConfig.json`, `StoreLinksConfig.json`, `Achievements{Steam,EGS,PSN,Xbox}.json`, v.v.
- **41 TextAssets** từ `resources.assets` tại `configs/bundles/resources/`:
  - Bộ từ điển localization (28+ ngôn ngữ, bao gồm `vi-VI.txt`, `en-EN.txt`, `ja-JA.txt`, `ko-KO.txt`, `zh-ZH.txt`, v.v.), `BadWords.txt`, `TitleDataKeysConfig.txt`, `UserDataKeysConfig.txt`, `IAPProductCatalog.txt`, `BillingMode.txt`, `config.txt`, `languages.txt`, `AppleTransferedIds.txt` (33.8 MB).
- **File cấu hình cấp app/Unity** tại `configs/`:
  - `Info.plist.json`, `GoogleService-Info.plist.json`, `ScriptingAssemblies.json`, `RuntimeInitializeOnLoads.json`, `boot.config`, `UnityServicesProjectConfiguration.json`, `google-services-desktop.json`, `StreamingAssets.manifest`, `configs_inventory.json`.

---

## 5. Giới hạn & Bước tiếp theo nếu cần decompile thân hàm C#

1. **Giới hạn hiện tại:**
   - Trong `metadata/cs_headers/` và `metadata/dump_game_all.cs`, các kiểu tham chiếu trực tiếp tới `TypeDefinition` đã được ánh xạ sang tên C# đầy đủ; các kiểu composite/generic/primitive/array lưu trong `MetadataRegistration.types` của `UnityFramework` được giữ dạng `Type#<idx>`.
   - Thân hàm (method bodies) nằm dưới dạng mã máy ARM64 trong `UnityFramework` (`__TEXT`, ~103 MB), chưa được dịch ngược sang pseudocode C/C#.
2. **Cách tiếp tục khi cần đọc logic chi tiết của hàm:**
   - Chạy `Il2CppDumper` hoặc `Cpp2IL` đối với cặp `UnityFramework` + `global-metadata.dat` để sinh `dump.cs` có địa chỉ RVA từng hàm và `il2cpp.h` / script ánh xạ symbol.
   - Nạp `UnityFramework` cùng script ánh xạ symbol vào **Ghidra** hoặc **IDA Pro** (và có thể gắn `REA_IDA_MCP_CONFIG` nếu muốn REA gọi IDA MCP trực tiếp) để decompile chính xác các hàm cần phân tích theo RVA.
