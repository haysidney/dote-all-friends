using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;

namespace DoteAllFriends.Windows;

public class MainWindow : Window, IDisposable
{
    private readonly Action<string> sendCommand;
    private readonly Action targetNolla;
    private readonly Configuration configuration;

    public MainWindow(Action<string> sendCommand, Action targetNolla, Configuration configuration)
        : base("Dote All Friends##DoteAllFriendsMain")
    {
        this.sendCommand = sendCommand;
        this.targetNolla = targetNolla;
        this.configuration = configuration;

        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new Vector2(200, 100),
            MaximumSize = new Vector2(float.MaxValue, float.MaxValue)
        };
    }

    public void Dispose() { }

    public override void Draw()
    {
        ImGui.Text("Dote All Friends");

        if (ImGui.Button("Dote"))
            sendCommand("/dote");

        if (ImGui.Button("Target Nolla"))
            targetNolla();

        ImGui.Separator();
        ImGui.Text("Dote List:");

        for (var i = configuration.DotePlayers.Count - 1; i >= 0; i--)
        {
            var player = configuration.DotePlayers[i];
            if (ImGui.Button($"X##{i}"))
            {
                configuration.DotePlayers.RemoveAt(i);
                configuration.Save();
            }
            ImGui.SameLine();
            ImGui.Text($"{player.Name} ({player.World})");
        }
    }
}
