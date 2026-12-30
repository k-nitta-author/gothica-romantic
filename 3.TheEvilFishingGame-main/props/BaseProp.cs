using Prop;
using Godot;
using Event;

namespace Prop
{
    public partial class BaseProp: CharacterBody2D, IEventSubscriber
    {

        public Game game;

        public override void _Ready()
        {
            this.game = (Game)GetTree().CurrentScene;


        }
        
    }
}