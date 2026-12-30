using Godot;
using System;

public partial class DialogModal : Panel
{

    private RichTextLabel _dialogText;
    private Label _speaker_label;

    public override void _Ready()
    {
        base._Ready();
        this.Visible = false;

        this._dialogText = GetNode<RichTextLabel>("RichTextLabel");
        this._speaker_label = GetNode<Label>("Label");

    }

    public void ShowDialog(string speaker, string text, Vector2 position = default)
    {
        this.Visible = true;
        this.GetNode<Label>("Label").Text = speaker;
        this.GetNode<RichTextLabel>("RichTextLabel").Text = text;
        this.GlobalPosition = position;
    }


}
