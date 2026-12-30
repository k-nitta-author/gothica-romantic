using Okkult.Entity;

namespace Okkult.Event
{
    public class ModalOpenEvent : IEvent
    {
        public string Name { get; set; }

        public IEntity Entity { get; set; }

        public ModalOpenEvent(string name, IEntity entity)
        {
            Name = name;
            Entity = entity;
        }

    }
}