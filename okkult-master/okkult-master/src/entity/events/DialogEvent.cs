using Godot;

namespace Okkult.Event
{
    public class DialogEvent : IEvent
    {
        public string Speaker { get; set; }
        public string Text { get; set; }
        public string Name { get; set; }
        public Vector2 Position { get; set; }


        // Constructor for DialogEvent with name, speaker, text, and position
        public DialogEvent(string name, string speaker, string text, Vector2 position)
        {
            Name = name;
            Speaker = speaker;
            Text = text;
            Position = position;
        }

        // Constructor for DialogEvent with speaker and text
        public DialogEvent(string name, string speaker, string text)
        {
            Name = name;
            Speaker = speaker;
            Text = text;
        }

        // Constructor for DialogEvent with only text
        public DialogEvent(string name, string text)
        {
            Name = name;
            Text = text;
        }
    }
}