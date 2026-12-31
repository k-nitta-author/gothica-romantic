using Godot;
using System;

public partial class OptionManager : Control
{

    public static OptionManager Create()
    {
        String UID = "uid://ds224n0q5p6pi";
        return GD.Load<PackedScene>(UID).Instantiate<OptionManager>();
    } 

    void LogDisplay()
    {
        
    }

    void QuickSave()
    {
        
    }

    void QuickLoad()
    {
        
    }


    void Settings()
    {
        
    }

    void Menu()
    {
        
    }

}
