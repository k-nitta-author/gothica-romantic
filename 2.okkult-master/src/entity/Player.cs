using Godot;
using Okkult.Entity;
using Okkult.Component;
using Okkult.Event;

public partial class Player : CharacterBody2D, IWalkable, ITalkable, IEventSubscriber
{
    public bool IsWalking { get; set; } = false;
    public bool IsTalking { get; set; }

    [Export]
    public bool CanTalk { get; set; }

    [Export]
    [ExportGroup("Movement")]
    public float Speed { get; set; }

    private Sprite2D Head;
    private Sprite2D Body;

    private AnimationPlayer animationPlayer;

    public bool IsActive { get; set; } = true;

    // Called when the node enters the scene tree for the first time.

    public override void _Ready()
    {
        this.Head = GetNode<Sprite2D>("Head");
        this.Body = GetNode<Sprite2D>("Body");
        this.animationPlayer = GetNode<AnimationPlayer>("AnimationPlayer");

        EventBus.Instance.AddSubscriber(this);

    }

    public Player PlaceAtDoor()
    {
        return this;
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _PhysicsProcess(double delta)
    {

        if (this.IsActive == false)
        {
            return;
        }

        float X_axis = Input.GetAxis("MoveLeft", "MoveRight");
        float Y_axis = Input.GetAxis("MoveUp", "MoveDown");

        Vector2 vector = new Vector2(X_axis, Y_axis);

        // convert the vector to isometric movement
        this.Velocity = vector.Normalized() * this.Speed;


        this.IsWalking = !(X_axis == 0 && Y_axis == 0);

        // TODO: create method that rotates the sprites based on direction
        Vector2 offset_mouse_pos = GetLocalMousePosition().Rotated(-0.78539816f);

        // TODO: investigate why it never reaches 4
        int head_frame = ((int)Mathf.Abs(offset_mouse_pos.Angle() / 0.78539816f) % 5);

        int body_frame = ((int)Mathf.Abs(Velocity.Angle() / 0.78539816f) % 5);

        this.Head.FlipH = (offset_mouse_pos.Angle() < 0);
        this.Body.FlipH = (Velocity.X > 0);

        this.Head.Frame = (head_frame);


        if (Velocity.Angle() < 0)
        {
            Rect2 rect = this.Body.RegionRect;
            rect.Position = new Vector2(80, 16);
            this.Body.RegionRect = (rect);
        }

        else
        {
            Rect2 rect = this.Body.RegionRect;
            rect.Position = new Vector2(0, 16);
            this.Body.RegionRect = (rect);
        }


        if (this.IsWalking)
        {
            this.Walk();
        }
        else
        {
            this.Stop();
        }

    }

    public void Walk()
    {

        this.MoveAndSlide();
        animationPlayer.Play("anim test");


    }

    public void Stop()
    {
        animationPlayer.Stop();
    }

    public void Talk()
    {

    }

    // called every tick by the parent node
    public void Tick(BlackBoard blackBoard)
    {

        if (blackBoard.Data.ContainsKey("battle_active"))
        {
            this.IsActive = !(bool)blackBoard.Data["battle_active"];
        }
        else
        {
            //this.IsActive = true; // Default behavior if key is missing
        }
    }

    public void Subscribe(IEventPublisher publisher)
    {

    }

    public void OnEvent(IEvent Event)
    {

        if (Event is ModalOpenEvent)
        {
            this.IsActive = false;
        }

        if (Event is ModalClosedEvent)
        {
            this.IsActive = true;
        }
    }

}
