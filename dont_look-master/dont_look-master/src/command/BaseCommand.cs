using System;
using Godot;

public partial class BaseCommand : RefCounted, ICommand
{
    public Game game { get; set; }

    public void Setup(Game game)
    {
        this.game = game;
    }

    public void Execute<T>(T argument)
    {
    }
}