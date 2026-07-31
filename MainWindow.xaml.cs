using System;
using System.Windows;
using NeuroSignal_Studio.Services;
using NeuroSignal_Studio.ViewModels;

namespace NeuroSignal_Studio
{
    public partial class MainWindow : Window
    {
        private readonly MerController _controller;
        private readonly MainViewModel _viewModel;

        public MainWindow()
        {
            InitializeComponent();

            // فقط یک Controller در کل برنامه
            _controller = new MerController();

            // همان Controller را به ViewModel بده
            _viewModel = new MainViewModel(_controller);

            DataContext = _viewModel;

            // اتصال Pipeline به SignalPlot
            SignalViewer.AttachPipeline(_controller.Pipeline);

            _controller.StatusChanged += status =>
            {
                Dispatcher.Invoke(() =>
                {
                    _viewModel.ConnectionStatus = status;
                });
            };
        }

        protected override void OnClosed(EventArgs e)
        {
            _controller.Disconnect();

            SignalViewer.Shutdown();

            base.OnClosed(e);
        }
    }
}