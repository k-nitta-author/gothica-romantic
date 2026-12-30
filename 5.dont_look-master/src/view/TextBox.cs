using System;
using Godot;
using Microsoft.VisualBasic;

public partial class TextBox : Control
{
    Label Header;
    RichTextLabel richTextLabel;

    public static TextBox Create()
    {
        const String UID = "uid://bj1po8stq4245";
        return GD.Load<PackedScene>(UID).Instantiate<TextBox>();
    }

    public TextBox Setup(String headerText, String bodyText)
    {

        Header = HeaderSetup(headerText);
        richTextLabel = BodySetup(bodyText);

        VBoxContainer vBoxContainer = new VBoxContainer();
        
        vBoxContainer.CustomMinimumSize = new Vector2(256, 256);
        
        vBoxContainer.AddChild(Header);
        vBoxContainer.AddChild(richTextLabel);

        AddChild(vBoxContainer);

        return this;
    }

    Label HeaderSetup(String headerText)
    {
        Label l = new Label();
        l.Text = headerText;

        return l;

    }

    RichTextLabel BodySetup(String bodyText)
    {
        RichTextLabel r = new RichTextLabel();
        r.Text = bodyText;
        r.FitContent = true;
        return r;
    }

    void Conceal()
    {
        
    }

    TextBox Display()
    {
        return this;
    }

    void SkipToFullPage()
    {
        
    }

}
