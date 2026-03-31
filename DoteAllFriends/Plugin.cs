using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dalamud.Game.Command;
using Dalamud.Game.ClientState.Objects.SubKinds;
using Dalamud.Game.Gui.ContextMenu;
using Dalamud.IoC;
using Dalamud.Plugin;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Client.Game.Character;
using FFXIVClientStructs.FFXIV.Client.System.String;
using FFXIVClientStructs.FFXIV.Client.UI;
using FFXIVClientStructs.FFXIV.Client.UI.Info;
using DoteAllFriends.Windows;

namespace DoteAllFriends;

public sealed class Plugin : IDalamudPlugin
{
    [PluginService] internal static IDalamudPluginInterface PluginInterface { get; private set; } = null!;
    [PluginService] internal static ICommandManager CommandManager { get; private set; } = null!;
    [PluginService] internal static IPluginLog Log { get; private set; } = null!;
    [PluginService] internal static IObjectTable ObjectTable { get; private set; } = null!;
    [PluginService] internal static ITargetManager TargetManager { get; private set; } = null!;
    [PluginService] internal static IContextMenu ContextMenu { get; private set; } = null!;
    [PluginService] internal static IFramework Framework { get; private set; } = null!;

    private const string CommandName = "/doteall";
    private const string ConfigCommandName = "/doteallconfig";

    public Configuration Configuration { get; init; }

    public readonly WindowSystem WindowSystem = new("DoteAllFriends");
    private MainWindow MainWindow { get; init; }

    public Plugin()
    {
        Configuration = PluginInterface.GetPluginConfig() as Configuration ?? new Configuration();

        MainWindow = new MainWindow(Configuration);
        WindowSystem.AddWindow(MainWindow);

        CommandManager.AddHandler(CommandName, new CommandInfo(OnDoteAllCommand)
        {
            HelpMessage = "Dotes everyone in the Dote List."
        });
        CommandManager.AddHandler(ConfigCommandName, new CommandInfo(OnConfigCommand)
        {
            HelpMessage = "Opens the Dote List config window."
        });

        PluginInterface.UiBuilder.Draw += WindowSystem.Draw;
        PluginInterface.UiBuilder.OpenMainUi += ToggleMainUi;
        ContextMenu.OnMenuOpened += OnMenuOpened;

        Log.Information("Dote All Friends plugin loaded!");
    }

    public void Dispose()
    {
        PluginInterface.UiBuilder.Draw -= WindowSystem.Draw;
        PluginInterface.UiBuilder.OpenMainUi -= ToggleMainUi;
        ContextMenu.OnMenuOpened -= OnMenuOpened;

        WindowSystem.RemoveAllWindows();
        MainWindow.Dispose();

        CommandManager.RemoveHandler(CommandName);
        CommandManager.RemoveHandler(ConfigCommandName);
    }

    private void OnMenuOpened(IMenuOpenedArgs args)
    {
        if (args.MenuType != ContextMenuType.Default) return;
        if (args.Target is not MenuTargetDefault target) return;

        DotePlayer? player = null;

        if (args.AddonName == "Social" && target.TargetCharacter is { } character)
            player = new DotePlayer(character.Name, character.HomeWorld.Value.Name.ToString());
        else if (target.TargetHomeWorld.RowId != 0)
            player = new DotePlayer(target.TargetName, target.TargetHomeWorld.Value.Name.ToString());

        if (player == null || Configuration.DotePlayers.Contains(player)) return;

        args.AddMenuItem(new MenuItem
        {
            Name = "Add to Dote List",
            OnClicked = _ =>
            {
                Configuration.DotePlayers.Add(player);
                Configuration.Save();
            }
        });
    }

    public unsafe void SendCommand(string command)
    {
        var uiModule = UIModule.Instance();
        if (uiModule == null) return;

        var utf8Command = Utf8String.FromString(command);
        uiModule->ProcessChatBoxEntry(utf8Command);
        utf8Command->Dtor();
    }

    private bool TargetPlayer(DotePlayer dotePlayer)
    {
        foreach (var obj in ObjectTable.PlayerObjects)
        {
            if (obj is IPlayerCharacter player &&
                player.Name.TextValue == dotePlayer.Name &&
                player.HomeWorld.Value.Name.ToString() == dotePlayer.World)
            {
                TargetManager.Target = player;
                return true;
            }
        }
        return false;
    }

    public void StartDoteAll()
    {
        _ = Task.Run(async () =>
        {
            var players = Configuration.DotePlayers.ToList();
            if (Configuration.DoteAllFriends)
            {
                var extraPlayers = await Framework.RunOnFrameworkThread(GetFriendPlayersInArea);
                var doteListNames = new HashSet<string>(players.Select(p => p.Name), StringComparer.Ordinal);
                players.AddRange(extraPlayers.Where(p => !doteListNames.Contains(p.Name)));
            }
            await DoteAllAsync(players);
        });
    }

    private unsafe List<DotePlayer> GetFriendPlayersInArea()
    {
        var friendList = InfoProxyFriendList.Instance();
        if (friendList == null) return [];

        var friendNames = new HashSet<string>(StringComparer.Ordinal);
        foreach (var entry in friendList->InfoProxyCommonList.CharDataSpan)
        {
            var name = entry.NameString;
            if (!string.IsNullOrEmpty(name))
                friendNames.Add(name);
        }

        return ObjectTable.PlayerObjects
            .OfType<IPlayerCharacter>()
            .Where(p => p.EntityId != ObjectTable.LocalPlayer?.EntityId && friendNames.Contains(p.Name.TextValue))
            .Select(p => new DotePlayer(p.Name.TextValue, p.HomeWorld.Value.Name.ToString()))
            .ToList();
    }

    private async Task DoteAllAsync(List<DotePlayer> players)
    {
        foreach (var dotePlayer in players)
        {
            var found = await Framework.RunOnFrameworkThread(() => TargetPlayer(dotePlayer));
            if (!found) continue;
            await Task.Delay(500);
            await Framework.RunOnFrameworkThread(() => SendCommand("/dote"));

            // Wait for the dote emote to start (up to 2s)
            ushort doteEmoteId = 0;
            for (var i = 0; i < 20 && doteEmoteId == 0; i++)
            {
                await Task.Delay(100);
                doteEmoteId = await Framework.RunOnFrameworkThread(GetCurrentEmoteId);
            }

            // Wait for that specific emote to end, ignoring whatever comes after
            if (doteEmoteId != 0)
                while (await Framework.RunOnFrameworkThread(GetCurrentEmoteId) == doteEmoteId)
                    await Task.Delay(100);
        }
    }

    private unsafe ushort GetCurrentEmoteId()
    {
        var localPlayer = ObjectTable.LocalPlayer;
        if (localPlayer == null) return 0;
        return ((Character*)localPlayer.Address)->EmoteController.EmoteId;
    }

    private void OnDoteAllCommand(string command, string args) => StartDoteAll();
    private void OnConfigCommand(string command, string args) => MainWindow.Toggle();
    public void ToggleMainUi() => MainWindow.Toggle();
}
