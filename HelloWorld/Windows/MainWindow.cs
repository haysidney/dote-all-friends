using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;

namespace HelloWorld.Windows;

public class MainWindow : Window, IDisposable
{
    private readonly Action<string> sendCommand;
    private readonly Action targetNolla;

    public MainWindow(Action<string> sendCommand, Action targetNolla) : base("Hello World##HelloWorldMain")
    {
        this.sendCommand = sendCommand;
        this.targetNolla = targetNolla;

        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new Vector2(200, 100),
            MaximumSize = new Vector2(float.MaxValue, float.MaxValue)
        };
    }

    public void Dispose() { }

    public override void Draw()
    {
        ImGui.Text("Hello, World!");

        if (ImGui.Button("Dote"))
        {
            sendCommand("/dote");
        }

        if (ImGui.Button("Target Nolla"))
        {
            targetNolla();
        }
    }
}
