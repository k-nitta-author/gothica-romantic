using Godot;
using System;

public partial class EmailView : Control
{
    
    public static EmailView Create()
    {
        const string UID = "uid://wevno6skc0gj";
        return GD.Load<PackedScene>(UID).Instantiate<EmailView>();
    }

}
