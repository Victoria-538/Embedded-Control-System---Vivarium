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

    internal class LightingTab : TabPage
    {
        private readonly SerialManager _serialManager;
        private readonly VivariumSettings _settings;
        private AquaGauge _lightGauge;
        private TrackBar _tbLight;
        private TextBox _txtSetpoint;
        private Label _lblMode;

        public LightingTab(SerialManager serialManager, VivariumSettings settings)
        {
            _serialManager = serialManager;
            _settings = settings;
            _serialManager.DataReceived += OnSerialDataReceived;

            Text = "Lighting Settings";

            Label lblCurrentLight = UIHelper.MakeLabel("Current Light Level", 80, 20);
            Controls.Add(lblCurrentLight);

            _lightGauge = new AquaGauge();
            _lightGauge.Location = new Point(20, 40);
            _lightGauge.Size = new Size(220, 220);
            _lightGauge.MinValue = 0;
            _lightGauge.MaxValue = 100;//in %  
            _lightGauge.Value = 0;
            _lightGauge.DialText = "Light";
            Controls.Add(_lightGauge);

            _tbLight = new TrackBar();
            _tbLight.Location = new Point(260, 20);
            _tbLight.Height = 240;
            _tbLight.Minimum = 0;
            _tbLight.Maximum = 100;
            _tbLight.TickFrequency = 10;
            _tbLight.Orientation = Orientation.Vertical;
            _tbLight.ValueChanged += OnLightChanged;
            Controls.Add(_tbLight);

            Controls.Add(UIHelper.MakeLabel("Setpoint (%)", 320, 20));

            _txtSetpoint = new TextBox();
            _txtSetpoint.Location = new Point(320, 50);
            _txtSetpoint.Width = 60;
            _txtSetpoint.ReadOnly = true;
            Controls.Add(_txtSetpoint);

            Controls.Add(UIHelper.MakeLabel("Mode:", 320, 90));
            _lblMode = UIHelper.MakeLabel( _settings.LightingMode, 380,90);
          
            Controls.Add(_lblMode);
            // initialize controls from settings
            _tbLight.Value = _settings.LightingSetpoint;
            _txtSetpoint.Text = _settings.LightingSetpoint.ToString();
            _lblMode.Text = _settings.LightingMode;

            // subscribe LAST
            _settings.SettingsChanged += OnSettingsChanged;

        }
        private void OnLightChanged(object sender, EventArgs e)
        {
            _settings.LightingMode = "Control";
            _settings.LightingSetpoint = _tbLight.Value;

            _txtSetpoint.Text = _tbLight.Value.ToString();

            if (_serialManager.IsConnected)
            {
                _serialManager.Send($"SET_LIGHT:{_tbLight.Value}");
            }
        }
        private void OnSerialDataReceived(object sender,string data)
        {
            if (data.StartsWith("LIGHT:"))
            {
                int lightValue = int.Parse(data.Substring(6));
                BeginInvoke(new Action(() => {_lightGauge.Value = lightValue;}));
            }
        }
        private void OnSettingsChanged(object sender,EventArgs e)
        {
            if (!IsHandleCreated)
                return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => OnSettingsChanged(sender, e)));
                return;
            }

            _lblMode.Text = _settings.LightingMode;
            _txtSetpoint.Text = _settings.LightingSetpoint.ToString();

            if (_tbLight.Value != _settings.LightingSetpoint)
            {
                _tbLight.Value = _settings.LightingSetpoint;
            }
        }
    }
}