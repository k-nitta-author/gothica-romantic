using Godot;

public partial class Game : Node2D
{
    Stage stage;

    [Export]
    PackedScene StageScene;

    public override void _Ready()
    {
        base._Ready();
    }

    void StartStage()
    {

    }

    Stage ResetStage()
    {
        stage = LoadStage();
        return stage;
    }

    void UnloadStage()
    {
        stage = null;
    }

    // load a new stage
    Stage LoadStage()
    {
        return StageScene.Instantiate<Stage>();
    }

}
