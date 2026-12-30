using System;
using Godot;

public partial class BackgroundManager : Control
{
    const string BG_DIRECTORY = "res://asset/bg";

    public static BackgroundManager Create()
    {
        string UID = "uid://ccu6t0cxfib2i";
        return GD.Load<PackedScene>(UID).Instantiate<BackgroundManager>();
    }

    public override void _Ready()
    {
        BackgroundAdd("icon2");
    }

    Texture2D GetBGTexture(string bgFileName)
    {
        return GD.Load<Texture2D>(BG_DIRECTORY + "/" + bgFileName + ".svg");
    }

    public Background BackgroundAdd(string bgFileName)
    {
        Background bg = new Background();
        bg.Texture = GetBGTexture(bgFileName);

        AddChild(bg);

        return bg;
    }
}
