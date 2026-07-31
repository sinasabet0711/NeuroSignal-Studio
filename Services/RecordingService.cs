using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace NeuroSignal_Studio.Services
{
    public class RecordingService
    {
        private StreamWriter? _writer;

        private readonly object _lock = new();

        public bool IsRecording { get; private set; }

        public string CurrentFile { get; private set; } = "";

        //=========================================
        // Start Recording
        //=========================================

        public void Start(string fileName)
        {
            Stop();

            Directory.CreateDirectory(
                Path.GetDirectoryName(fileName) ?? ".");

            _writer = new StreamWriter(
                fileName,
                false,
                Encoding.UTF8,
                65536);

            _writer.WriteLine("Timestamp,Sample");

            CurrentFile = fileName;

            IsRecording = true;
        }

        //=========================================
        // Record Sample
        //=========================================

        public void Record(double sample)
        {
            if (!IsRecording)
                return;

            lock (_lock)
            {
                _writer?.WriteLine(
                    $"{DateTime.Now:HH:mm:ss.fff}," +
                    sample.ToString(CultureInfo.InvariantCulture));
            }
        }

        //=========================================
        // Flush
        //=========================================

        public void Flush()
        {
            lock (_lock)
            {
                _writer?.Flush();
            }
        }

        //=========================================
        // Stop
        //=========================================

        public void Stop()
        {
            lock (_lock)
            {
                if (!IsRecording)
                    return;

                IsRecording = false;

                _writer?.Flush();

                _writer?.Close();

                _writer?.Dispose();

                _writer = null;
            }
        }
    }
}