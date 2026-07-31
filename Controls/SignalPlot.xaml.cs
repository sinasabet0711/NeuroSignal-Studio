using ScottPlot;
using System;
using System.Windows.Controls;
using System.Windows.Threading;
using NeuroSignal_Studio.Services;

namespace NeuroSignal_Studio.Controls
{
    public partial class SignalPlot : UserControl
    {
        private readonly MerSignalEngine _engine = new();

        private readonly AudioService _audio = new();

        private readonly RecordingService _recording = new();

        private readonly DispatcherTimer _refreshTimer = new();

        private MerPipeline? _pipeline;

        public SignalPlot()
        {
            InitializeComponent();

            InitializePlot();

            _refreshTimer.Interval = TimeSpan.FromMilliseconds(20);

            _refreshTimer.Tick += RefreshTimer_Tick;

            _refreshTimer.Start();
        }

        //----------------------------------------------------
        // Plot
        //----------------------------------------------------

        private void InitializePlot()
        {
            MerPlot.Plot.Clear();

            MerPlot.Plot.Add.Signal(_engine.Buffer);

            MerPlot.Plot.Title("Microelectrode Recording");

            MerPlot.Plot.XLabel("Samples");

            MerPlot.Plot.YLabel("uV");

            MerPlot.Refresh();
        }

        //----------------------------------------------------
        // Pipeline
        //----------------------------------------------------

        public void AttachPipeline(MerPipeline pipeline)
        {
            if (_pipeline != null)
            {
                _pipeline.PlotSample -= OnPlotSample;
                _pipeline.AudioSample -= OnAudioSample;
                _pipeline.RecordSample -= OnRecordSample;
            }

            _pipeline = pipeline;

            _pipeline.PlotSample += OnPlotSample;
            _pipeline.AudioSample += OnAudioSample;
            _pipeline.RecordSample += OnRecordSample;
        }

        //----------------------------------------------------
        // Plot Sample
        //----------------------------------------------------

        private void OnPlotSample(double sample)
        {
            Dispatcher.Invoke(() =>
            {
                _engine.AddSample(sample);
            });
        }

        //----------------------------------------------------
        // Audio Sample
        //----------------------------------------------------

        private void OnAudioSample(double sample)
        {
            _audio.PlaySample(sample);
        }

        //----------------------------------------------------
        // Record Sample
        //----------------------------------------------------

        private void OnRecordSample(double sample)
        {
            _recording.Record(sample);
        }

        //----------------------------------------------------
        // Refresh
        //----------------------------------------------------

        private void RefreshTimer_Tick(object? sender, EventArgs e)
        {
            MerPlot.Refresh();
        }

        //----------------------------------------------------
        // Recording
        //----------------------------------------------------

        public void StartRecording(string path)
        {
            _recording.Start(path);
        }

        public void StopRecording()
        {
            _recording.Stop();
        }

        //----------------------------------------------------
        // Audio
        //----------------------------------------------------

        public void EnableAudio(bool enable)
        {
            _audio.Enabled = enable;
        }

        public void SetVolume(float volume)
        {
            _audio.Volume = volume;
        }

        //----------------------------------------------------
        // Close
        //----------------------------------------------------

        public void Shutdown()
        {
            _refreshTimer.Stop();

            _audio.Stop();

            _recording.Stop();

            if (_pipeline != null)
            {
                _pipeline.PlotSample -= OnPlotSample;
                _pipeline.AudioSample -= OnAudioSample;
                _pipeline.RecordSample -= OnRecordSample;
            }
        }
    }
}