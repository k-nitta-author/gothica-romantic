namespace Okkult.Entity
{
    public interface IWalkable : IEntity
    {

        public float Speed { get; set; }

        public bool IsWalking { get; }

        public void Walk();

        public void Stop();

        //public void Seek();

        //public void Avoid();

        //public void Wander()
    }
}