using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace VivariumController.Tabs
{
    internal class StatusTab : TabPage
    {
        private readonly SerialManager _serialManager;
        private readonly VivariumSettings _settings;

        private Label _lblCurrentTemp;
        private Label _lblCurrentHum;
        private Label _lblCurrentLight;
        private Label _lblSetTemp;
        private Label _lblSetHum;
        private Label _lblSetLight;
        public StatusTab(SerialManager serialManager, VivariumSettings settings)
        {
            _serialManager = serialManager;
            _settings = settings;
            _settings.SettingsChanged += OnSettingsChanged;
            
            Text = "Vivarium Status";

            Label lblCurrentReadings = new Label();
            Label lblSetReadings = new Label();
            TableLayoutPanel tableCurrent = new TableLayoutPanel();
            TableLayoutPanel tableSet = new TableLayoutPanel();

            _lblCurrentTemp = new Label();
            _lblCurrentLight = new Label();
            _lblCurrentHum = new Label();

            _lblSetTemp = new Label();
            _lblSetLight = new Label();
            _lblSetHum = new Label();
            UpdateDisplay();

            //read data from MCU 
            _lblCurrentTemp.Text = "-- °C";
            _lblCurrentLight.Text = "-- lum";
            _lblCurrentHum.Text = "-- %";

         

            //top labels
            lblCurrentReadings.Text = "Current Status";
            lblCurrentReadings.Location = new System.Drawing.Point(20, 20);
            lblCurrentReadings.AutoSize = true;

            lblSetReadings.Text = "Set Values";
            lblSetReadings.Location = new System.Drawing.Point(250, 20);
            lblSetReadings.AutoSize = true;

            //current values table
            tableCurrent = CreateStatusTable(new Point(20, 50));
            
            tableCurrent.Controls.Add(_lblCurrentTemp, 1, 0);//populate from MCU                     
            tableCurrent.Controls.Add(_lblCurrentLight, 1, 1);//populate from MCU           
            tableCurrent.Controls.Add(_lblCurrentHum, 1, 2);//populate from MCU

            //set values table
            tableSet = CreateStatusTable(new Point(250, 50));          
            tableSet.Controls.Add(_lblSetTemp, 1, 0);//populate from MCU
            tableSet.Controls.Add(_lblSetLight, 1, 1);//populate from MCU           
            tableSet.Controls.Add(_lblSetHum, 1, 2);//populate from MCU

            //create chart
            Chart environmentChart = CreateEnvironmentChart(new Point(20, 200));

            Controls.Add(lblCurrentReadings);
            Controls.Add(lblSetReadings);
            Controls.Add(tableCurrent);
            Controls.Add(tableSet);
            Controls.Add(environmentChart);
            
        }

        //helper function to set a table
        private TableLayoutPanel CreateStatusTable(Point location)
        {
            TableLayoutPanel table = new TableLayoutPanel();

            table.Location = location;
            table.Size = new Size(200, 120);
            table.ColumnCount = 2;
            table.RowCount = 3;

            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

            table.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33f));
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33f));
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33f));
            table.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;

            // Column 1 labels
            table.Controls.Add(new Label()
            {
                Text = "Temperature",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 0);

            table.Controls.Add(new Label()
            {
                Text = "Lighting",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 1);

            table.Controls.Add(new Label()
            {
                Text = "Humidity",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 2);

            return table;
        }

        private Chart CreateEnvironmentChart(Point location)
        {
            Chart chart = new Chart();

            chart.Location = location;
            chart.Size = new Size(430, 210);

            ChartArea area = new ChartArea("Environment");

            area.AxisX.Title = "Minutes";
            area.AxisY.Title = "Value";

            chart.ChartAreas.Add(area);

            chart.Legends.Add(new Legend());

            Series tempSeries = new Series("Temperature");
            tempSeries.ChartType = SeriesChartType.Line;

            Series humSeries = new Series("Humidity");
            humSeries.ChartType = SeriesChartType.Line;

            Series lightSeries = new Series("Lighting");
            lightSeries.ChartType = SeriesChartType.Line;

            chart.Series.Add(tempSeries);
            chart.Series.Add(humSeries);
            chart.Series.Add(lightSeries);

            return chart;
        }

        private void OnSettingsChanged(
            object sender,
                EventArgs e)
            {
                UpdateDisplay();
            }

        private void UpdateDisplay()
        {
            _lblSetTemp.Text =
                _settings.TemperatureSetpoint + " °C";

            _lblSetHum.Text =
                _settings.HumiditySetpoint + " %";

            _lblSetLight.Text =
                _settings.LightingSetpoint + " lux";
        }
    }
}
