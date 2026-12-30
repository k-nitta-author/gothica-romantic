using Okkult.Entity;
using Godot;
using System;
namespace Okkult.Event
{
    public class InteractEvent : IEvent
    {
        public string Name { get; set; }
        public IEntity Entity { get; set; }

        public string Notification { get; set; }

        public Vector2 Position { get; set; }

        public InteractEvent(string name, IEntity entity, Vector2 position, string notification)
        {
            Name = name;
            Entity = entity;
            Position = position;
            Notification = notification;

        }
    }
}