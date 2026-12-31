namespace Okkult.Event
{
    public interface IEventPublisher
    {

        public IEventSubscriber[] Subscribers { get; set; }

        public void Publish(IEvent Event);

        public void AddSubscriber(IEventSubscriber subscriber);

        public void RemoveSubscriber(IEventSubscriber subscriber);
    }
}