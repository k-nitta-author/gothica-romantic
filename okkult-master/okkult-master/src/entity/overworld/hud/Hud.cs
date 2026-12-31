namespace Okkult.Overworld
{

    using Godot;
    using System;
    using Okkult.Event;
    using Okkult.Entity;
    using Okkult.Component;


    public partial class Hud : CanvasLayer, IEventSubscriber, IEntity, IStateMachine
    {
        NotifyModal NotifyModal;
        Control CustsceneControl;
        Control PauseControl;
        AnimationPlayer Anim;
        StatsUi StatsUI;
        DialogModal DialogModal;
        InventoryModal inventoryModal;

        public IState CurrentState { get; set; }

        public override void _Ready()
        {
            base._Ready();

            this.NotifyModal = GetNode<NotifyModal>("NotifyModal");
            this.CustsceneControl = GetNode<Control>("CutsceneControl");
            this.PauseControl = GetNode<Control>("PauseControl");
            this.Anim = GetNode<AnimationPlayer>("Anim");
            this.StatsUI = GetNode<StatsUi>("StatsUI");
            this.DialogModal = GetNode<DialogModal>("DialogModal");
            this.inventoryModal = GetNode<InventoryModal>("InventoryModal");

            EventBus.Instance.AddSubscriber(this);


            var props = GetTree().GetNodesInGroup("Props");

            foreach (var prop in GetTree().GetNodesInGroup("Props"))
            {
                if (prop is IEventPublisher)
                {
                    this.Subscribe((IEventPublisher)prop);
                }
            }

        }

        public override void _Process(double delta)
        {
            base._Process(delta);

            if (Input.IsActionJustPressed("Pause"))
            {
                if (this.PauseControl.Visible)
                {
                    this.HidePauseControl();
                }
                else
                {
                    this.ShowPauseControl();
                }
            }

            if (Input.IsActionJustPressed("ShowStatus"))
            {
                this.StatsUI.Visible = !this.StatsUI.Visible;
            }
        }

        public void _PhysicsProcess(float delta)
        {
            base._PhysicsProcess(delta);

        }

        public void ShowPauseControl()
        {
            this.PauseControl.Show();
            //GetTree().Paused = true;
        }

        public void HidePauseControl()
        {
            this.PauseControl.Hide();
            //GetTree().Paused = false;
        }

        public void Subscribe(IEventPublisher publisher)
        {
            publisher.AddSubscriber(this);
        }

        public void OnEvent(IEvent Event)
        {
            this.NotifyModal.Notify(this.Name, Event.Name);

            if (Event is DialogEvent)
            {
                DialogEvent dialogEvent = (DialogEvent)Event;
                this.DialogModal.ShowDialog(dialogEvent.Speaker, dialogEvent.Text);

            }
        }

        public void Tick(BlackBoard blackBoard)
        {


        }

    }
}
