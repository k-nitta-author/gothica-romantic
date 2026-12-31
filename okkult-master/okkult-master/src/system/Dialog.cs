using Godot;


namespace Okkult.System
{
    public class Dialog
    {

        public static void Read(string fileName)
        {
            FileAccess file = FileAccess.Open("res://assets/dialog" + fileName + ".json", FileAccess.ModeFlags.Read);

            if (file == null)
            {
                GD.Print("Couldn't open dialog file");
            }

            // read the file
            string text = file.GetAsText();

            // parse the json
            Json json = new Json();
            json.Parse(text);

            GD.Print(json);
        }


        // the constructor

        public Dialog() { }

        // get the next item in the dialog tree
        public string Next(int index = 1)
        {
            return "";
        }

        public string Previous(int index = 1)
        {
            return "";
        }
    }
}