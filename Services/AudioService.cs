using System;
using NAudio.Wave;

namespace NeuroSignal_Studio.Services
{
    public class AudioService
    {
        private readonly WaveOutEvent _output;

        private readonly BufferedWaveProvider _provider;

        public bool Enabled { get; set; } = true;

        public float Volume
        {
            get => _output.Volume;
            set => _output.Volume = value;
        }

        public AudioService()
        {
            WaveFormat format = new WaveFormat(44100, 16, 1);

            _provider = new BufferedWaveProvider(format);

            _provider.BufferDuration = TimeSpan.FromMilliseconds(80);

            _provider.DiscardOnBufferOverflow = true;

            _output = new WaveOutEvent();

            _output.DesiredLatency = 40;

            _output.Init(_provider);

            _output.Volume = 0.7f;

            _output.Play();
        }

        public void PlaySample(double sample)
        {
            if (!Enabled)
                return;

            sample *= 10;

            if (sample > 3000)
                sample = 3000;

            if (sample < -3000)
                sample = -3000;

            short pcm = (short)sample;

            byte[] bytes = BitConverter.GetBytes(pcm);

            _provider.AddSamples(bytes, 0, bytes.Length);
        }

        public void Stop()
        {
            _output.Stop();
        }
    }
}