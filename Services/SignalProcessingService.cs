using System;

namespace NeuroSignal_Studio.Services
{
    public class SignalProcessingService
    {
        public bool BandPassEnabled { get; set; } = true;

        public bool NotchEnabled { get; set; } = true;

        public bool HighPassEnabled { get; set; }

        public bool LowPassEnabled { get; set; }

        public double HighPassFrequency { get; set; } = 300;

        public double LowPassFrequency { get; set; } = 5000;

        public double NotchFrequency { get; set; } = 50;

        public double Gain { get; set; } = 5000;

        public double Threshold { get; set; } = 50;

        public double ProcessSample(double sample)
        {
            sample *= Gain / 5000.0;

            return sample;
        }
    }
}