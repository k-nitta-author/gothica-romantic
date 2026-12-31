using System;
using Godot;

public partial class ChoiceBox : Control
{

    [Signal]
    public delegate void ChoiceSelectedEventHandler(string choice);

    public override void _Ready()
    {
        Setup("How ARe You?", ["fine", "bad", "mid"]);
    }


    public static ChoiceBox Create()
    {
        const string UID = "uid://b18av2tv44dsh";

        return GD.Load<PackedScene>(UID).Instantiate<ChoiceBox>();
    }

    public ChoiceBox Setup(string question, string[] choices)
    {

        VBoxContainer vBox = new VBoxContainer();

        AddChild(vBox);

        Label l = new Label();
        l.CustomMinimumSize = new Vector2(0, 10);
        l.Text = question;

        vBox.AddChild(l);

        foreach (string item in choices)
        {
            Button b = AddChoiceButton(item);
            vBox.AddChild(b);
        }
        
        return this;
    }

    Button AddChoiceButton(string choiceText)
    {
        Button b = new Button();

        b.Text = choiceText;
        b.Alignment = HorizontalAlignment.Left;
        b.Pressed += () => { EmitSignal(SignalName.ChoiceSelected, choiceText); };
        
        return b;
    }
    
}
