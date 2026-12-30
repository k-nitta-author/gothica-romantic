using Godot;
using System;

public partial class EffectsControl : Control
{


    public override void _Ready()
    {

    }


    private Label CreateDamageNumber(int damage)
    {
        PackedScene dmg_number = (PackedScene)GD.Load("res://src/component/Battler/DamageNumberLabel.tscn");

        Label dmg_number_label = (Label)dmg_number.Instantiate();

        dmg_number_label.Text = damage.ToString();


        return dmg_number_label;
    }

    public void ShowDamageNumberAt(int damage, Vector2 position)
    {
        Label dmg_number = CreateDamageNumber(damage);

        dmg_number.Position = position;

        GetTree().CreateTween().TweenProperty(dmg_number, "position", position + new Vector2(0, -150), 0.5f);
        GetTree().CreateTween().TweenProperty(dmg_number, "modulate:a", 0, 0.5f);

        this.AddChild(dmg_number);
    }



}
