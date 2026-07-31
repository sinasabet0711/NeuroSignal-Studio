using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NeuroSignal_Studio.Services;

namespace NeuroSignal_Studio.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly MerController _controller;

        public MerController Controller => _controller;

        public MainViewModel(MerController controller)
        {
            _controller = controller;
        }

        //==================================
        // Patient
        //==================================

        [ObservableProperty]
        private string patientName = "";

        [ObservableProperty]
        private double depth = 0;

        [ObservableProperty]
        private int channel = 1;

        //==================================
        // Connection
        //==================================

        [ObservableProperty]
        private bool isConnected;

        [ObservableProperty]
        private bool isRecording;

        [ObservableProperty]
        private string connectionStatus = "Disconnected";

        //==================================
        // Electrical
        //==================================

        [ObservableProperty]
        private double impedance;

        [ObservableProperty]
        private double voltage;

        [ObservableProperty]
        private double current;

        //==================================
        // Timer
        //==================================

        [ObservableProperty]
        private int timerSeconds;

        //==================================
        // AI
        //==================================

        [ObservableProperty]
        private string aiStatus = "Idle";

        //==================================
        // Simulation
        //==================================

        [ObservableProperty]
        private SimulationMode simulationMode = SimulationMode.MerNoise;

        [ObservableProperty]
        private double amplitude = 120;

        [ObservableProperty]
        private double noise = 20;

        [ObservableProperty]
        private double frequency = 25;

        [ObservableProperty]
        private double spikeRate = 20;

        [ObservableProperty]
        private bool simulationRunning;

        //==================================
        // Audio
        //==================================

        [ObservableProperty]
        private bool audioEnabled = true;

        [ObservableProperty]
        private double volume = 70;

        //==================================
        // DBS
        //==================================

        [ObservableProperty]
        private double stimulationVoltage = 2.5;

        [ObservableProperty]
        private double stimulationCurrent = 1.2;

        [ObservableProperty]
        private int stimulationFrequency = 130;

        [ObservableProperty]
        private int pulseWidth = 60;

        [ObservableProperty]
        private int stimulationDuration = 10;

        [ObservableProperty]
        private string stimulationMode = "OFF";

        [ObservableProperty]
        private bool stimulationRunning;

        //==================================
        // Live Status
        //==================================

        [ObservableProperty]
        private int packetsReceived;

        [ObservableProperty]
        private int packetsLost;

        [ObservableProperty]
        private int sampleRate = 30000;

        [ObservableProperty]
        private double cpuUsage;

        [ObservableProperty]
        private int fps = 60;

        [ObservableProperty]
        private string firmwareVersion = "1.0";

        [ObservableProperty]
        private string portName = "COM3";

        //==================================
        // Commands
        //==================================

        [RelayCommand]
        private void Connect()
        {
            if (_controller.Connect(PortName))
            {
                IsConnected = true;
                ConnectionStatus = "Connected";
            }
        }

        [RelayCommand]
        private void Disconnect()
        {
            _controller.Disconnect();

            IsConnected = false;

            ConnectionStatus = "Disconnected";
        }
    }
}