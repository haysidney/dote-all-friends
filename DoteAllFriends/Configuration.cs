using Dalamud.Configuration;
using System;
using System.Collections.Generic;

namespace DoteAllFriends;

[Serializable]
public class Configuration : IPluginConfiguration
{
    public int Version { get; set; } = 0;

    public List<DotePlayer> DotePlayers { get; set; } = [];
    public bool DoteAllFriends { get; set; } = false;

    public void Save() => Plugin.PluginInterface.SavePluginConfig(this);
}

[Serializable]
public record DotePlayer(string Name, string World);
