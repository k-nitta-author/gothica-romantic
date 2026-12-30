using Godot;
using Godot.Collections;
using Okkult.Entity;
using System;

public partial class ShopUi : IScreen, IStateMachine
{

    Label label;

    ItemList Items;

    Control QtyModal;

    TextureRect Portrait;

    AnimationPlayer Anim;

    Button BuyButton;
    Button SellButton;

    Button TalkButton;

    Button ExitButton;

    VBoxContainer ButtonsContainer;

    public IState CurrentState { get; set; }


    public override void _Ready()
    {
        base._Ready();
        this.label = GetNode<Label>("Label");
        this.Items = GetNode<ItemList>("Items");
        this.QtyModal = GetNode<Control>("QtyModal");
        this.Portrait = GetNode<TextureRect>("Portrait");
        this.Anim = GetNode<AnimationPlayer>("Anim");

        this.ButtonsContainer = GetNode<VBoxContainer>("VBoxContainer");

        this.BuyButton = GetNode<Button>("VBoxContainer/BuyButton");
        this.SellButton = GetNode<Button>("VBoxContainer/SellButton");
        this.TalkButton = GetNode<Button>("VBoxContainer/TalkButton");
        this.ExitButton = GetNode<Button>("VBoxContainer/ExitButton");

        this.BuyButton.Pressed += () => { BuyItem(); };
        this.SellButton.Pressed += () => { SellItem(); };
        this.TalkButton.Pressed += () => { Talk(); };
        this.ExitButton.Pressed += () => { Exit(); };

        // initialize data

        FileAccess file = FileAccess.Open("res://public/data/.items", FileAccess.ModeFlags.Read);

        string raw_text = file.GetAsText();

        Json json = new Json();

        json.Parse(raw_text);

        Dictionary data = (Dictionary)json.Data;

        GD.Print(data["items"]);

        foreach (Dictionary item in (Godot.Collections.Array)data["items"])
        {
            this.Items.AddItem((string)item["name"]);
        }

        file.Close();
    }

    public void BuyItem()
    {
        GD.Print("Buying Item");
    }

    public void SellItem()
    {
        this.QtyModal.Visible = true;
    }

    public void Exit()
    {
        this.Visible = false;
    }

    public void Talk()
    {

    }

    public void Prioritize()
    {

    }

    public void Deprioritize()
    {

    }

}
