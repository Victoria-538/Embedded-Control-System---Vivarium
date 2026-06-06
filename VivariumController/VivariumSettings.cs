using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VivariumController
{
    public class VivariumSettings
    {
        private int _temperatureSetpoint = 25;
        private int _humiditySetpoint = 50;
        private int _lightingSetpoint = 50;
        private string _temperatureMode = "Off";
        private string _humidityMode = "Off";
        private string _lightingMode = "Off";
        public event EventHandler SettingsChanged;  
        public int TemperatureSetpoint
        {
            get { return _temperatureSetpoint; }
            set
            {
                if (_temperatureSetpoint != value)
                {
                    _temperatureSetpoint = value;
                    SettingsChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }
        public int HumiditySetpoint
        {
            get { return _humiditySetpoint; }
            set
            {
                if (_humiditySetpoint != value)
                {
                    _humiditySetpoint = value;
                    SettingsChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        public int LightingSetpoint
        {
            get { return _lightingSetpoint; }
            set
            {
                if (_lightingSetpoint!= value)
                {
                    _lightingSetpoint = value;
                    SettingsChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        public string TemperatureMode
        {
            get { return _temperatureMode; }
            set
            {
                if (_temperatureMode != value)
                {
                    _temperatureMode = value;
                    SettingsChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }
        public string HumidityMode
        {
            get { return _humidityMode; }
            set
            {
                if (_humidityMode != value)
                {
                    _humidityMode = value;
                    SettingsChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }
        public string LightingMode
        {
            get { return _lightingMode; }
            set
            {
                if (_lightingMode != value)
                {
                    _lightingMode = value;
                    SettingsChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }
    }
}
