using Godot;
using Okkult.Component;
using Okkult.Entity;
using Okkult.Event;
using System;
using System.Collections.Generic;

public partial class NotifyModal : PanelContainer, IEventSubscriber, IEntity
{

    private AudioStreamPlayer Sfx; // typewriter Sound effect

    private RichTextLabel Body; // Body

    private AnimationPlayer Anim; // Animation Player

    private Tween Tween; // Tween

    private bool IsCompleteText = true;


    private string[] testDialog = new string[] {
        "Hello, welcome to the game.",

        "This is a test dialog.",

        "This is a test dialog.",

        "This is a test dialog."

    };


    public override void _Ready()
    {
        this.Sfx = GetNode<AudioStreamPlayer>("Sfx");
        this.Body = GetNode<RichTextLabel>("Body");


        // connect the input recieved signal to self
        this.GuiInput += (InputEvent) => { _OnGuiInput(InputEvent, this.IsCompleteText); };

        EventBus.Instance.AddSubscriber(this);

    }

    // 
    public void Notify(string message, string bodyText)
    {

        this.Tween = this.CreateTween();

        // connect the tween finished signal to self
        this.Tween.Finished += () => { this.IsCompleteText = true; this.Tween.Stop(); };

        this.FocusMode = FocusModeEnum.All; // Set the focus mode to all
        this.GrabFocus(); // Grab the focus

        this.Visible = true;

        int bodyTextLength = bodyText.Length; // Get the length of the body text

        this.Body.Text = bodyText; // Set the body text
        this.Body.VisibleRatio = 0; // Set the body text to be invisible

        this.IsCompleteText = false;

        this.Tween.TweenProperty(this.Body, "visible_ratio", 1, 0.04 * bodyTextLength); // Tween the body text to be visible

        this.Sfx.Play(); // Play the sound effect when the notification appears

    }

    public void _OnGuiInput(InputEvent @event, bool IsCompleteText)
    {

        if (@event is InputEventMouseButton mouseButtonEvent)
        {
            if (mouseButtonEvent.IsPressed())
            {

                GD.Print("Mouse button pressed.");

                this.Tween.Stop(); // Stop the tween
                this.Body.VisibleRatio = 1; // Set the body text to be visible
                this.Sfx.Stop(); // Stop the sound effect

                ModalClosedEvent modalClosedEvent = new ModalClosedEvent("NotifyModal", this);

                EventBus.Instance.Publish(modalClosedEvent); // Publish the modal closed event

                // If the text is complete and the user clicks the mouse button
                this.Visible = false; // Hide the notification
            }
        }





    }

    public void Subscribe(IEventPublisher publisher)
    {
        throw new NotImplementedException();
    }

    public void OnEvent(IEvent Event)
    {

        if (Event is InteractEvent)
        {
            InteractEvent interactEvent = (InteractEvent)Event;
            this.Notify(interactEvent.Name, interactEvent.Notification);

            ModalOpenEvent modalOpenEvent = new ModalOpenEvent("NotifyModal", this);

            EventBus.Instance.Publish(modalOpenEvent); // Publish the modal open event

        }

    }

    public void Tick(BlackBoard blackBoard)
    {
        throw new NotImplementedException();
    }
}
