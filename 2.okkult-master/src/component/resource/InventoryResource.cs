using Godot;
using Godot.Collections;
using System;

public partial class InventoryResource : Resource
{

    [Export]
    public Array<ItemResource> Items { get; set; } = new Array<ItemResource>();

}
