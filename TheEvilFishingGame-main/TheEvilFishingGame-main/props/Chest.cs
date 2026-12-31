using Godot;
using Prop;

public partial class Chest: BaseProp
{
    [Export]
    public bool Open = false;

    [Export]
    public int Amount = 1;


    public override void _Ready()
    {
        base._Ready();
    }

    public void Interact()
    {
        if (Open){return;}

        Open = true;

        game.currencyService.Add(Amount);
    }




}