using Godot;
using Godot.Collections;
using Okkult.Entity;
using System;
using System.Linq;

public partial class SkillsModal : PanelContainer, Component
{

    string[] skills;

    ItemList itemList;

    static Component[] Instances { get; set; }


    public override void _Ready()
    {

        //Instances.Append(this);

        this.itemList = GetNode<ItemList>("ItemList");

        base._Ready();

        var file = FileAccess.Open("res://public/data/.skills", FileAccess.ModeFlags.Read);
        string raw_text = file.GetAsText();

        Json json = new Json();

        json.Parse(raw_text);

        Dictionary data = (Dictionary)json.Data;

        var skills = (Godot.Collections.Array)data["skills"];

        foreach (Dictionary skill in skills)
        {
            GD.Print(skill["name"]);

            this.itemList.AddItem((string)skill["name"]);
        }



        file.Close();

    }


}
