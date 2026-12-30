using Godot;
using State;
using System;
using UI;

class IntroState : iState
{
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
        throw new NotImplementedException();
    }
}

class StatAllocState : iState
{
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
        throw new NotImplementedException();
    }
}

class CharacterDetailState : iState
{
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
        throw new NotImplementedException();
    }

}

class OutroState : iState
{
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
        throw new NotImplementedException();
    }
}

public partial class MenuLayer : CanvasLayer, IUILayer
{
    public bool IsActive { get; set; }
    public iState[] states { get; set; }
    public iState CurrentState { get; set; } = new NullState();

    public override void _PhysicsProcess(double delta)
    {
        this.CurrentState.Execute();
    }


    
}
