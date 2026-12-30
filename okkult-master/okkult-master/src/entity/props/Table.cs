using Godot;
using System;
using Okkult.Entity;
using Okkult.Event;

public partial class Table : BaseProp, IInteractible, IEventPublisher
{
    public IEventSubscriber[] Subscribers { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

    public void OnEvent(IEvent Event)
    {
        throw new NotImplementedException();
    }

    public void Subscribe(IEventPublisher publisher)
    {
        throw new NotImplementedException();
    }

    public override void Interact()
    {
        base.Interact();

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
