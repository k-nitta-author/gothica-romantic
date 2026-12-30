using Godot;

public partial class BackgroundChange : RefCounted, ICommand
{
    public Game game { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }

    public void Execute<T>(T argument)
    {
    }
}