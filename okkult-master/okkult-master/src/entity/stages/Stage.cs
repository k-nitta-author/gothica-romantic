using Godot;
using Okkult.Component;
using Okkult.Entity;
using Okkult.Event;
using System;

public partial class Stage : Node2D, IEntity, IEventSubscriber
{
    [Export]
    NodePath groundPath;
    [Export]
    NodePath wallPath;
    [Export]
    NodePath buildingPath;

    [Export]
    string battle_scene_path = "res://src/entity/battle/battle_stage.tscn";

    AudioStreamPlayer BgMusic;

    TileMapLayer ground;

    public BlackBoard blackBoard;

    // the current state of the game
    public string current_state = "overworld";

    Player player;

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        this.BgMusic = GetNode<AudioStreamPlayer>("BgMusic");

        this.blackBoard = GetNode<BlackBoard>("BlackBoard");

        EventBus.Instance.AddSubscriber(this);

        BlackBoard.SetMainStage(this);
    }

    public Player GetPlayer() { return player; }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {

        if (this.current_state == "overworld")
        {

            if (Input.IsActionJustPressed("ui_cancel"))
            {

                this.StartBattle();
            }

            if (Input.IsActionJustPressed("Use"))
            {

                WinTheGame();
            };
        }

        else if (this.current_state == "battle")
        {

        }

    }

    public override void _PhysicsProcess(double delta)
    {
        this.Tick(blackBoard);
    }

    private void StartBattle()
    {

        this.blackBoard.Data["battle_active"] = true;

        BattleStage battleStage = GD.Load<PackedScene>(battle_scene_path).Instantiate() as BattleStage;

        battleStage.Setup(this);

        AddChild(battleStage);

        this.current_state = "battle";

    }

    private void WinTheGame()
    {

        const string scenePath = "res://src/entity/screens/WinScreen.tscn";

        GetTree().ChangeSceneToFile(scenePath);
    }

    public void Tick(BlackBoard blackBoard)
    {

        // TODO: precompute the children of stage that are Entities and call their Tick method
        foreach (Node node in this.GetChildren())
        {
            if (node is IEntity)
                ((IEntity)node).Tick(blackBoard);
        }
    }

    public void Subscribe(IEventPublisher publisher)
    {
        throw new NotImplementedException();
    }

    public void OnEvent(IEvent Event)
    {
        if (Event is MobCollideEvent)
        {
            MobCollideEvent mobCollideEvent = (MobCollideEvent)Event;

            this.StartBattle();
        }
    }

    Stage End()
    {
        return this;
    }

    Stage Start()
    {
        return this;
    }

}
