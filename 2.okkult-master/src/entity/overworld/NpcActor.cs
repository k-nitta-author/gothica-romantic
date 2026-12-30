using Godot;
using Okkult.Component;
using Okkult.Entity;
using Okkult.Event;
public partial class NpcActor : CharacterBody2D, IActor
{

    [Export(PropertyHint.File, "*.dialog")]
    public string DialogFilePath { get; set; }

    public float Speed { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }

    public bool IsWalking => throw new System.NotImplementedException();

    public bool IsTalking { get; set; }
    public bool CanTalk { get; set; }
    public Sprite2D Body { get; set; }
    public Area2D area { get; set; }

    public override void _Ready()
    {
        base._Ready();
        this.Body = GetNode<Sprite2D>("Body");
        this.area = GetNode<Area2D>("Area2D");

        this.area.BodyEntered += (Node2D body) => { OnArea2DBodyEntered(body); };
        this.area.BodyExited += (Node2D body) => { OnArea2DBodyExited(body); };

    }

    public void Stop()
    {
        throw new System.NotImplementedException();
    }

    public void Talk()
    {
        throw new System.NotImplementedException();
    }

    public void Tick(BlackBoard blackBoard)
    {
    }

    public void Walk()
    {
        throw new System.NotImplementedException();
    }

    public void OnArea2DBodyEntered(Node2D body)
    {
        if (body == this)
        {
            return;
        }

        DialogEvent dialogEvent = new DialogEvent(this.Name, "Simon", "Hello, world!");

        EventBus.Instance.Publish(dialogEvent);


    }
    public void OnArea2DBodyExited(Node2D body)
    {
        if (body == this)
        {
            return;
        }



    }
}
