namespace NeuroSignal_Studio.Models
{
    public class Patient
    {
        public string Name { get; set; } = "";

        public string ID { get; set; } = "";

        public string Surgeon { get; set; } = "";

        public double TargetDepth { get; set; }
    }
}