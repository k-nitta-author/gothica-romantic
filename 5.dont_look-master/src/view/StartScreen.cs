using Godot;

public partial class StartScreen : Control
{

    public override void _Ready()
    {
        base._Ready();
    }

    void OnQuitButtonPressed()
    {
        GetTree().Quit();
    }

    void OnStartPressed(){}

    void OnExtraPressed(){}

    void OnLoadPressed(){}

    void OnSettingsPressed(){}

    void OnGalleryPressed(){}
}
