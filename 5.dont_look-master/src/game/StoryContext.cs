using System.Collections.Generic;
using Godot;

public partial class StoryContext : Node, IContext
{
    Dictionary<string, ICommand> CommandDict = CreateDict();

    TextBoxManager textBoxManager = TextBoxManager.Create();
    OptionManager optionManager = OptionManager.Create();
    BackgroundManager backgroundManager = BackgroundManager.Create();


    float AutoTime {get; set;}


    static Dictionary<string, ICommand> CreateDict()
    {
        var newDict = new Dictionary<string, ICommand>();

        return newDict;
    }

    public void ParseScript(string scriptText)
    {
        string[] body = scriptText.Split();

        foreach (string line in body)
        {
            ParseLine(line);
        }
    }

    public override void _UnhandledInput(InputEvent @event)
    {
    }


    public void ParseLine(string line)
    {
        
    }

    public void ShowCharacter()
    {
        
    }

    public void BackgroundAdd()
    {
        
    }

    void TurnPage()
    {
        
    }

    void Skip()
    {
        
    }

    public IContext Prioritize()
    {
        return this;
    }

    public IContext Deprioritize()
    {
        return this;
    }

}
