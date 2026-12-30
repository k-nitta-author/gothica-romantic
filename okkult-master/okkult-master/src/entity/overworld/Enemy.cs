using Okkult.Component;
using Okkult.Entity;

public class Enemy : IWalkable
{
    public float Speed { get; set; }

    public bool IsWalking => throw new System.NotImplementedException();

    public void Stop()
    {
        throw new System.NotImplementedException();
    }

    public void Tick(BlackBoard blackBoard)
    {
        throw new System.NotImplementedException();
    }

    public void Walk()
    {
        throw new System.NotImplementedException();
    }
}