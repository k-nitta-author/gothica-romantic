using System.Linq;
using Godot;
using Okkult.System.Battle;

namespace Okkult.Entity.Battle
{
    public class Phase : IPhase
    {
        public ITurn[] Turns { get; set; }

        public int TurnIdx { get; set; }

        public ITurn CurrentTurn { get; set; }

        public BattleStage battleManager { get; set; }

        public Phase(BattleStage battleManager, IBattler[] battlers)
        {

            this.battleManager = battleManager;

            // Initialize the Turns array
            Turns = new ITurn[battlers.Length];

            // Create a turn for each battler
            for (int i = 0; i < battlers.Length; i++)
            {
                Turns[i] = new Turn(this, battlers[i]);
            }

            this.CurrentTurn = Turns.First();

        }

        public void End()
        {
            throw new global::System.NotImplementedException();
        }

        public void Next()
        {

            this.battleManager.SwtichTeam();

            this.battleManager.CurrentPhase = new Phase(this.battleManager, this.battleManager.Battlers);
        }

        public void Start()
        {
            throw new global::System.NotImplementedException();
        }
    }
}