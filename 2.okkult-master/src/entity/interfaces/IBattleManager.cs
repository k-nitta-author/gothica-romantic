using Okkult.System.Battle;

namespace Okkult.Entity.Battle
{
    public interface IBattleManager : IStateMachine
    {

        IPhase CurrentPhase { get; set; }

        IBattler[] Battlers { get; set; }

        public void SwtichTeam();

        public void Win();

        public void Lose();

    }
}