using CommunityToolkit.Mvvm.ComponentModel;

namespace NeuroSignal_Studio.Services
{
    public partial class DBSService : ObservableObject
    {
        [ObservableProperty]
        private bool stimulationEnabled = false;

        [ObservableProperty]
        private bool voltageMode = true;

        [ObservableProperty]
        private double amplitude = 2.50;

        [ObservableProperty]
        private double current = 1.00;

        [ObservableProperty]
        private int frequency = 130;

        [ObservableProperty]
        private int pulseWidth = 60;

        [ObservableProperty]
        private double duration = 5.0;

        [ObservableProperty]
        private double rampUp = 0.5;

        [ObservableProperty]
        private double rampDown = 0.5;

        [ObservableProperty]
        private string waveform = "Biphasic";

        [ObservableProperty]
        private string cathode = "MER";

        [ObservableProperty]
        private string anode = "GROUND";

        [ObservableProperty]
        private double impedance = 0;

        [ObservableProperty]
        private string impedanceStatus = "Unknown";
    }
}