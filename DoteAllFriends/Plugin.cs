using Dalamud.Game.Command;
using Dalamud.Game.ClientState.Objects.SubKinds;
using Dalamud.Game.Gui.ContextMenu;
using Dalamud.IoC;
using Dalamud.Plugin;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Client.System.String;
using FFXIVClientStructs.FFXIV.Client.UI;
using DoteAllFriends.Windows;

namespace DoteAllFriends;

public sealed unsafe class Plugin : IDalamudPlugin
{
    [PluginService] internal static IDalamudPluginInterface PluginInterface { get; private set; } = null!;
    [PluginService] internal static ICommandManager CommandManager { get; private set; } = null!;
    [PluginService] internal static IPluginLog Log { get; private set; } = null!;
    [PluginService] internal static IObjectTable ObjectTable { get; private set; } = null!;
    [PluginService] internal static ITargetManager TargetManager { get; private set; } = null!;
    [PluginService] internal static IContextMenu ContextMenu { get; private set; } = null!;

    private const string CommandName = "/doteall";

    public Configuration Configuration { get; init; }

    public readonly WindowSystem WindowSystem = new("DoteAllFriends");
    private MainWindow MainWindow { get; init; }

    public Plugin()
    {
        Configuration = PluginInterface.GetPluginConfig() as Configuration ?? new Configuration();

        MainWindow = new MainWindow(SendCommand, TargetNolla, Configuration);
        WindowSystem.AddWindow(MainWindow);

        CommandManager.AddHandler(CommandName, new CommandInfo(OnCommand)
        {
            HelpMessage = "Opens the Dote All Friends window."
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
    }

    private void OnMenuOpened(IMenuOpenedArgs args)
    {
        if (args.MenuType != ContextMenuType.Default) return;
        if (args.Target is not MenuTargetDefault target) return;
        if (target.TargetHomeWorld.RowId == 0) return; // not a player

        args.AddMenuItem(new MenuItem
        {
            Name = "Add to Dote List",
            OnClicked = _ =>
            {
                var player = new DotePlayer(target.TargetName, target.TargetHomeWorld.Value.Name.ToString());
                if (!Configuration.DotePlayers.Contains(player))
                {
                    Configuration.DotePlayers.Add(player);
                    Configuration.Save();
                }
            }
        });
    }

    public void SendCommand(string command)
    {
        var uiModule = UIModule.Instance();
        if (uiModule == null) return;

        var utf8Command = Utf8String.FromString(command);
        uiModule->ProcessChatBoxEntry(utf8Command);
        utf8Command->Dtor();
    }

    public void TargetNolla()
    {
        foreach (var obj in ObjectTable.PlayerObjects)
        {
            if (obj is IPlayerCharacter player &&
                player.Name.TextValue == "Nolla Nakki" &&
                player.HomeWorld.Value.Name.ToString() == "Faerie")
            {
                TargetManager.Target = player;
                return;
            }
        }
    }

    private void OnCommand(string command, string args) => MainWindow.Toggle();
    public void ToggleMainUi() => MainWindow.Toggle();
}
