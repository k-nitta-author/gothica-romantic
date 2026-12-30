using Godot;
using State;
using System;
using UI;

public partial class HudLayer : CanvasLayer, IUILayer
{

    [Export]
    public bool IsActive { get; set; }
    public iState[] states { get; set; }
    public iState CurrentState { get; set; }


    public Label CurrencyValueLabel;
    public ProgressBar HPBar;
    public ProgressBar StaminaBar;

    public Label Item1Label;
    public Label Item2Label;

    public Game Game;

    public override void _Ready()
    {

        this.Game = (Game)GetTree().CurrentScene;

        this.InitializeValues(this.Game);

        CurrencyValueLabel = (Label)GetNode("Control/CurrencyValueLabel");
        HPBar = (ProgressBar)GetNode("Control/HPBar");
        StaminaBar = (ProgressBar)GetNode("Control/StaminaBar");
        Item1Label = (Label)GetNode("");
        Item2Label = (Label)GetNode("");

    }


    // iniitalize the game values at the start of a game session
    public void InitializeValues(Game game)
    {

    }

    public void UpdateHPBar(float new_value)
    {
        HPBar.Value = new_value;
    }

    public void UpdateStaminaBar(float new_value)
    {
        StaminaBar.Value = new_value;
    }

    public void UpdateCurrencyValueLabel(int new_value)
    {
        CurrencyValueLabel.Text = new_value.ToString();
    }

    public void UpdateItem1(string new_value)
    {
        Item1Label.Text = new_value;
    }

    public void UpdateItem2(string new_value)
    {
        Item2Label.Text = new_value;
    }



}
