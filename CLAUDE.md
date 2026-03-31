# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build

Requires .NET 10 SDK.

```bash
dotnet build HelloWorld/HelloWorld.csproj -c Debug
dotnet build HelloWorld/HelloWorld.csproj -c Release
```

Debug output lands in `HelloWorld/bin/Debug/`. Release output lands in `HelloWorld/bin/Release/` and produces a zip (via DalamudPackager).

## Architecture

This is a [Dalamud](https://dalamud.dev/) plugin for Final Fantasy XIV Online. Dalamud injects into the game process and hosts plugins via its own runtime.

**Entry point:** `HelloWorld/Plugin.cs` — implements `IDalamudPlugin`. Dalamud instantiates this class via constructor injection using `[PluginService]` attributes on static properties.

**UI:** Dalamud uses [ImGui](https://github.com/ocornut/imgui) for all plugin UI. Windows inherit from `Dalamud.Interface.Windowing.Window` and are registered with a `WindowSystem`. The `UiBuilder.Draw` event drives the render loop — windows are drawn by hooking `PluginInterface.UiBuilder.Draw += WindowSystem.Draw`.

**Manifest:** Plugin metadata (`Name`, `Author`, `Punchline`, `Description`, `DalamudApiLevel`, etc.) is declared as MSBuild properties in the `.csproj`. DalamudPackager reads these at build time and emits a `HelloWorld.json` manifest alongside the DLL.

**API level:** Currently targeting Dalamud API level 14 (`Dalamud.NET.Sdk/14.0.2`).

## Loading in-game

1. In-game, open `/xlsettings` → Experimental → add the path to `HelloWorld/bin/Debug/` under Dev Plugin Locations.
2. Open `/xlplugins` → Dev Tools tab → load the plugin.
3. Use `/helloworld` in chat to toggle the window.
