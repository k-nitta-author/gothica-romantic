using Godot;
using Okkult.Component;
using Okkult.Entity;
using Okkult.Event;

public partial class BaseProp : StaticBody2D, IProp, IEventPublisher
{

    public static EventBus EventBus { get; set; }
    public Sprite2D Body { get; set; }
    public bool CanInteract { get; set; }

    [Export]
    public string Tooltip { get; set; }

    [Export]
    public InventoryResource Inventory { get; set; } = new InventoryResource();

    public Area2D Area2D { get; set; }

    private InteractEvent interactEvent;

    public IEventSubscriber[] Subscribers { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }

    public override void _Ready()
    {
        base._Ready();

        this.Area2D = GetNode<Area2D>("Area2D");

        this.Area2D.BodyEntered += (Node2D body) => { OnArea2DBodyEntered(body); };
        this.Area2D.BodyExited += (Node2D body) => { OnArea2DBodyExited(body); };

    }


    public virtual void Interact()
    {
        this.interactEvent = new InteractEvent(this.Name, this, this.GlobalPosition, this.Tooltip);
        EventBus.Instance.Publish(this.interactEvent);
    }

    public void Tick(BlackBoard blackBoard)
    {


    }


    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);

        if (Input.IsActionJustPressed("ui_accept") && this.CanInteract)
        {
            Interact();
        }
    }

    public void OnArea2DBodyEntered(Node2D body)
    {
        if (body == this)
        {
            return;
        }

        this.CanInteract = true;
    }

    public void OnArea2DBodyExited(Node2D body)
    {
        if (body == this)
        {
            return;
        }

        this.CanInteract = false;
    }

    public void Publish(IEvent Event)
    {
        throw new System.NotImplementedException();
    }

    public void AddSubscriber(IEventSubscriber subscriber)
    {
        throw new System.NotImplementedException();
    }

    public void RemoveSubscriber(IEventSubscriber subscriber)
    {
        throw new System.NotImplementedException();
    }
}