using Godot;
using Okkult.Component;
using Okkult.Entity;
using Okkult.Event;
using System;

public partial class Prop : StaticBody2D, IProp, IEventPublisher, IEventSubscriber
{
    public Sprite2D Body { get; set; }

    [Export]
    public bool CanInteract { get; set; }

    [Export(PropertyHint.MultilineText)]
    [ExportGroup("Dialog")]

    public string InteractDialog;

    public IEventSubscriber[] Subscribers { get; set; }

    [Signal]
    public delegate void InteractedWithEventHandler(string name, Node entity);


    public override void _Ready()
    {
        base._Ready();

        this.Body = GetNode<Sprite2D>("Body");

        EventBus.Instance.AddSubscriber(this);

        this.InputEvent += (Viewport, InputEvent, shapeIdx) => { this.OnInputEvent(InputEvent); };
    }

    public virtual void Interact()
    {
        EmitSignal(SignalName.InteractedWith, InteractDialog, this);
    }

    public virtual void OnInputEvent(InputEvent InputEvent)
    {

        if (InputEvent is InputEventMouseButton)
        {
            Interact();
        }
    }

    public void Publish(IEvent Event)
    {
        throw new NotImplementedException();
    }

    public void AddSubscriber(IEventSubscriber subscriber)
    {
        // connect the interacted with event to the subscriber
        //this.InteractedWith += (Name, Entity) => subscriber.OnEvent(new InteractEvent(Name, this));
    }

    public void RemoveSubscriber(IEventSubscriber subscriber)
    {
        //
    }

    public void Tick(BlackBoard blackBoard)
    {
    }

    public void Subscribe(IEventPublisher publisher)
    {
        throw new NotImplementedException();
    }

    public void OnEvent(IEvent Event)
    {
        throw new NotImplementedException();
    }
}
