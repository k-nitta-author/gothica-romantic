using Godot;
using System;
using Okkult.Entity;
using Okkult.Component;
using System.Collections.Generic;

public partial class MobBattler : Node2D, IBattler, IStateMachine
{

    public Area2D SelectArea;

    [Export]
    private int _hp;
    public int Hp
    {
        get => _hp;
        set
        {
            _hp = value;
            if (_hp <= 0)
            {
                Die();
            }
        }
    }
    [Export]
    public int MaxHp { get; set; }

    [Export]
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
    public IBattler Target { get; set; }

    [Signal]
    public delegate void OnDamagedEventHandler(int damage);

    [Signal]
    public delegate void OnDeadEventHandler();


    public IState CurrentState => throw new NotImplementedException();

    private bool _isSelected;



    [Export]
    public bool IsSelected
    {
        get { return _isSelected; }
        set
        {
            _isSelected = value;

            // set outline thickness
            ShaderMaterial material = (ShaderMaterial)this.Material;
            material.SetShaderParameter("outline_thickness", 1f * (_isSelected ? 1 : 0));

        }
    }

    public bool IsHoveredOver { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    IState IStateMachine.CurrentState { get => CurrentState; set => throw new NotImplementedException(); }
    public Dictionary<string, int> Stats { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    public bool IsDead { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }



    public override void _Ready()
    {
        base._Ready();

        this.SelectArea = GetNode<Area2D>("SelectArea");

        // connect signals to toggle selection
        this.SelectArea.InputEvent += (viewport, @event, shapeIdx) => { Select(viewport, @event, (int)shapeIdx); };

    }


    public void Select(Node viewport, InputEvent @event, int shapeIdx)
    {

        if (@event is InputEventMouseButton mouseEvent && mouseEvent.IsPressed() && mouseEvent.ButtonIndex == MouseButton.Left)
        {
            GD.Print("SELECTED");

            IsSelected = !IsSelected;

        }



    }


    public void Attack()
    {
        throw new NotImplementedException();
    }

    public void ChangeState(IState newState)
    {
        throw new NotImplementedException();
    }

    public void Defend()
    {
        throw new NotImplementedException();
    }

    public void Magic()
    {
        throw new NotImplementedException();
    }

    public void Run()
    {
        throw new NotImplementedException();
    }

    public void Die()
    {
        QueueFree();
    }

    public void Tick(BlackBoard blackBoard)
    {
        if (this._isSelected)
        {
            blackBoard.Data["selected_battler"] = this;

        }
    }

    public void TakeDamage(int damage)
    {
        this.Hp -= damage;

        EmitSignal(SignalName.OnDamaged, damage);
    }
}
