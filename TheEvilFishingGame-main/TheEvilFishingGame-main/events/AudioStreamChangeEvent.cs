using System.Data.Common;
using Godot;


namespace Event{

    public partial class AudioStreamChangeEvent : RefCounted, IEvent
    {
        public int EventId { get ; set; }

        public AudioStream audioStream {get; set;}

        public AudioStreamChangeEvent(AudioStream _audioStream)
        {
            this.audioStream = _audioStream;
        }
    }
}