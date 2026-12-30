namespace Okkult.Entity
{
    public interface IStateMachine
    {

        public IState CurrentState { get; set; }

    }
}