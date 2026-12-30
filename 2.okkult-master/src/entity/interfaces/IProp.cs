using Godot;
namespace Okkult.Entity
{

    public interface IProp : IEntity, IInteractible
    {

        public Sprite2D Body { get; set; } // The body of the prop

        public bool CanInteract { get; set; } // Can the prop be interacted with
    }
}