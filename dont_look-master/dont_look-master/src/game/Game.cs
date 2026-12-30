using Godot;
using System;
using System.Dynamic;

public partial class Game : Node2D
{
    public enum CONTEXT {START, STORY}

    [Export]
    CONTEXT CurrentContext
    {
        get {return currentContext;}
        set {SetCurrentContext(value);}
    }
    CONTEXT currentContext;

    public void SetCurrentContext(CONTEXT context)
    {
        currentContext = context;

        switch (currentContext)
        {
            case CONTEXT.START:
            break;

            case CONTEXT.STORY:
            break;
        }
    }
    
}
