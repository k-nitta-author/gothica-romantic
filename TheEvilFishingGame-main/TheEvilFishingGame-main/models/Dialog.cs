
using System.Collections;
using System.Collections.Generic;
using System.Net.Http.Headers;
using Godot;

namespace Models
{

    public class DialogSegment
    {
        public string Speaker;
        public string Body;
    }

    public partial class Dialog: RefCounted
    {
        public int Id;

        public Queue<DialogSegment> Segments;

        public Dialog()
        {
            Id = 0; // change this later
            Segments = new Queue<DialogSegment>();
        }

        public void AddSegment(string speaker, string body)
        {

                DialogSegment ds = new DialogSegment
                {
                    Speaker = speaker,
                    Body = body
                };

            this.Segments.Enqueue(ds);
        }


        public DialogSegment GetNextDialogSegment()
        {   
            
            if (Segments.Count != 0)
            {
                return this.Segments.Dequeue();    
            }

            else {return null;}


        }
    }
}