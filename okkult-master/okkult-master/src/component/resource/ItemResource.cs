using Godot;

public partial class ItemResource : Resource
{
    [Export]
    public string Name { get; set; }
    [Export(PropertyHint.MultilineText)]
    public string Description { get; set; }
    [Export(PropertyHint.File, "*.png")]
    public string IconPath { get; set; }




}