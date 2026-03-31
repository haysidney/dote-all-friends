using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;

namespace DoteAllFriends.Windows;

public class MainWindow : Window, IDisposable
{
    private readonly Configuration configuration;

    public MainWindow(Configuration configuration)
        : base("Dote All Friends Config##DoteAllFriendsMain")
    {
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
        ImGui.Text("Dote List:");

        var buttonSize = new Vector2(ImGui.GetFrameHeight(), ImGui.GetFrameHeight());

        for (var i = 0; i < configuration.DotePlayers.Count; i++)
        {
            var player = configuration.DotePlayers[i];

            if (ImGui.Button($"X##{i}", buttonSize))
            {
                configuration.DotePlayers.RemoveAt(i);
                configuration.Save();
                break;
            }

            ImGui.SameLine();

            if (i > 0)
            {
                if (ImGui.Button($"^##{i}", buttonSize))
                {
                    (configuration.DotePlayers[i - 1], configuration.DotePlayers[i]) =
                        (configuration.DotePlayers[i], configuration.DotePlayers[i - 1]);
                    configuration.Save();
                    break;
                }
            }
            else
                ImGui.Dummy(buttonSize);

            ImGui.SameLine();

            if (i < configuration.DotePlayers.Count - 1)
            {
                if (ImGui.Button($"v##{i}", buttonSize))
                {
                    (configuration.DotePlayers[i + 1], configuration.DotePlayers[i]) =
                        (configuration.DotePlayers[i], configuration.DotePlayers[i + 1]);
                    configuration.Save();
                    break;
                }
            }
            else
                ImGui.Dummy(buttonSize);

            ImGui.SameLine();
            ImGui.Text($"{player.Name} ({player.World})");
        }
    }
}
