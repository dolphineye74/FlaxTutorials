using FlaxEditor.Content.Settings;
using FlaxEngine;
using FlaxEngine.GUI;
using FlaxEngine.Networking;
using System;

namespace Game;

/// <summary>
/// Script that displays network information on screen
/// </summary>
public class NetworkInformationScript : Script
{
    private ContainerControl _informationContainer;
    private Label _informationLabel;

    ///
    /// <inheritdoc/>
    ///
    public override void OnStart()
    {
        // Call the parent class
        base.OnStart();

        // Create the information UI
        _informationContainer = new ContainerControl();
        _informationContainer.Parent = RootControl.GameRoot;
        _informationContainer.Pivot = new Vector2(0.0f, 0.0f);
        _informationContainer.AnchorPreset = AnchorPresets.StretchAll;
        _informationContainer.Offsets = new Margin(0, 0, 0, 0);
        _informationContainer.BackgroundColor = new Color(0, 0, 0, 0);
        _informationLabel = new Label();
        _informationLabel.Text = "";
        _informationLabel.TextColor = Color.OrangeRed;
        _informationLabel.TextColorHighlighted = Color.OrangeRed;
        _informationLabel.HorizontalAlignment = TextAlignment.Near;
        _informationLabel.VerticalAlignment = TextAlignment.Far;
        _informationLabel.AutoWidth = true;
        _informationLabel.AutoHeight = true;
        _informationLabel.Parent = _informationContainer;
        _informationLabel.Pivot = new Vector2(0.0f, 1.0f);
        _informationLabel.AnchorPreset = AnchorPresets.BottomLeft;
        _informationLabel.Offsets = new Margin(20, 0, 0, -20);
    }

    ///
    /// <inheritdoc/>
    ///
    public override void OnDestroy()
    {
        // Destroy the network information UI
        if (_informationContainer != null)
        {
            _informationContainer.Dispose();
            _informationContainer = null;
        }

        // Call the parent class
        base.OnDestroy();
    }

    ///
    /// <inheritdoc/>
    ///
    public override void OnUpdate()
    {
        // Call the parent class
        base.OnUpdate();

        // Update the information label
        if (_informationLabel != null)
        {
            _informationLabel.Text = "";
            _informationLabel.Text += $"Is connected: {NetworkManager.IsConnected}\n";
            _informationLabel.Text += $"Is server: {NetworkManager.IsServer || NetworkManager.IsHost}\n";
            _informationLabel.Text += $"Is client: {NetworkManager.IsClient || NetworkManager.IsHost}\n";
            _informationLabel.Text += $"Local client ID: {NetworkManager.LocalClientId}\n";
            _informationLabel.Text += $"Server client ID: {NetworkManager.ServerClientId}\n";
            if (NetworkManager.IsServer || NetworkManager.IsHost)
            {
                _informationLabel.Text += $"Num connected clients: {NetworkManager.Clients.Length}\n";
            }
        }

        // Update the window's title bar to tell host & clients appart
        var gameSettings = GameSettings.Load();
        if (gameSettings != null && !Engine.IsEditor)
        {
            Window mainWindow = Screen.MainWindow;
            if (mainWindow != null)
            {
                if (NetworkManager.IsHost)
                {
                    mainWindow.Title = $"{gameSettings.ProductName} - Host #{NetworkManager.LocalClientId} - {Engine.FramesPerSecond} FPS";
                }
                else if (NetworkManager.IsClient)
                {
                    mainWindow.Title = $"{gameSettings.ProductName} - Client #{NetworkManager.LocalClientId} - {Engine.FramesPerSecond} FPS";
                }
                else
                {
                    mainWindow.Title = $"{gameSettings.ProductName} - Not connected";
                }
            }
        }
    }
}
