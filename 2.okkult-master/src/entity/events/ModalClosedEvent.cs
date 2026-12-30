using Okkult.Event;
using Okkult.Entity;
namespace Okkult.Event
{
    public class ModalClosedEvent : IEvent
    {
        public string Name { get; set; }

        public IEntity Entity { get; set; }

        public ModalClosedEvent(string name, IEntity entity)
        {
            Name = name;
            Entity = entity;
        }

    }
}