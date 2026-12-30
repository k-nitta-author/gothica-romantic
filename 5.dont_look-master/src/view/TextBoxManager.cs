using Godot;
using System;

public partial class TextBoxManager : Control
{

    VBoxContainer vBoxContainer;
    Button nextButton;
    ScrollContainer scrollContainer;


    public static TextBoxManager Create()
    {
        String UID = "uid://dhu85ey0p2a0g";
        return GD.Load<PackedScene>(UID).Instantiate<TextBoxManager>();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed("ui_accept"))
        {
            Next();
        }

        if (@event.IsActionPressed("scroll_up"))
        {
            
        }

        if (@event.IsActionPressed("scroll_down"))
        {
            
        }
    }

    public void Next()
    {
        TextBox t = TextBox.Create().Setup("asd", "asd asdasd");
        vBoxContainer.AddChild(t);

        scrollContainer.SetDeferred("scroll_vertical", (int) vBoxContainer.Size.Y);
    }

    public override void _Ready()
    {

        nextButton = GetNodeOrNull<Button>("nextButton");
        scrollContainer = GetNodeOrNull<ScrollContainer>("ScrollContainer");

        nextButton.Pressed += () =>
        {
            Next();
        };

        vBoxContainer = GetNodeOrNull<VBoxContainer>("ScrollContainer/VBoxContainer");

    }

}
