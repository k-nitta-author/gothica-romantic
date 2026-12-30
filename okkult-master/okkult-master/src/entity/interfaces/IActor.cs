using Godot;
using Okkult.Entity;

public interface IActor : IEntity, IWalkable, ITalkable
{

    Sprite2D Body { get; set; }



}