using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VivariumController.Controls;
using VivariumController.Helper;

namespace VivariumController.Tabs
{
    internal class HumidityTab : TabPage
    {
        private readonly SerialManager _serialManager;
        private readonly VivariumSettings _settings;
        private SevenSegment _humTens;
        private SevenSegment _humOnes;
        private TrackBar _tbHum;
        private TextBox _txtSetpoint;
        private Label _lblMode;

        public HumidityTab(SerialManager serialManager, VivariumSettings settings)
        {
            _serialManager = serialManager;
            _settings = settings;
             _serialManager.DataReceived += OnSerialDataReceived;

            Text = "Humidity Settings";

            Label lblCurrentHum = UIHelper.MakeLabel("Current Humidity Level", 80, 20);
            Controls.Add(lblCurrentHum);

            _humTens = new SevenSegment();
            _humTens.Location = new Point(20, 40);
            _humTens.Size = new Size(80, 160);

            _humOnes = new SevenSegment();
            _humOnes.Location = new Point(105, 40);
            _humOnes.Size = new Size(80, 160);

            Controls.Add(_humTens);
            Controls.Add(_humOnes);
            UpdateHumidityDisplay(0);

            _tbHum = new TrackBar();
            _tbHum.Location = new Point(260, 20);
            _tbHum.Height = 240;
            _tbHum.Minimum = 0;
            _tbHum.Maximum = 100;
            _tbHum.TickFrequency = 10;
            _tbHum.Orientation = Orientation.Vertical;
            _tbHum.ValueChanged += OnHumChanged;
            Controls.Add(_tbHum);

            Controls.Add(UIHelper.MakeLabel("Setpoint (%)", 320, 20));

            _txtSetpoint = new TextBox();
            _txtSetpoint.Location = new Point(320, 50);
            _txtSetpoint.Width = 60;
            _txtSetpoint.ReadOnly = true;
            _tbHum.Value = _settings.HumiditySetpoint;
            _txtSetpoint.Text = _settings.HumiditySetpoint.ToString();
            Controls.Add(_txtSetpoint);

            Controls.Add(UIHelper.MakeLabel("Mode:", 320, 90));
            _lblMode = UIHelper.MakeLabel(_settings.HumidityMode, 380, 90);
            _settings.SettingsChanged += OnSettingsChanged;
            Controls.Add(_lblMode);
        }

        private void OnSerialDataReceived(object sender, string data)
        {
            if (data.StartsWith("HUM:"))
            {
                int humValue = int.Parse(data.Substring(4));
                BeginInvoke(new Action(() => { UpdateHumidityDisplay(humValue); }));
            }
        }

        private void OnHumChanged(object sender, EventArgs e)
        {
            _settings.HumidityMode = "Control";
            _settings.HumiditySetpoint = _tbHum.Value;

            _txtSetpoint.Text = _tbHum.Value.ToString();

            if (_serialManager.IsConnected)
            {
                _serialManager.Send($"SET_HUM:{_tbHum.Value}");
            }
        }
     
        private void OnSettingsChanged(object sender, EventArgs e)
        {
            BeginInvoke(new Action(() =>
            {
                _lblMode.Text = _settings.HumidityMode;
                _txtSetpoint.Text = _settings.HumiditySetpoint.ToString();

                if (_tbHum.Value != _settings.HumiditySetpoint)
                {
                    _tbHum.Value = _settings.HumiditySetpoint;
                }
            }));
        }
        private void UpdateHumidityDisplay(int humidity)
        {
            humidity = Math.Max(0, Math.Min(99, humidity));

            string text = humidity.ToString("D2");

            _humTens.Value = text[0].ToString();
            _humOnes.Value = text[1].ToString();
        }


    }
}

