using Godot;

namespace Okkult.Entity
{
    public interface ITalkable
    {
        bool IsTalking { get; set; }

        [Export]
        bool CanTalk { get; set; }

        public void Talk();
    }
}