using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace VivariumController
{
    public class SerialManager
    {
        private SerialPort _serialPort;
        public bool IsConnected
        {
            get { return _serialPort != null && _serialPort.IsOpen; }
        }

        public event EventHandler<string> DataReceived;
        public bool Connect(string portName, int baud, Parity parity, int dataBits, StopBits stopBits, Handshake handshake)
        {
            if (IsConnected)
            {
                return true;
            }
            try
            {
                _serialPort = new SerialPort(portName, baud, parity, dataBits, stopBits);
                _serialPort.Handshake = handshake;
                _serialPort.ReadTimeout = 600;
                _serialPort.WriteTimeout = 600;
                _serialPort.NewLine = "\n";

                _serialPort.Open();
                _serialPort.DiscardInBuffer();
                _serialPort.DiscardOutBuffer();

                _serialPort.WriteLine("HELLO");

                string echo = _serialPort.ReadLine();

                if (echo != "HELLO")
                {
                    _serialPort.Close();
                    return false;
                }

                _serialPort.DataReceived += OnDataReceived;

                return true;
            }
            catch
            {
                _serialPort.Close();
                _serialPort.Dispose();
                _serialPort = null;
                return false;
               
            }
        }
        public void Send(string text)
        {
            if (IsConnected)
            { _serialPort.WriteLine(text); }
        }

        private void OnDataReceived(object sender,SerialDataReceivedEventArgs e)
        {
            try
            {
                string data = _serialPort.ReadLine();
                if (DataReceived != null)
                {
                    DataReceived(this, data);
                }
            } 
            catch { }
        }
        public void Disconnect()
        {
            if (_serialPort != null && _serialPort.IsOpen)
            {
                _serialPort.Close();
            }
            _serialPort.Dispose();
            _serialPort = null;
        }
    }
}


