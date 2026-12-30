using Godot;
using System;

public partial class InventoryModal : PanelContainer
{


    public void ShowAt(Vector2 position)
    {
        this.Visible = true;
        this.GlobalPosition = position;
    }

}
