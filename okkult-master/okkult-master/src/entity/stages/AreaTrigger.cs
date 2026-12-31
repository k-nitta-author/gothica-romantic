using Godot;
using Godot.Collections;
using Okkult.Event;
using System;

public partial class AreaTrigger : Area2D, IEventPublisher
{
    public IEventSubscriber[] Subscribers { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

    [Export]
    [ExportGroup("Trigger")]
    public Array<string> TriggerTable { get; set; } = new Array<string>();


    public override void _Draw()
    {
        base._Draw();
    }


    public override void _Ready()
    {
        base._Ready();

        this.BodyShapeEntered += (Rid area_rid, Node2D area, long area_shape_idx, long local_shape_idx) => { OnBodyShapeEntered(area_rid, area, area_shape_idx, local_shape_idx); };
        this.BodyShapeExited += (Rid area_rid, Node2D area, long area_shape_idx, long local_shape_idx) => { OnBodyShapeExited(area_rid, area, area_shape_idx, local_shape_idx); };
    }

    public void AddTrigger()
    {
        CollisionShape2D shape = new CollisionShape2D();
        AddChild(shape);
    }

    public void RemoveTrigger(int idx)
    {
        CollisionShape2D shape = GetChild<CollisionShape2D>(0);
        RemoveChild(shape);
        shape.QueueFree();
    }

    public void OnBodyShapeEntered(Rid area_rid, Node2D area, long area_shape_idx, long local_shape_idx)
    {
        GD.Print(local_shape_idx);
    }
    public void OnBodyShapeExited(Rid area_rid, Node2D area, long area_shape_idx, long local_shape_idx)
    {

        GD.Print(local_shape_idx);
    }

    public void Publish(IEvent Event)
    {
        throw new NotImplementedException();
    }

    public void AddSubscriber(IEventSubscriber subscriber)
    {
        throw new NotImplementedException();
    }

    public void RemoveSubscriber(IEventSubscriber subscriber)
    {
        throw new NotImplementedException();
    }

}
