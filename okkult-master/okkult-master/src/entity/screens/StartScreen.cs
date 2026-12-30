using Godot;
using System;

public partial class StartScreen : IScreen
{

    Button StartButton; // Start Button
    Button QuitButton; // Quit Button
    Button SettingsButton;
    Button LoadButton; // 

    TextureRect BG; // Background

    public override void _Ready()
    {
        BG = GetNode<TextureRect>("BG");

        StartButton = GetNode<Button>("VBoxContainer/StartButton");
        QuitButton = GetNode<Button>("VBoxContainer/QuitButton");
        LoadButton = GetNode<Button>("VBoxContainer/LoadButton");
        SettingsButton = GetNode<Button>("VBoxContainer/SettingButton");

        StartButton.Pressed += () => { StartGame(); };
        SettingsButton.Pressed += () => { Settings(); };
        QuitButton.Pressed += () => { GetTree().Quit(); };
        LoadButton.Pressed += () => { LoadGame(); };
    }

    void Settings()
    {

    }

    void LoadGame()
    {
    }

    void StartGame()
    {
        GetTree().ChangeSceneToFile("res://src/entity/stages/stage.tscn");
    }

    public void Prioritize()
    {

    }

    public void Deprioritize()
    {

    }
}
