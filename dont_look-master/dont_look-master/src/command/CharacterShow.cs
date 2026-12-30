using Godot;

public partial class CharacterShow : RefCounted, ICommand
{
    public Game game { get; set; }

    public void Execute<T>(T argument)
    {
    }
}