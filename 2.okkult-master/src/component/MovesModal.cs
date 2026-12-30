using Godot;
using Okkult.Component;
using Okkult.Entity;
using System;
using System.Collections.Generic;

public partial class MovesModal : PanelContainer, IEntity
{

    ItemList itemList;

    public BattleStage battleStage;

    public BattlePlayer battlePlayer;

    readonly Dictionary<int, string> moves = new() {
        {0, "Attack"},
        {1, "Defend"},
        {2, "Skill"},
        {3, "Run"}
    };


    public override void _Ready()
    {
        base._Ready();

        this.itemList = GetNode<ItemList>("ItemList");

        this.itemList.ItemSelected += (index) => { OnItemSelected((int)index); };

    }

    public void Setup(BattleStage battleStage)
    {

        this.battleStage = battleStage;
        this.battlePlayer = battleStage.battlePlayer;

        this.itemList.ItemSelected += (index) =>
        {
            battleStage.PlayNextTurn();
        };

        battleStage.OnNextTurn += () =>
        {
            this.Visible = false;
        };

    }

    public void OnItemSelected(int idx)
    {


        switch (idx)
        {
            case 0:
                battlePlayer.Attack();
                break;
            case 1:
                battlePlayer.Defend();
                break;
            case 2:
                battlePlayer.Magic();
                break;
            case 3:
                battlePlayer.Run();
                break;
        }

        this.itemList.DeselectAll();
        Visible = false;

    }

    public void Tick(BlackBoard blackBoard)
    {

        this.Visible = (bool)blackBoard.Data["player_active"] == true;

    }

}
