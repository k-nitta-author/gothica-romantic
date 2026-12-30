using Godot;
using Okkult.Component;
using Okkult.Entity;
using Okkult.Event;
using System;

public partial class MobEnemy : CharacterBody2D, IWalkable
{
    public float Speed { get; set; }

    public bool IsWalking => throw new NotImplementedException();

    public Area2D Area2D { get; set; }

    public override void _Ready()
    {
        base._Ready();

        this.Area2D = GetNode<Area2D>("Area2D");
        this.Area2D.BodyEntered += (Node2D body) => { OnArea2DBodyEntered(body); };

    }

    public void Stop()
    {
        throw new NotImplementedException();
    }

    public void Tick(BlackBoard blackBoard)
    {

    }

    public void Walk()
    {
        throw new NotImplementedException();
    }

    private void OnArea2DBodyEntered(Node2D body)
    {
        var mobEvent = new MobCollideEvent("mob collides", this, body as IEntity, this.GlobalPosition);

        EventBus.Instance.Publish(mobEvent);
    }


}
