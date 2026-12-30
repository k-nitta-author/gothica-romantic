using System.Collections.Generic;
using System.Linq;
using Godot;
using Okkult.Event;

public partial class EventBus : Node, IEventPublisher
{
    private List<IEventSubscriber> _subscribers;
    public IEventSubscriber[] Subscribers
    {
        get => _subscribers.ToArray();
        set => _subscribers = new List<IEventSubscriber>(value);
    }

    public static EventBus Instance { get; private set; }

    public override void _Ready()
    {
        base._Ready();
        Instance = this;

        _subscribers = new List<IEventSubscriber>();

        GD.Print("EventBus is ready.");

    }

    public void AddSubscriber(IEventSubscriber subscriber)
    {
        _subscribers.Add(subscriber);

        GD.Print("Subscriber added: " + subscriber.GetType().Name);

        // connect the interacted with event to the subscriber
    }

    public void Publish(IEvent Event)
    {

        GD.Print(this.Subscribers.Length + " subscribers.");


        foreach (IEventSubscriber subscriber in this.Subscribers)
        {

            GD.Print("Publishing event to subscriber: " + subscriber.GetType().Name);

            subscriber.OnEvent(Event);
        }

    }

    public void RemoveSubscriber(IEventSubscriber subscriber)
    {
        _subscribers.Remove(subscriber);
    }





}