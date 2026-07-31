using System;
using System.IO.Ports;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace NeuroSignal_Studio.Services
{
    public class SerialMerService
    {
        private SerialPort? _serialPort;

        private CancellationTokenSource? _cts;

        public event Action<double>? SampleReceived;

        public event Action<string>? MessageReceived;

        public bool IsConnected =>
            _serialPort != null &&
            _serialPort.IsOpen;

        //------------------------------------------------------
        // CONNECT
        //------------------------------------------------------

        public bool Connect(string portName, int baudRate)
        {
            try
            {
                Disconnect();

                _serialPort = new SerialPort
                {
                    PortName = portName,
                    BaudRate = baudRate,
                    DataBits = 8,
                    StopBits = StopBits.One,
                    Parity = Parity.None,
                    Handshake = Handshake.None,
                    ReadTimeout = 200,
                    WriteTimeout = 200,
                    Encoding = Encoding.ASCII
                };

                _serialPort.Open();

                _serialPort.DiscardInBuffer();
                _serialPort.DiscardOutBuffer();
                try
                {
                    _serialPort.WriteLine("START");
                    Thread.Sleep(50);

                    _serialPort.WriteLine("RUN");
                    Thread.Sleep(50);
                }
                catch
                {
                }

                MessageReceived?.Invoke("COM OPENED");

                _cts = new CancellationTokenSource();

                Task.Run(() => ReadLoop(_cts.Token));

                return true;
            }
            catch (Exception ex)
            {
                MessageReceived?.Invoke(ex.Message);
                return false;
            }
        }

        //------------------------------------------------------
        // DISCONNECT
        //------------------------------------------------------

        public void Disconnect()
        {
            try
            {
                _cts?.Cancel();

                if (_serialPort != null)
                {
                    if (_serialPort.IsOpen)
                        _serialPort.Close();

                    _serialPort.Dispose();
                    _serialPort = null;
                }
            }
            catch
            {
            }
        }

        //------------------------------------------------------
        // PORTS
        //------------------------------------------------------

        public string[] GetPorts()
        {
            return SerialPort.GetPortNames();
        }

        //------------------------------------------------------
        // SEND
        //------------------------------------------------------

        public void Send(string command)
        {
            try
            {
                if (_serialPort == null)
                    return;

                if (!_serialPort.IsOpen)
                    return;

                _serialPort.Write(command + "\r\n");
            }
            catch (Exception ex)
            {
                MessageReceived?.Invoke(ex.Message);
            }
        }

        //------------------------------------------------------
        // READER
        //------------------------------------------------------

        private void ReadLoop(CancellationToken token)
        {
            byte[] buffer = new byte[4096];

            StringBuilder textBuffer = new StringBuilder();

            while (!token.IsCancellationRequested)
            {
                try
                {
                    if (_serialPort == null)
                        continue;

                    if (!_serialPort.IsOpen)
                        continue;

                    int bytes = _serialPort.Read(buffer, 0, buffer.Length);

                    if (bytes <= 0)
                        continue;

                    for (int i = 0; i < bytes; i++)
                    {
                        byte b = buffer[i];

                        
                        if ((b >= 32 && b <= 126) || b == 10 || b == 13)
                        {
                            textBuffer.Append((char)b);
                        }
                    }

                    string text = textBuffer.ToString();

                    string[] lines = text.Split(
                        new[] { "\r\n", "\n" },
                        StringSplitOptions.None);

                    // 
                    textBuffer.Clear();

                    if (!text.EndsWith("\n") && lines.Length > 0)
                    {
                        textBuffer.Append(lines[^1]);
                    }

                    int last = text.EndsWith("\n") ? lines.Length : lines.Length - 1;


                    for (int i = 0; i < last; i++)
                    {
                        string s = lines[i].Trim();

                        if (int.TryParse(s, out int sample))
                        {
                            SampleReceived?.Invoke(sample);
                        }
                    }
                }
                catch (TimeoutException)
                {
                }
                catch (Exception ex)
                {
                    MessageReceived?.Invoke(ex.Message);
                }
            }
        }
    }
}