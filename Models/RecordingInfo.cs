using System;

namespace NeuroSignal_Studio.Models
{
    public class RecordingInfo
    {
        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public double Duration { get; set; }

        public string FileName { get; set; } = "";
    }
}