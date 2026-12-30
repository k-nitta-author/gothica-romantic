using Godot;
using System;
using System.Linq;
using Okkult.System.Battle;
using Okkult.Entity.Battle;
using Okkult.Entity;
using Okkult.Component;

public partial class BattleStage : CanvasLayer, IBattleManager, IEntity
{

    AnimationPlayer animationPlayer;
    AudioStreamPlayer Music;

    public BattlePlayer battlePlayer;

    Hud hud;

    public IPhase CurrentPhase { get; set; }
    public IBattler[] Battlers { get; set; }

    public bool PlayerTurn = false;

    private Turn CurrentTurn;

    [Signal]
    public delegate void OnWinEventHandler();

    [Signal]
    public delegate void OnLoseEventHandler();

    [Signal]
    public delegate void OnPlayerTurnEventHandler();

    [Signal]
    public delegate void OnEnemyTurnEventHandler();

    [Signal]
    public delegate void OnNextTurnEventHandler();

    public IBattler currentBattler { get; set; }
    public IState CurrentState { get; set; }



    public override void _Ready()
    {
        this.animationPlayer = GetNode<AnimationPlayer>("Anim");
        this.Music = GetNode<AudioStreamPlayer>("Music");
        this.battlePlayer = GetNode<BattlePlayer>("BattlePlayer");

        this.hud = GetNode<Hud>("Hud");

        this.hud.setup(this);

        this.Battlers = this.GetPlayerTeam();

        MobBattler[] mobBattlers = GetTree().GetNodesInGroup("MobBattler").Cast<MobBattler>().ToArray();


        foreach (var mobBattler in mobBattlers)
        {
            mobBattler.OnDamaged += (int damage) =>
            {

                this.hud.SpawnDmgNumber(damage, mobBattler.Position);
            };
        }

        this.CurrentPhase = new Phase(this, this.Battlers);

        // TODO: remove the Turn cast when you have better support for differnt types of turns
        // as Turn is the only one wiht the signal implmented
        this.CurrentTurn = (Turn)this.CurrentPhase.CurrentTurn;

    }

    public void Setup(Stage stage)
    {
        this.OnLose += () =>
        {

            End(stage);

        };

        this.OnWin += () =>
        {
            End(stage);
        };
    }

    public void End(Stage stage)
    {
        stage.current_state = "overworld";

        stage.blackBoard.Data["battle_active"] = false;

        this.QueueFree();
    }

    public override void _Process(double delta)
    {

        if (Input.IsActionJustPressed("ui_accept") && !this.PlayerTurn)
        {
            this.PlayNextTurn();
        }

        if (GetTree().GetNodesInGroup("MobBattler").Count() == 0)
        {
            this.Win();
        }

    }

    public IBattler[] GetPlayerTeam()
    {
        return new IBattler[] { this.battlePlayer };
    }

    // Currently in testing. Needs to be refactored to get enemies from
    // file or database
    public IBattler[] GetEnemyTeam()
    {

        var mobBattlers = GetTree().GetNodesInGroup("MobBattler");

        return mobBattlers.Cast<IBattler>().ToArray();
    }

    public void SwtichTeam()
    {

        if (PlayerTurn == false)
        {
            this.Battlers = this.GetPlayerTeam();
            PlayerTurn = true;
            currentBattler = Battlers.First();
        }

        else
        {
            this.Battlers = this.GetEnemyTeam();
            PlayerTurn = false;
        }

    }


    public void PlayNextTurn()
    {

        this.CurrentPhase.CurrentTurn.Next();
        this.CurrentPhase.CurrentTurn.Start();

        if (this.PlayerTurn == true)
        {
            EmitSignal(SignalName.OnPlayerTurn);

        }
        else
        {
            EmitSignal(SignalName.OnEnemyTurn);
        }

    }

    public void Win()
    {
        EmitSignal(SignalName.OnWin);

        QueueFree();
    }

    public void Lose()
    {
        EmitSignal(SignalName.OnLose);

    }

    public void Tick(BlackBoard blackBoard)
    {

        if (!(BlackBoard.CurrentBattleStage == this))
        {
            BlackBoard.CurrentBattleStage = this;
        }

        foreach (Node node in GetChildren())
        {
            if (node is IEntity)
            {
                ((IEntity)node).Tick(blackBoard);
            }
        }

    }

}
