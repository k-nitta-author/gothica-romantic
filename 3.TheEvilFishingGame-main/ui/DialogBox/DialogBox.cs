using Godot;
using Models;
using State;
using System;

// write up the different dialog states; 



public partial class DialogBox : Control, iStateMachine
{

    public iState[] states { get; set; }
    public iState CurrentState { get; set; }

    [Export]
    public MODE CurrentMode { get {return _CurrentMode;}set {_CurrentMode = value;}}
    private MODE _CurrentMode;

    RichTextLabel DialogBody {get; set;}
    Label CharacterNameLabel {get; set;}

    TextureRect Portrait {get; set;}

    AnimationPlayer Anim {get; set;}

    // TODO: create a custom settings resource which loads from file
    // all config for dialog boxes
    //[Export]
    //Resource DialogBoxSettings {get; set;}

    public Dialog CurrentDialog {get; set;}

    public enum MODE
    {
        CHARACTER,
        INFO,
        SPECIAL
    }

    public enum DialogSpeed {
        SLOW,
        MEDIUM,
        FAST,
        VERY_FAST    
    }

    [Export]
    DialogSpeed CurrentDialogSpeed = DialogSpeed.MEDIUM;


    public override void _Ready()
    {
        this.DialogBody = (RichTextLabel)this.GetNode("PanelContainer/Body");
        this.CharacterNameLabel = (Label)this.GetNode("CharacterNameLabel");
        this.Portrait = (TextureRect)this.GetNode("Portrait");
        this.Anim = (AnimationPlayer)this.GetNode("Anim");
        

        ShowDialogBox(true);

        this.CurrentDialog = DialogService.GetDialogByName("asdas");

        GD.Print(this.CurrentDialog);

    }


    public void ShowDialogBox(bool value)
    {
        this.Visible = value;
    }


    // play dialog, wait for input, play dialog again
    public void PlayDialog()
    {
        DialogSegment ds = CurrentDialog.GetNextDialogSegment();

        if (ds is null)
        {

            this.ShowDialogBox(false);
            return;
        }

        this.CharacterNameLabel.Text = ds.Speaker;
        
        this.DialogBody.Text = ds.Body;

        this.DialogBody.VisibleRatio = 0.0f;
    }

    public override void _PhysicsProcess(double delta)
    {
        
        float newVisibleRatio = (float)Mathf.Lerp(this.DialogBody.VisibleRatio, 1.0d, 0.5d);
        DialogBody.VisibleRatio = newVisibleRatio;
    }


    public override void _UnhandledInput(InputEvent @event)
    {
        // when player progresses dialog
        // proceed with next

        if (@event.IsActionPressed("ui_accept"))
        {
            PlayDialog();
        }


    }



    
}
