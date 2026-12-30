using Godot;
using System;

public partial class BattlerIcon : Panel
{
    int MaxHp { get; set; }

    int MaxMp { get; set; }

    int CurrentHp { get; set; }

    int CurrentMp { get; set; }

    private bool _isDead;
    public bool IsDead
    {
        get => _isDead;
        set
        {
            _isDead = value;
            Modulate = value ? new Color(1, 0, 0) : new Color(1, 1, 1);
        }
    }

    public override void _Ready()
    {
        base._Ready();


    }

    public void Setup(Tuple<int, int> hp, Tuple<int, int> mp)
    {
        MaxHp = hp.Item1;
        MaxMp = mp.Item1;

        CurrentHp = hp.Item2;
        CurrentMp = mp.Item2;
    }


}
