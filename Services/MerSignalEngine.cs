using System;

namespace NeuroSignal_Studio.Services
{
    public class MerSignalEngine
    {
        private readonly double[] _buffer;

        private int _head;

        public int BufferSize => _buffer.Length;

        public MerSignalEngine(int bufferSize = 5000)
        {
            _buffer = new double[bufferSize];

            _head = 0;
        }

        //-------------------------------------------------
        // Add Sample
        //-------------------------------------------------

        public void AddSample(double sample)
        {
            _buffer[_head] = sample;

            _head++;

            if (_head >= _buffer.Length)
                _head = 0;
        }

        //-------------------------------------------------
        // Shared Buffer
        //-------------------------------------------------

        public double[] Buffer
        {
            get
            {
                return _buffer;
            }
        }

        //-------------------------------------------------
        // Clear
        //-------------------------------------------------

        public void Clear()
        {
            Array.Clear(_buffer, 0, _buffer.Length);

            _head = 0;
        }

        //-------------------------------------------------
        // Last Sample
        //-------------------------------------------------

        public double LastSample
        {
            get
            {
                int index = _head - 1;

                if (index < 0)
                    index = _buffer.Length - 1;

                return _buffer[index];
            }
        }
    }
}