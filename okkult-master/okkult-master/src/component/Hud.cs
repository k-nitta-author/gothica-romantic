using Godot;
using Okkult.Component;
using Okkult.Entity;
using System.Collections.Generic;
using System.Linq;

public partial class Hud : CanvasLayer, IEntity, Component
{


    private HBoxContainer battlerIconsContainer;

    private AnimationPlayer Anim { get; set; }

    private PackedScene battlerIcon = GD.Load<PackedScene>("res://src/component/Battler/battler_icon.tscn");

    private Dictionary<string, string> TESTDATA = new Dictionary<string, string>() { { "name", "test" }, { "hp", "100" }, { "maxhp", "100" } };

    private Label HelpBody { get; set; }

    private Label PhaseNotice { get; set; }

    private MovesModal movesModal { get; set; }

    private PanelContainer SkillsModal { get; set; }

    private Control control { get; set; }

    private EffectsControl effectsControl { get; set; }

    BlackBoard blackBoard { get; set; }

    public override void _Ready()
    {
        base._Ready();

        //Instances.Append(this);

        this.Anim = GetNode<AnimationPlayer>("Anim");

        this.control = GetNode<Control>("Control");

        this.movesModal = GetNode<MovesModal>("Control/MovesModal");
        this.SkillsModal = GetNode<PanelContainer>("Control/SkillsModal");
        this.battlerIconsContainer = GetNode<HBoxContainer>("Control/BattlerIcons");

        this.HelpBody = GetNode<Label>("Control/HelpSection/HelpBody");

        this.PhaseNotice = GetNode<Label>("Control/PhaseNotice");

        this.AnimatePhaseNotice("Bob's");

        this.effectsControl = GetNode<EffectsControl>("Control/EffectsControl");


        ConfigureComponents();


    }

    public void setup(BattleStage battleStage)
    {

        movesModal.Setup(battleStage);

        battleStage.OnNextTurn += () =>
        {
            this.AnimatePhaseNotice("Bob's Turn");
        };

        battleStage.OnWin += () =>
        {
            this.AnimatePhaseNotice("You Win");
        };

        battleStage.OnLose += () =>
        {
            this.AnimatePhaseNotice("You Lose");
        };

        battleStage.OnPlayerTurn += () =>
        {
            this.AnimatePhaseNotice("Your Turn");
            this.movesModal.Show();
        };

        battleStage.OnEnemyTurn += () =>
        {
            this.AnimatePhaseNotice("Bob's Turn");
        };

    }

    public void ConfigureComponents()
    {
        FileAccess fileAccess = FileAccess.Open("res://public/data/.team", FileAccess.ModeFlags.Read);

        string raw_text = fileAccess.GetAsText();

        Json json = new Json();

        json.Parse(raw_text);

        Godot.Collections.Dictionary data = (Godot.Collections.Dictionary)json.Data;

        var members = (Godot.Collections.Array)data["members"];

        foreach (Godot.Collections.Dictionary member in members)
        {
            this.AddBattlerIcon(member);
        }

        fileAccess.Close();
    }



    public void AddBattlerIcon(Godot.Collections.Dictionary member)
    {

        // initialize battler icon
        BattlerIcon battlerIconInstance = this.battlerIcon.Instantiate<BattlerIcon>();

        battlerIconInstance.IsDead = (bool)member["dead"];

        this.battlerIconsContainer.AddChild(battlerIconInstance);

    }

    public void removeBattlerIcon(int idx)
    {

        // remove battler icon
        this.battlerIconsContainer.GetChild<BattlerIcon>(idx).QueueFree();

    }


    public void SetHelpText(string text)
    {
        // set the help text
        this.HelpBody.Text = text.ToUpper();
    }

    public void AnimatePhaseNotice(string BattlerName)
    {

        this.PhaseNotice.Show();
        this.PhaseNotice.Text = BattlerName + " PHASE";

        //this.Anim("PhaseNotice");
    }

    public void Tick(BlackBoard blackBoard)
    {


        foreach (Node node in this.control.GetChildren())
        {
            if (node is IEntity)
            {
                ((IEntity)node).Tick(blackBoard);
            }
        }



    }


    public void OnSkillItemSelected(int idx)
    {

    }

    public void SpawnDmgNumber(int damage, Vector2 position)
    {
        this.effectsControl.ShowDamageNumberAt(damage, position);
    }
}
