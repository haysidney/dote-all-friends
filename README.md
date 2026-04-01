# Dote All Friends

A [Dalamud](https://dalamud.dev/) plugin for Final Fantasy XIV that automatically performs the `/dote` emote on everyone in your dote list with a single command.

> **Note:** This is a vibe-coded personal project, made just for fun. Use at your own risk, no support guaranteed.

## Features

- Maintain a list of players to dote on
- Add players to the list via right-click context menu
- Optionally auto-include nearby friends in the same zone
- `/doteall` — execute the dote sequence on everyone in the list
- `/doteallconfig` — open the configuration window

## How It Works

Running `/doteall` targets each player in your list sequentially, performs the `/dote` emote, waits for the animation to finish, then moves on to the next.

## Requirements

- [Dalamud](https://dalamud.dev/) plugin framework
- Dalamud API level 14

## Building

```bash
dotnet build DoteAllFriends/DoteAllFriends.csproj -c Debug
```
