using Okkult.Entity;

namespace Okkult.System.Battle
{
    public interface ITurn
    {

        IBattler battler { get; set; }

        IPhase Phase { get; set; }

        void Start();
        void End();

        void Next();
    }
}