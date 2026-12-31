using Godot;
using System;

public partial class JournalView : Control
{
    public static JournalView Create()
    {
        const string UID = "uid://cdby6peqq2om2";
        return GD.Load<PackedScene>(UID).Instantiate<JournalView>();
    }
}
