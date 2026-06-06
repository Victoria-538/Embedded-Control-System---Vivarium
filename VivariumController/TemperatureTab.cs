using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VivariumController.Helper;

namespace VivariumController.Tabs
{
    
    internal class TemperatureTab :TabPage
    {
        private readonly SerialManager _serialManager;
        private readonly VivariumSettings _settings;
        private Button _btnSet;
        private RadioButton _rbOff;
        private RadioButton _rbControl;
        private RadioButton _rbPI;
        private NumericUpDown _numTemp;
       

        public TemperatureTab(SerialManager serialManager, VivariumSettings settings)
        {
            _serialManager = serialManager;
            _settings = settings;
            Text = "Temperature Settings";

            Label lblCurrentTemp = UIHelper.MakeLabel($"Current Temperature + GET TEMP", 20, 20);
            
            Controls.Add(lblCurrentTemp);

            Label lblSetTemp = UIHelper.MakeLabel("Set Temperature", 20, 50);
            Controls.Add(lblSetTemp);

            _numTemp = new NumericUpDown();
            _numTemp.Location = new System.Drawing.Point(130, 50);
            _numTemp.Minimum = 10;
            _numTemp.Maximum = 40;
            _numTemp.Value = _settings.TemperatureSetpoint;
            Controls.Add(_numTemp);

            _btnSet = new Button();
            _btnSet.Text = "Set";
            _btnSet.Location = new System.Drawing.Point(130, 80);
            _btnSet.Enabled = false;
            _btnSet.Click += OnSetClicked;
            Controls.Add(_btnSet);

            GroupBox tempControl = new GroupBox();
            tempControl.Text = "Control Mode";
            tempControl.Location = new Point(280, 10);
            tempControl.Size = new Size(180, 110);

            //radio buttons for states
            _rbOff = new RadioButton();
            _rbOff.Text = "Off";
            _rbOff.Location = new Point(10, 25);
            _rbOff.Checked = true;
            _rbOff.CheckedChanged += OnModeChanged;

            _rbControl = new RadioButton();
            _rbControl.Text = "Regular Controller";
            _rbControl.Location = new Point(10, 50);
            _rbControl.CheckedChanged += OnModeChanged;

            _rbPI = new RadioButton();
            _rbPI.Text = "PI Controller";
            _rbPI.Location = new Point(10, 75);
            _rbPI.CheckedChanged += OnModeChanged;

            tempControl.Controls.Add(_rbOff);
            tempControl.Controls.Add(_rbControl);
            tempControl.Controls.Add(_rbPI);
            Controls.Add(tempControl);
            
        }

        private void OnSetClicked(object sender, EventArgs e)//*******************check 
        {
            //send new temp setpoint to MCU
            _settings.TemperatureSetpoint = (int)_numTemp.Value;
            if (_serialManager.IsConnected)
            {
                _serialManager.Send($"SET_TEMP:{_settings.TemperatureSetpoint}");
            }
            MessageBox.Show(
                $"Temperature set to {_settings.TemperatureSetpoint} °C",
                "Temperature",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void OnModeChanged(object sender, EventArgs e)
        {
            _btnSet.Enabled = _rbControl.Checked || _rbPI.Checked;
            _numTemp.Enabled = _rbControl.Checked || _rbPI.Checked;

            if (_rbOff.Checked)
                _settings.TemperatureMode = "Off";
            else if (_rbControl.Checked)
                _settings.TemperatureMode = "Control";
            else if (_rbPI.Checked)
                _settings.TemperatureMode = "PI";
        }

        //add PI mode ************************************************
    }
}
