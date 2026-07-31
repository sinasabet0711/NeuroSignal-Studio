using System;

namespace NeuroSignal_Studio.Services
{
    public enum SimulationMode
    {
        None,
        MerNoise,
        SpikeTrain,
        STN,
        GPi,
        WhiteNoise,
        PinkNoise,
        SineWave
    }

    public class SimulationService
    {
        private readonly Random rand = new();

        public SimulationMode Mode { get; set; } = SimulationMode.MerNoise;

        public double Amplitude { get; set; } = 120;

        public double NoiseLevel { get; set; } = 20;

        public double Frequency { get; set; } = 25;

        private double phase = 0;

        public double GetNextSample()
        {
            phase += 0.02;

            switch (Mode)
            {
                case SimulationMode.SineWave:

                    return
                        Amplitude *
                        Math.Sin(phase * Frequency);

                case SimulationMode.WhiteNoise:

                    return
                        (rand.NextDouble() - 0.5) *
                        Amplitude;

                case SimulationMode.MerNoise:

                    return
                        Amplitude *
                        Math.Sin(phase * 12)
                        +
                        (rand.NextDouble() - 0.5) *
                        NoiseLevel;

                case SimulationMode.SpikeTrain:

                    if (rand.NextDouble() < 0.02)
                        return Amplitude;

                    return
                        (rand.NextDouble() - 0.5) *
                        NoiseLevel;

                case SimulationMode.STN:

                    if (rand.NextDouble() < 0.05)
                        return Amplitude + rand.NextDouble() * 80;

                    return
                        Math.Sin(phase * 20) * 30 +
                        (rand.NextDouble() - 0.5) * NoiseLevel;

                case SimulationMode.GPi:

                    if (rand.NextDouble() < 0.015)
                        return Amplitude * 0.8;

                    return
                        Math.Sin(phase * 8) * 20 +
                        (rand.NextDouble() - 0.5) * NoiseLevel;

                default:
                    return 0;
            }
        }
    }
}