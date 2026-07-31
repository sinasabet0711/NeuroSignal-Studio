using System;

namespace NeuroSignal_Studio.Services
{
    public class MerPipeline
    {
        public event Action<double>? PlotSample;

        public event Action<double>? AudioSample;

        public event Action<double>? RecordSample;

        public event Action<double>? FftSample;

        public event Action<double>? AiSample;

        public void Push(double sample)
        {
            PlotSample?.Invoke(sample);

            AudioSample?.Invoke(sample);

            RecordSample?.Invoke(sample);

            FftSample?.Invoke(sample);

            AiSample?.Invoke(sample);
        }
    }
}