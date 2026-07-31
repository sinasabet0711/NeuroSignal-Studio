using System;

namespace NeuroSignal_Studio.Services
{
    public class MerController
    {
        private readonly SerialMerService _serial;

        private readonly MerPipeline _pipeline;

        public MerPipeline Pipeline => _pipeline;

        public bool Connected => _serial.IsConnected;

        public event Action<string>? StatusChanged;

        public MerController()
        {
            _serial = new SerialMerService();

            _pipeline = new MerPipeline();

            _serial.SampleReceived += sample =>
            {
                _pipeline.Push(sample);
            };

            _serial.MessageReceived += message =>
            {
                StatusChanged?.Invoke(message);
            };
        }

        //------------------------------------
        // Connection
        //------------------------------------

        public bool Connect(string port, int baudRate = 921600)
        {
            bool ok = _serial.Connect(port, baudRate);

            if (ok)
                StatusChanged?.Invoke("Connected");

            else
                StatusChanged?.Invoke("Connection Failed");

            return ok;
        }

        public void Disconnect()
        {
            _serial.Disconnect();

            StatusChanged?.Invoke("Disconnected");
        }

        //------------------------------------
        // COM Ports
        //------------------------------------

        public string[] GetPorts()
        {
            return _serial.GetPorts();
        }

        //------------------------------------
        // Send Command
        //------------------------------------

        public void Send(string command)
        {
            _serial.Send(command);
        }

        //------------------------------------
        // DBS Commands
        //------------------------------------

        public void StartStim()
        {
            Send("STIM ON");
        }

        public void StopStim()
        {
            Send("STIM OFF");
        }

        public void SetVoltage(double value)
        {
            Send($"VOLT {value:F2}");
        }

        public void SetCurrent(double value)
        {
            Send($"CURR {value:F2}");
        }

        public void SetFrequency(int value)
        {
            Send($"FREQ {value}");
        }

        public void SetPulseWidth(int value)
        {
            Send($"PW {value}");
        }

        //------------------------------------
        // Simulation
        //------------------------------------

        public void StartSimulation()
        {
            Send("SIM ON");
        }

        public void StopSimulation()
        {
            Send("SIM OFF");
        }
    }
}