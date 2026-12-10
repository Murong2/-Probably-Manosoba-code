# Technical Audit — Workshop Item 3850936686

**Item:** 可能是魔法少女 (WitchVisitors)
**Game / AppID:** Probably Stolen — 4348910
**Mod version audited:** 1.3.31
**Audit date:** 2026-12-10
**Author:** MuR

This audit is provided together with the complete source so Steam Support and players can verify what the mod does. All claims below are reproducible from the source in this repository.

## 1. What this mod is

A single-player content mod: custom characters, dialogue, items and UI panels, implemented through the game's own mod API (`ItemDirectory`, `ModHelper`, `PlayerStore`) plus Harmony patches that the game's built-in mod loader applies to its own managed assemblies at load time. It does **not** include, download or execute any third-party program.

## 2. Files shipped in the Workshop upload

- 82 files, 5,986,630 bytes (~5.7 MB): `manifest.xml`, `WitchVisitors.dll`, `Textures/**` (77 PNG), `Books/*.json` (3).
- No `.exe`, `.bat`, `.ps1`, no DLL other than the one mod assembly, no archives, no obfuscated blobs.
- The complete source and every uploaded file's SHA-256 are in this repository ([FILE_HASHES.sha256](FILE_HASHES.sha256)).

Key hashes (SHA-256):

| File | Size (bytes) | SHA-256 |
|---|---|---|
| `WitchVisitors.dll` (v1.3.31) | 186,880 | `1df5f0a0f784b627a21ddfcb05a27416dfc525cc7ffdd38487037a70ae508548` |

## 3. Assembly dependencies (all provided by the game, none bundled)

`WitchVisitors.dll` references only:

- `Assembly-CSharp` (game code)
- `UnityEngine`, `UnityEngine.CoreModule`, `UnityEngine.InputLegacyModule`, `UnityEngine.UI`, `Unity.TextMeshPro` (Unity runtime shipped with the game)
- `0Harmony` (patch library shipped with the game)

All references are declared `Private=false` / `Copy Local=false`: no copies of these libraries are redistributed.

## 4. Behavior audit — no network / process / registry / arbitrary file access

Full source: 33 C# files, 10,900 lines. Automated scans for the following APIs returned **zero usages**:

`Process.Start`, `System.Diagnostics.Process`, `HttpClient`, `WebClient`, `WebRequest`, `Socket`, `TcpClient`, `UdpClient`, `Microsoft.Win32.Registry`, `DllImport`, `Marshal.*`, `Assembly.Load`, `Reflection.Emit`, `Environment.Exit`, `File.Write*`, `File.Delete`, `Directory.Delete`, `CreateSubKey`.

Notes on the two string matches a naive scanner may flag:

- `System.Diagnostics.Stopwatch` is used only to measure the duration of one in-game sale for performance logging.
- The substring `Registry` comes from the game's own `AppraisalItemRegistry` / `PlantRegistry` / `LootRegistry` types and the mod's item registrations, not from `Microsoft.Win32.Registry`.

The mod contains **no P/Invoke, no native code, no packing, no obfuscation, no ILMerge, and no reflection-based loading of external files**.

### What it actually does at runtime

- Harmony prefixes/postfixes on a small set of game methods (dialogue flow, sale completion, customer dismissal, day transitions) — 30 patch attributes in total.
- Reads and writes game state through public game APIs (`PlayerStore`, `ModHelper`, `EmporiumEntry`).
- Persists progress through the game's own save-data API (`PlayerStore.modData`).
- One `PlayerPrefs` boolean key (`witch_visitors.debug_keys`) toggles optional debug hotkeys in the mod's own settings section.

No sockets, no HTTP, no child processes, no native injection, no writes outside game save data.

## 5. Capabilities

`manifest.xml` declares `<Capabilities />` — none of the game's permission categories are requested (`files`, `network`, `process`, `dynamic-code`, `native`, `reflection-external`, `steam`, `steam-auth`, `threads`, `window`). Harmony patching by the game's own loader does not require `dynamic-code`.

## 6. Build reproducibility

- .NET SDK 11 (`11.0.100`), target `netstandard2.1`, `dotnet build -c Release`.
- Build produces the DLL listed above; no post-build binary modification or packing.
- See [README.md](README.md) for build instructions.

## 7. Contact / re-upload note

The original Workshop item was removed as harmful content in December 2025 and the account was briefly restricted (later lifted). The mod is being re-published with full source and this audit. If a specific file, hash, or behavior caused the flag, please identify it and it will be removed or modified.

---

# 附：中文摘要

- 单机内容模组，游戏自带 Harmony 加载器打补丁；上传包没有可执行文件、脚本、下载器或第三方 DLL。
- 上传 82 个文件、约 5.7 MB；依赖全部为游戏自带程序集，`Private=false`，不随包分发。
- 源码 33 个 C# 文件、10,900 行；扫描确认：无网络、无进程、无注册表、无任意文件读写、无 P/Invoke、无加壳/混淆/反射加载外部文件。
- 进度只存游戏自己的 `PlayerStore.modData`；能力声明为空，不申请任何权限。
- 源码、构建方式与文件哈希均公开，可完整复现。
