using Okkult.System.Battle;
using Godot;

namespace Okkult.Entity.Battle
{
    public class Turn : ITurn
    {
        public IBattler battler { get; set; }
        public IPhase Phase { get; set; }

        public Turn(IPhase phase, IBattler battler)
        {

            this.battler = battler;
            this.Phase = phase;





        }

        public void End()
        {

            if (this.battler is not null)
            { this.battler.IsSelected = false; }
        }

        public void Next()
        {
            this.Phase.TurnIdx += 1;

            if (this.Phase.TurnIdx >= this.Phase.Turns.Length)
            {
                this.Phase.Next();
            }

            // TODO: consider moving this method into PHASE
            this.Phase.CurrentTurn = this.Phase.TurnIdx < this.Phase.Turns.Length ? this.Phase.Turns[this.Phase.TurnIdx] : null;

            this.End();

        }

        public void Start()
        {

            this.battler.IsSelected = true;

        }
    }
}