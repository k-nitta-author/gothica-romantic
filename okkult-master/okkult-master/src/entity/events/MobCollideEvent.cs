using Godot;
using Okkult.Entity;

namespace Okkult.Event
{
    public class MobCollideEvent : IEvent
    {
        public string Name { get; set; }

        public IEntity Entity { get; set; }

        public IEntity OtherEntity { get; set; }

        public Vector2 Position { get; set; }

        public MobCollideEvent(string name, IEntity entity, IEntity otherEntity, Vector2 position)
        {
            Name = name;
            Entity = entity;
            OtherEntity = otherEntity;
            Position = position;
        }

    }

}