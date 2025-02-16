using ClockInProject.Models;
using LiveCharts;
using LiveCharts.Wpf;
using System.Windows.Media;

namespace ClockInProject.Forms
{
    public partial class ReportsForm : Form
    {
        private User _user;

        public ReportsForm()
        {
            InitializeComponent();
            SetupChart();
        }

        public void SetUser(User user)
        {
            _user = user;
        }

        private void SetupChart()
        {
            // Sample data for pomodoro completion over time
            var pomodoroSeries = new ColumnSeries
            {
                Title = "Completed Pomodoros",
                Values = new ChartValues<double> { 3, 5, 4, 6, 8, 5, 7 },
                Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(30, 144, 255)), // DodgerBlue
                MaxColumnWidth = 30 // Adjust bar width
            };

            // Sample data for XP gained over time
            var xpSeries = new ColumnSeries
            {
                Title = "XP Gained",
                Values = new ChartValues<double> { 120, 200, 180, 240, 320, 200, 280 },
                Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(144, 238, 144)), // LightGreen
                MaxColumnWidth = 30 // Adjust bar width
            };

            cartesianChart1.Series = new SeriesCollection
            {
                pomodoroSeries,
                xpSeries
            };

            cartesianChart1.AxisX = new AxesCollection
            {
                new Axis
                {
                    Title = "Days",
                    Labels = new[]
                    {
                        "Monday",
                        "Tuesday",
                        "Wednesday",
                        "Thursday",
                        "Friday",
                        "Saturday",
                        "Sunday"
                    },
                    Separator = new Separator { Step = 1 } // Ensure proper spacing between bars
                }
            };

            cartesianChart1.AxisY = new AxesCollection
            {
                new Axis
                {
                    Title = "Count/XP",
                    LabelFormatter = value => value.ToString("N0")
                }
            };
        }
    }
}
