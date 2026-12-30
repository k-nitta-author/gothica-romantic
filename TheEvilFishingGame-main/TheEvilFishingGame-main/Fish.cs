using Godot;
using System;
using Models;
using Actor;
using Godot.NativeInterop;
using System.Collections;

public partial class Fish : Node2D
{
    
    public Models.Fish fishData;

    Game game {get; set;}

    [Export]
    public Vector2 direction { get; set; }

    [Export]
    public float speed {get; set;}

    [Export]
    public bool RandomDir {get; set;}

    [Export]
    public bool RotateTowardTarget {get; set;}

    [Export]
    public float LookRadius {get; set;} = 10;

    public Vector2 velocity {get {return _velocity;} set {_velocity = value;}}
    

    private Vector2 _velocity;

    public static ArrayList FishesPool = new ArrayList();



    public override void _Ready()
    {

        game = Game.GetGame(this);

        FishesPool.Add(this);


        if (RandomDir)
        {
            RandomNumberGenerator randomNumberGenerator = new RandomNumberGenerator();

            randomNumberGenerator.Randomize();

            float x = randomNumberGenerator.RandfRange(0.0f, 1.0f);
            float y = randomNumberGenerator.RandfRange(0.0f, 1.0f);

            direction = new Vector2(x, y);
        }

        if (game == null)
        {
            // do something
        }
        
    }



    public ArrayList GetNeighbors()
    {

        ArrayList Neighbors = new ArrayList();

        foreach (Fish fish in FishesPool)
        {
            if (LookRadius >= this.GlobalPosition.DistanceTo(fish.GlobalPosition) && fish != this)
            {
                Neighbors.Add(fish);
            }

        }

        return Neighbors;
    }

    public void Seek(Vector2 targetPoint)
    {
        if (RotateTowardTarget)
        {
            LookAt(targetPoint);
        }

        direction = GlobalPosition.DirectionTo(targetPoint);
    }

    public Vector2 Avoid(ArrayList neighbors)
    {

        Vector2 steeringForce = Vector2.Zero;

        foreach (Fish n  in neighbors)
        {

            Vector2 toFish = new Vector2(this.GlobalPosition.X - n.GlobalPosition.X, this.GlobalPosition.Y - n.GlobalPosition.Y);

            float distance = toFish.Length();
        
            steeringForce += toFish.Normalized() / distance;

        }

        return steeringForce;
    }

    public void Flee()
    {
        
    }


    public override void _PhysicsProcess(double delta)
    {

        ArrayList neighbors = GetNeighbors();

        this.velocity = direction.Normalized() + Avoid(neighbors);

        this.Position += velocity;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed("Action1"))
        {
            Seek(GetGlobalMousePosition());
        }
    }

    public override void _ExitTree()
    {
        FishesPool.Remove(this);
   }



}
