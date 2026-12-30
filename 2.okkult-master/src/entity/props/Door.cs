using Godot;
using Okkult.Entity;


public partial class Door : BaseProp, IBreakable

{
    [Export]
    public int durability { get; set; }

    private bool _isOpen;
    [Export]
    public bool IsOpen
    {
        get => _isOpen;
        set
        {
            _isOpen = value;
            this.Visible = !value;
        }
    }

    public override void _Ready()
    {
        base._Ready();

        this.Area2D = GetNode<Area2D>("Area2D");

        this.Area2D.BodyEntered += (Node2D body) => { OnArea2DBodyEntered(body); };
        this.Area2D.BodyExited += (Node2D body) => { OnArea2DBodyExited(body); };

    }

    public void Break()
    {
    }

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);

    }

    public override void Interact()
    {
        base.Interact();

        this.IsOpen = !this.IsOpen;

    }



}
