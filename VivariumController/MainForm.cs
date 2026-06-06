using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VivariumController.Tabs;

namespace VivariumController
{
    public class MainForm : Form
    {
        private TabControl tabControl;
        private SerialManager _serialManager;
        private readonly VivariumSettings _settings;
        public MainForm()
        {
            _serialManager = new SerialManager();
            _settings = new VivariumSettings();
            InitializeUI();
        }

        private void InitializeUI()
        {
            Text = "Vivarium Controller";
            Width = 500;
            Height = 500;
            StartPosition = FormStartPosition.CenterScreen;

            tabControl = new TabControl();
            tabControl.Dock = DockStyle.Fill;

            tabControl.TabPages.Add(new SetupTab(_serialManager));
            tabControl.TabPages.Add(new StatusTab(_serialManager, _settings));           
            tabControl.TabPages.Add(new TemperatureTab(_serialManager, _settings));
            tabControl.TabPages.Add(new LightingTab(_serialManager, _settings));
            tabControl.TabPages.Add(new HumidityTab(_serialManager, _settings));

            Controls.Add(tabControl);
        }

        
    }
}
