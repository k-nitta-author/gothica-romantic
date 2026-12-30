namespace Okkult.Event
{
    public interface IEventSubscriber
    {
        public void Subscribe(IEventPublisher publisher);

        public void OnEvent(IEvent Event);
    }
}