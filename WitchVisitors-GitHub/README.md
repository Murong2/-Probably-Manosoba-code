# 可能是魔法少女 (WitchVisitors)

A content mod for the single-player game **Probably Stolen** (Steam AppID 4348910). It adds 14 magic-girl characters with story nodes, dialogue, items and a small number of UI panels, using the game's own mod API and Harmony patches applied by the game's built-in mod loader.

Steam Workshop item: **3850936686** (being re-published after a wrongful removal; see [AUDIT.md](AUDIT.md)).

## Features

- 14 characters with portraits, each with custom 问候 / 成交 / 被拒 / 结束语 lines.
- Main story with two parts (day 4–34 and after day 37), 30+ nodes, branch choices, multiple endings.
- Requirements: buying, selling, donation and monetary-value checks; unmet requirements revisit after 3 days.
- Random customers and side quests, unlocked progressively by story nodes; configurable per save.
- 14 "魔女礼赠" gift items, 10 "监牢之物" items, a safe that accepts any owned item, two readable photos, a hand-written note.
- A recurring "神秘的拾荒客" that sells scavenger goods plus jail items.
- Six one-time story NPCs (mercenary, fan, thief, gossip, revolutionary, upper-class citizen) with vanilla-style trading behavior.
- "Execution-device art" production chain (v1.3.29): a day-19 story client, a 400-credit Wilde service that hands over a forge, an assembler and a phone slip, seven craftable parts (20/20/50/20/50/80/80 credits), eleven devices (own `special_art` item type, 120–300 credits), a hydroponic sapling grown for lumber, and two phone-summoned art buyers (the special one starts at a 900-credit budget and pays triple for devices matching 1-2 demanded tags); dialling the art contact never falls back to the vanilla bug dialog. Hollow-centred item art is now clickable over its whole footprint. Details in [DESIGN.md](DESIGN.md).

## Building

Requires **.NET SDK 11** (or a recent .NET SDK targeting `netstandard2.1`).

```bat
dotnet build WitchVisitors.csproj -c Release
```

The game assemblies are **not** included in this repository. `WitchVisitors.csproj` reads them from the game's `Managed` folder via `$(GameDir)`, which defaults to the standard Steam install path and can be overridden:

```bat
dotnet build WitchVisitors.csproj -c Release -p:GameDir="D:\Games\Probably Stolen"
```

Required game assemblies (all shipped with the game, never redistributed): `Assembly-CSharp.dll`, `UnityEngine.dll`, `UnityEngine.CoreModule.dll`, `UnityEngine.InputLegacyModule.dll`, `Unity.TextMeshPro.dll`, `UnityEngine.UI.dll`, `0Harmony.dll`.

The build copies the DLL plus `manifest.xml`, `Textures/**` and `Books/**` into `<GameDir>\Mods\WitchVisitors`. To build without installing, pass `-p:GameDir=nonexistent` or remove the `InstallModToGame` target.

## Permissions / Capabilities

`manifest.xml` declares **no extra capabilities** (`<Capabilities />`): this mod does not access the network, arbitrary files, processes, the registry, Steam APIs, native libraries or background threads. Progress is saved through the game's own `PlayerStore.modData` API; one `PlayerPrefs` boolean controls optional debug hotkeys.

## Repository layout

- `src/` — all 30 C# source files.
- `Textures/` — portrait sprites, item icons (`Items/`), paper UI sprites (`Paper/`).
- `Books/` — JSON data for the two readable photos and the execution-device manual.
- `manifest.xml` — mod manifest (v1.3.29).
- `DESIGN.md` — detailed design notes, story nodes and change history.
- `AUDIT.md` — technical audit and security disclosure (also used for the Steam appeal).
- `FILE_HASHES.sha256` — SHA-256 of every file in this repository.
- `copy_textures.py` — helper that scales the source artwork into the shipped PNG textures.

## License

The source code is provided as-is for verification by Steam and other players. Art assets (portraits, item icons) are original works created for this mod. Do not redistribute this mod's assets in other projects without permission.
