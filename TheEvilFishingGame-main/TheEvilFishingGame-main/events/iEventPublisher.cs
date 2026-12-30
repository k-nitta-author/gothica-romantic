using System.Collections;
using System.Collections.Generic;
using Godot;


namespace Event
{
    public interface IEventPublisher
    {

        public Dictionary<int, ArrayList> Subscriptions {get; set;}

        void Publish();

        void Subscribe(IEventSubscriber subscriber);
    }    
}
