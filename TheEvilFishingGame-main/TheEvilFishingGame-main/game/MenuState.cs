using Godot;
using System.Collections.Generic;
using State;

namespace GameStates
{
    public partial class MenuState : Resource, iState
    {

        private iStateMachine stateMachine;

        public void Enter(iStateMachine stateMachine)
        {
            
        }

        public void Execute()
        {
            
        }

        public void Exit()
        {
            
        }

        public void ParseInput(InputEvent e)
        {
            throw new System.NotImplementedException();
        }
    }
}
