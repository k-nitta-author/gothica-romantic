namespace Okkult.System.Battle
{
    public interface IPhase
    {
        ITurn[] Turns { get; set; }

        ITurn CurrentTurn { get; set; }

        int TurnIdx { get; set; }

        public void Start();
        public void End();
        public void Next();
    }
}