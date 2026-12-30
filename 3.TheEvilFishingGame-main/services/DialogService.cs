using Godot;
using Models;

// TODO: Implement
public static class DialogService
{
    // implement loading dialog by character
    public static void LoadDialogByCharacter()
    {
        return;
    }


    public static Dialog GetDialogByName(string name)
    {

        Dialog d = new();

        d.AddSegment("Akira", "Hello, World!");
        d.AddSegment("Ryo", "Hello, Akira!");
        d.AddSegment("Akira", "Goodbye, Ryo!");

        GD.Print(d);


        return d;
    }

}