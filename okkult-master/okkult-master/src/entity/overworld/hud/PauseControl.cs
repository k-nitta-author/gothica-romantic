using Godot;
using System;

public partial class PauseControl : Control
{


    public void ShowPauseControl()
    {
        this.Show();
        GetTree().Paused = true;
    }

    public void HidePauseControl()
    {
        this.Hide();
        GetTree().Paused = false;
    }


}
