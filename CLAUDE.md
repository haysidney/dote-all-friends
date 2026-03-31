# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build

Requires .NET 10 SDK. Install on Linux via the Microsoft install script:

```bash
curl -sSL https://dot.net/v1/dotnet-install.sh | bash -s -- --channel 10.0
```

Add to shell profile:
```bash
export DOTNET_ROOT="$HOME/.dotnet"
export PATH="$PATH:$HOME/.dotnet:$HOME/.dotnet/tools"
```

Build commands:
```bash
dotnet build DoteAllFriends/DoteAllFriends.csproj -c Debug
dotnet build DoteAllFriends/DoteAllFriends.csproj -c Release
```

Debug output lands in `DoteAllFriends/bin/Debug/`. Release output lands in `DoteAllFriends/bin/Release/` and produces a zip (via DalamudPackager).
## Architecture

This is a [Dalamud](https://dalamud.dev/) plugin for Final Fantasy XIV Online. Dalamud injects into the game process and hosts plugins via its own runtime.

**Entry point:** `DoteAllFriends/Plugin.cs` — implements `IDalamudPlugin`. Dalamud instantiates this class via constructor injection using `[PluginService]` attributes on static properties.

**UI:** Dalamud uses [ImGui](https://github.com/ocornut/imgui) for all plugin UI. Windows inherit from `Dalamud.Interface.Windowing.Window` and are registered with a `WindowSystem`. The `UiBuilder.Draw` event drives the render loop — windows are drawn by hooking `PluginInterface.UiBuilder.Draw += WindowSystem.Draw`.

**Manifest:** Plugin metadata (`Name`, `Author`, `Punchline`, `Description`, `DalamudApiLevel`, etc.) is declared as MSBuild properties in the `.csproj`. DalamudPackager reads these at build time and emits a `DoteAllFriends.json` manifest alongside the DLL.

**API level:** Currently targeting Dalamud API level 14 (`Dalamud.NET.Sdk/14.0.2`).

## Dalamud services (API level 14)

All services live in `Dalamud.Plugin.Services` and are injected via `[PluginService]` on static properties in the plugin class, then passed explicitly to windows/components that need them.

| Service | Purpose |
|---|---|
| `IDalamudPluginInterface` | Core plugin interface — config, asset paths, UiBuilder |
| `ICommandManager` | Register slash commands; `ProcessCommand("/foo")` executes game commands |
| `IPluginLog` | Plugin logging (view with `/xllog` in-game) |
| `IClientState` | Territory, login state |
| `IPlayerState` | Local player info (job, level, world) — preferred over `IClientState.LocalPlayer` in API 14 |
| `ICondition` | Check player conditions (in combat, mounted, casting, etc.) |
| `IObjectTable` | All spawned game objects in the scene |
| `ITargetManager` | Get/set player targets |
| `IDataManager` | Lumina game data (Excel sheets, etc.) |
| `IChatGui` | Send/receive chat messages |
| `ITextureProvider` | Load textures for ImGui rendering |
| `IGameGui` | In-game UI element interaction |
| `IToastGui` | Native toast notifications |
| `INotificationManager` | ImGui-based notifications |
| `IFramework` | Game framework tick/update access |
| `IGameInteropProvider` | Hook native game functions |

Full reference: https://dalamud.dev/api/

## Local reference repos

To avoid web fetches, both upstream repos are cloned locally. Use Grep/Read directly against these instead of fetching URLs.

| Repo | Path |
|---|---|
| Dalamud | `~/.local/share/dalamud-src` |
| FFXIVClientStructs | `~/.local/share/ffxivclientstructs-src` |

Useful paths to grep:
- Dalamud service interfaces: `~/.local/share/dalamud-src/Dalamud/Plugin/Services/`
- Dalamud context menu types: `~/.local/share/dalamud-src/Dalamud/Game/Gui/ContextMenu/`
- Game object types: `~/.local/share/dalamud-src/Dalamud/Game/ClientState/Objects/`
- FFXIVClientStructs game structs: `~/.local/share/ffxivclientstructs-src/FFXIVClientStructs/FFXIV/`

Keep these up to date with `git pull` when the game patches.

## Rule: always use qmd before reading files

Before reading files or exploring directories, always use qmd to search for information in local projects.

Available tools:

- `qmd search "query"` — fast keyword search (BM25)

- `qmd query "query"` — hybrid search with reranking (best quality)

- `qmd vsearch "query"` — semantic vector search

- `qmd get <file>` — retrieve a specific document

Use qmd search for quick lookups and qmd query for complex questions.

Use Read/Glob only if qmd doesn't return enough results.

## qmd search index

This project is indexed in a [qmd](https://github.com/tobi/qmd) collection for local semantic search.

To (re-)add the collection:
```bash
qmd collection add /home/sidney/code/dote-all-friends --name dote-all-friends --mask "**/*.{md,cs,csproj,json}"
```

To generate/refresh embeddings after adding or updating files:
```bash
qmd embed
```

Note: `--chunk-strategy auto` only benefits TS/JS/Python/Go/Rust — no gain for C#.

## Loading in-game

1. In-game, open `/xlsettings` → Experimental → add the path to `DoteAllFriends/bin/Debug/` under Dev Plugin Locations.
2. Open `/xlplugins` → Dev Tools tab → load the plugin.
3. Use `/helloworld` in chat to toggle the window.
