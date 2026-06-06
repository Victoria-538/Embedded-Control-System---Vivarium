using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VivariumController.Helper;
using VivariumController.Controls;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace VivariumController.Tabs 
{ 
    internal class SetupTab : TabPage

    {
        //COM port options
        private readonly GroupBox _gbCom = new GroupBox();
        private readonly ComboBox _cbPorts = new ComboBox();
        private readonly ComboBox _cbBaud = new ComboBox();
        private readonly ComboBox _cbDataBits = new ComboBox();
        private readonly ComboBox _cbParity = new ComboBox();
        private readonly ComboBox _cbStopBits = new ComboBox();
        private readonly ComboBox _cbHandshake = new ComboBox();
        private readonly Button _btnOpenClose = new Button(); //if connected, text will switch to disconnect
        private readonly Label _lblComStatus = new Label();
        private readonly LedBulb _ledConnection = new LedBulb();
        private readonly SerialManager _serialManager;
        public SetupTab(SerialManager serialManager)
        {
            _serialManager = serialManager;
           
            Text = "Connection Setup";

            int xLabel = 20;
            int xCtrl = 100;
            int y = 30;
            int dy = 34;
            int w = 160;

            Controls.Add(UIHelper.MakeLabel("Port:", xLabel, y));
            UIHelper.SetupCombo(_cbPorts, xCtrl, y, w);
            Controls.Add(_cbPorts);
            y += dy;

            Controls.Add(UIHelper.MakeLabel("Baud:", xLabel, y));
            UIHelper.SetupCombo(_cbBaud, xCtrl, y, w);
            Controls.Add(_cbBaud);
            y += dy;

            Controls.Add(UIHelper.MakeLabel("Data bits:", xLabel, y));
            UIHelper.SetupCombo(_cbDataBits, xCtrl, y, w);
            Controls.Add(_cbDataBits);
            y += dy;

            Controls.Add(UIHelper.MakeLabel("Parity:", xLabel, y));
            UIHelper.SetupCombo(_cbParity, xCtrl, y, w);
            Controls.Add(_cbParity);
            y += dy;

            Controls.Add(UIHelper.MakeLabel("Stop bits:", xLabel, y));
            UIHelper.SetupCombo(_cbStopBits, xCtrl, y, w);
            Controls.Add(_cbStopBits);
            y += dy;

            Controls.Add(UIHelper.MakeLabel("Handshake:", xLabel, y));
            UIHelper.SetupCombo(_cbHandshake, xCtrl, y, w);
            Controls.Add(_cbHandshake);
            y += dy + 8;

            PopulateSerialSettingsCombos();

            _btnOpenClose.Text = "Connect";
            _btnOpenClose.Location = new Point(xCtrl, y);
            _btnOpenClose.Width = 140;
            _btnOpenClose.Click += OnOpenCloseClicked; //function what happens when button is pressed
            Controls.Add(_btnOpenClose);

            _lblComStatus.AutoSize = true;
            _lblComStatus.Location = new Point(xLabel, y + 30);
            _lblComStatus.ForeColor = Color.DarkGreen;
            _lblComStatus.Text = "Status: Closed";
            Controls.Add(_lblComStatus);

            _ledConnection.Size = new Size(40, 40);
            _ledConnection.Location = new Point(350, 50);
            _ledConnection.Color = Color.Red;
            _ledConnection.On = true;
            Controls.Add(_ledConnection);
            Controls.Add(UIHelper.MakeLabel("Connection Status", 325, 110));
        }

        private void PopulateSerialSettingsCombos()
        {

            _cbPorts.Items.Clear();
            string[] ports = SerialPort.GetPortNames()
               .OrderBy(p => p) // To sort the list by latest COM use .OrderByDescending(p => p) instead.
               .ToArray();
            if (ports.Length > 0)
            {
                _cbPorts.Items.AddRange(ports);
                _cbPorts.SelectedIndex = 0;
            }
            else
            {
                _cbPorts.Items.Add("No COM Ports Found");
                _cbPorts.SelectedIndex = 0;
            }

            _cbBaud.Items.AddRange(new object[]
            {
                "9600", "19200", "38400", "57600", "115200"
            });
            _cbBaud.SelectedItem = "9600";

            _cbDataBits.Items.AddRange(new object[] { "7", "8" });
            _cbDataBits.SelectedItem = "8";

            _cbParity.Items.AddRange(new object[]
            {
                "None", "Odd", "Even", "Mark", "Space"
            });
            _cbParity.SelectedItem = "None";

            _cbStopBits.Items.AddRange(new object[]
            {
                "One", "Two", "OnePointFive", "None"
            });
            _cbStopBits.SelectedItem = "One";

            _cbHandshake.Items.AddRange(new object[]
            {
                "None", "XOnXOff", "RequestToSend", "RequestToSendXOnXOff"
            });
            _cbHandshake.SelectedItem = "None";


        }
        private void OnOpenCloseClicked(object sender, EventArgs e)
        {
            //disconnect if open
            if (_serialManager.IsConnected)
            {
                _serialManager.Disconnect();
                _btnOpenClose.Text = "Connect";
                _lblComStatus.Text = "Status: Closed";
                _lblComStatus.ForeColor = Color.DarkRed;
                _ledConnection.Color = Color.Red;
                return;
            }

            if (_cbPorts.SelectedItem == null)
            {
                MessageBox.Show(
                    "Please select a COM port.",
                    "COM Port",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            string portName = _cbPorts.SelectedItem.ToString();
            int baud = 9600;
            int dataBits = 8;
            Parity parity = Parity.None;
            StopBits stopBits = StopBits.One;
            Handshake handshake = Handshake.None;

            try
            {
                if (_cbBaud.SelectedItem != null) baud = int.Parse(_cbBaud.SelectedItem.ToString());
                if (_cbDataBits.SelectedItem != null) dataBits = int.Parse(_cbDataBits.SelectedItem.ToString());
                if (_cbParity.SelectedItem != null) parity = (Parity)Enum.Parse(typeof(Parity), _cbParity.SelectedItem.ToString());
                if (_cbStopBits.SelectedItem != null) stopBits = (StopBits)Enum.Parse(typeof(StopBits), _cbStopBits.SelectedItem.ToString());
                if (_cbHandshake.SelectedItem != null) handshake = (Handshake)Enum.Parse(typeof(Handshake), _cbHandshake.SelectedItem.ToString());
            }
            catch
            {
                // Fall back to safe defaults on parse errors.
                baud = 9600;
                dataBits = 8;
                parity = Parity.None;
                stopBits = StopBits.One;
                handshake = Handshake.None;
            }

            bool success =_serialManager.Connect(portName,baud,parity,dataBits,stopBits,handshake);
            if (success)
            {
                _btnOpenClose.Text = "Disconnect";
                _lblComStatus.Text = $"Status: Open ({portName})";
                _lblComStatus.ForeColor = Color.DarkGreen;
                _ledConnection.Color = Color.LimeGreen;
            }
            else
            {
                _lblComStatus.Text = "Status: Connection Failed";
                _lblComStatus.ForeColor = Color.DarkRed;
                _ledConnection.Color = Color.Red;
            }
        }        
    }
}

