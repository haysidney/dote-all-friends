using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;

namespace DoteAllFriends.Windows;

public class MainWindow : Window, IDisposable
{
    private readonly Configuration configuration;
    private string newPlayerName = string.Empty;
    private string newPlayerWorld = string.Empty;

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

    public override unsafe void Draw()
    {
        var doteAllFriends = configuration.DoteAllFriends;
        if (ImGui.Checkbox("Dote nearby friends in addition to Dote List"u8, ref doteAllFriends))
        {
            configuration.DoteAllFriends = doteAllFriends;
            configuration.Save();
        }

        ImGui.Separator();

        const float labelWidth = 100f;
        const float inputWidth = 200f;

        ImGui.Text("Player Name");
        ImGui.SameLine(labelWidth);
        ImGui.SetNextItemWidth(inputWidth);
        ImGui.InputText("##newName"u8, ref newPlayerName, 64);

        ImGui.Text("Homeworld");
        ImGui.SameLine(labelWidth);
        ImGui.SetNextItemWidth(inputWidth);
        ImGui.InputText("##newWorld"u8, ref newPlayerWorld, 32);

        var canAdd = newPlayerName.Length > 0 && newPlayerWorld.Length > 0;
        if (!canAdd) ImGui.BeginDisabled();
        if (ImGui.Button("Add to Dote List"))
        {
            var player = new DotePlayer(newPlayerName, newPlayerWorld);
            if (!configuration.DotePlayers.Contains(player))
            {
                configuration.DotePlayers.Add(player);
                configuration.Save();
            }
            newPlayerName = string.Empty;
            newPlayerWorld = string.Empty;
        }
        if (!canAdd) ImGui.EndDisabled();

        ImGui.Separator();
        ImGui.Text("Dote List:");

        var buttonSize = new Vector2(ImGui.GetFrameHeight(), ImGui.GetFrameHeight());
        Span<byte> dragIndexBytes = stackalloc byte[sizeof(int)];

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
            ImGui.Selectable($"{player.Name} ({player.World})##{i}");

            if (ImGui.BeginDragDropSource())
            {
                BitConverter.TryWriteBytes(dragIndexBytes, i);
                ImGui.SetDragDropPayload("DOTE_PLAYER"u8, (ReadOnlySpan<byte>)dragIndexBytes);
                ImGui.Text($"{player.Name} ({player.World})");
                ImGui.EndDragDropSource();
            }

            if (ImGui.BeginDragDropTarget())
            {
                var payload = ImGui.AcceptDragDropPayload("DOTE_PLAYER"u8);
                if (!payload.IsNull && payload.Delivery)
                {
                    var srcIndex = BitConverter.ToInt32(new ReadOnlySpan<byte>((byte*)payload.Data, sizeof(int)));
                    if (srcIndex != i)
                    {
                        var item = configuration.DotePlayers[srcIndex];
                        configuration.DotePlayers.RemoveAt(srcIndex);
                        configuration.DotePlayers.Insert(i, item);
                        configuration.Save();
                    }
                }
                ImGui.EndDragDropTarget();
            }
        }
    }
}
