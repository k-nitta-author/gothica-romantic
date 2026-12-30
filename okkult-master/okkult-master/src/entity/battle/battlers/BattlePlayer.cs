using System.Collections;
using System.Collections.Generic;
using Godot;
using Okkult.Component;
using Okkult.Entity;

public partial class BattlePlayer : Node2D, IBattler
{

    public int Hp { get; set; }
    [Export]
    public int MaxHp { get; set; }

    public int Mana { get; set; }
    [Export]
    public int MaxMana { get; set; }

    [Export]
    public int Atk { get; set; }
    [Export]
    public int Def { get; set; }
    [Export]
    public int Mag { get; set; }
    [Export]
    public int Spd { get; set; }

    private PackedScene battlerIcon = GD.Load<PackedScene>("res://src/component/Battler/battler_icon.tscn");



    public IBattler Target { get; set; }

    public IState CurrentState { get; set; }
    private bool _isSelected;

    [Signal]
    public delegate void OnDamagedEventHandler();

    [Signal]
    public delegate void OnDeadEventHandler();

    [Export]
    public bool IsSelected
    {
        get { return _isSelected; }
        set
        {
            _isSelected = value;
            ShaderMaterial material = (ShaderMaterial)this.Material;
            material.SetShaderParameter("outline_thickness", 1f * (_isSelected ? 1 : 0));
        }
    }

    public bool IsHoveredOver { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }
    public Dictionary<string, int> Stats { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }
    public bool IsDead { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }

    public void ChangeState(IState newState)
    {
        ;
    }

    public void Attack()
    {
        GD.Print("attack");

        this.Target = (IBattler)GetTree().GetNodesInGroup("MobBattler")[0];

        this.Target.TakeDamage(this.Atk);

        GD.Print(((MobBattler)this.Target).Name, this.Target.Hp);

    }

    public void Defend()
    {
        GD.Print("def");
    }

    public void Magic()
    {
        GD.Print("magic");
    }

    public void Run()
    {
        GD.Print("run");
    }

    public void Die()
    {

    }

    public BattlerIcon CreateBattlerIcon()
    {

        BattlerIcon battlerIconInstance = this.battlerIcon.Instantiate<BattlerIcon>();



        return battlerIconInstance;

    }

    public override void _Ready()
    {
        base._Ready();
    }

    public static BattlePlayer Instantiate()
    {
        return GD.Load<PackedScene>("res://src/entity/battle/BattlePlayer.tscn").Instantiate<BattlePlayer>();
    }

    // TODO: add stats
    public void Configure(DictionaryBase s)
    {

    }

    public void Tick(BlackBoard blackBoard)
    {
        blackBoard.Data["player_active"] = _isSelected;
    }

    public void TakeDamage(int damage)
    {
        this.Hp -= damage;
    }
}
