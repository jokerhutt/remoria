using Godot;

namespace Remoria.View.UI;

public partial class SettingsMenu : Control
{

    private Button _audioToggle;

    public override void _Ready()
    {
        _audioToggle = GetNode<Button>("Panel/VBox/AudioToggle");
        Button closeButton = GetNode<Button>("Panel/VBox/CloseButton");

        _audioToggle.Pressed += ToggleAudio;
        closeButton.Pressed += Close;

        UpdateAudioLabel();
    }

    public void Open()
    {
        Visible = true;
        GetTree().Paused = true;
    }

    public void Close()
    {
        Visible = false;
        GetTree().Paused = false;
    }

    private void ToggleAudio()
    {
        int master = AudioServer.GetBusIndex("Master");
        AudioServer.SetBusMute(master, !AudioServer.IsBusMute(master));
        UpdateAudioLabel();
    }

    private void UpdateAudioLabel()
    {
        bool muted = AudioServer.IsBusMute(AudioServer.GetBusIndex("Master"));
        _audioToggle.Text = muted ? "Audio: Off" : "Audio: On";
    }

    public override void _UnhandledInput(InputEvent inputEvent)
    {
        if (Visible && inputEvent.IsActionPressed("ui_cancel"))
        {
            Close();
            GetViewport().SetInputAsHandled();
        }
    }
}