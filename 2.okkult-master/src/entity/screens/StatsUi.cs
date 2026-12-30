using Godot;
using Godot.Collections;

public partial class StatsUi : IScreen
{
    GridContainer AttrContainer;
    GridContainer SkillContainer;

    PanelContainer TooltipModal;

    AnimationPlayer Anim;

    TextureRect Portrait;

    Label ClassLabel;
    //Label LevelLabel;

    [Export(PropertyHint.FilePath)]
    public string profileFilePath = "res://public/data/test_simon.profile";

    public string GetProfileImgPath(string characterName)
    {
        return "res://public/assets/images/" + characterName + " portrait" + ".png";

    }

    public override void _Ready()
    {
        base._Ready();

        // initialize variables
        this.AttrContainer = GetNode<GridContainer>("AttrContainer");
        this.SkillContainer = GetNode<GridContainer>("SkillContainer");
        this.TooltipModal = GetNode<PanelContainer>("TooltipModal");
        this.Anim = GetNode<AnimationPlayer>("Anim");
        this.Portrait = GetNode<TextureRect>("Portrait");
        this.ClassLabel = GetNode<Label>("ClassLabel");


        var file = FileAccess.Open(profileFilePath, FileAccess.ModeFlags.Read);

        string raw_text = file.GetAsText();

        Json json = new Json();

        json.Parse(raw_text);

        Dictionary data = (Dictionary)json.Data;

        var name = (string)data["name"];

        string portrait_name = GetProfileImgPath(name);

        this.Portrait.Texture = (Texture2D)GD.Load(portrait_name);

        var attrs = (Godot.Collections.Array)data["attrs"];
        var skills = (Godot.Collections.Array)data["skills"];

        foreach (string attr in attrs)
        {
            Label label = new Label();
            label.Text = attr;
            this.AttrContainer.AddChild(label);
        }

        foreach (string skill in skills)
        {
            Label label = new Label();
            label.Text = skill;
            this.SkillContainer.AddChild(label);
        }

        this.ClassLabel.Text = "Class: " + (string)data["class"];

        file.Close();

    }

    public void Prioritize()
    {
    }

    public void Deprioritize()
    {
    }

}
