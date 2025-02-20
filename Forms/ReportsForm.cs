using ClockInProject.Models;
using LiveCharts;
using LiveCharts.Wpf;
using System.Windows.Media;

namespace ClockInProject.Forms
{
    public partial class ReportsForm : Form
    {
        private User _user;
        private LocalDbService _DbService;

        public ReportsForm(LocalDbService dbService)
        {
            InitializeComponent();
            _DbService = dbService;
            
            dtpickerMonthly.Format = DateTimePickerFormat.Custom;
            dtpickerMonthly.CustomFormat = "yyyy MMMM";
            dtpickerMonthly.ShowUpDown = true;

            InitializeDateRange();
            PomodoroChart(DateTime.Now);
            LoadPieChartFocusRoutes();
        }

        public void SetUser(User user)
        {
            _user = user;
        }

        private async void PomodoroChart(DateTime date)
        {
            try
            {
                // var dailyData = await _DbService.GetDailyPomodoroCount(31);
                var dailyData = await _DbService.GetPomodoroMonthlyCountByDay(date);

                var pomodoroSeries = new ColumnSeries
                {
                    Title = "Daily Pomodoros",
                    Values = new ChartValues<double>(dailyData.Select(d => (double)d.Count)),
                    Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(30, 144, 255)), // DodgerBlue
                    MaxColumnWidth = 30
                };

                cartesianChart1.Series = new SeriesCollection
                {
                    pomodoroSeries
                };

                cartesianChart1.AxisX = new AxesCollection
                {
                    new Axis
                    {
                        Title = "Date",
                        Labels = dailyData.Select(d => d.Date.ToString("MM/dd")).ToArray(),
                        Separator = new Separator { Step = 1 }
                    }
                };

                cartesianChart1.AxisY = new AxesCollection
                {
                    new Axis
                    {
                        Title = "Completed Pomodoros",
                        LabelFormatter = value => value.ToString("N0")
                    }
                };
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading pomodoro chart: {ex.Message}");
            }
        }

        private void DemoChart()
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

        private void dtpickerMonthly_ValueChanged(object sender, EventArgs e)
        {
            PomodoroChart(dtpickerMonthly.Value);
        }

        private async void InitializeDateRange()
        {
            try
            {
                var (firstDate, lastDate) = await _DbService.GetPomodoroSetDateRange();
                
                //// Set to first day of the month for both dates
                //dtpickerMonthly.MinDate = new DateTime(firstDate.Year, firstDate.Month, 1);
                //dtpickerMonthly.MaxDate = new DateTime(lastDate.Year, lastDate.Month, 1);
                
                //// Set current value to the most recent month
                //dtpickerMonthly.Value = new DateTime(lastDate.Year, lastDate.Month, 1);

                // Set to first day of the month for both dates
                dtpickerMonthly.MinDate = firstDate;
                dtpickerMonthly.MaxDate = lastDate;

                // Set current value to the most recent month
                dtpickerMonthly.Value = lastDate;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error setting date range: {ex.Message}");
            }
        }

        private async void LoadPieChartFocusRoutes()
        {
            try
            {
                var routeData = await _DbService.GetPomodoroCountByFocusRoute();

                pieChartFocusRoutes.Series = new SeriesCollection();
                
                foreach (var route in routeData)
                {
                    pieChartFocusRoutes.Series.Add(new PieSeries
                    {
                        Title = route.RouteName,
                        Values = new ChartValues<double> { route.Count },
                        DataLabels = true,
                        LabelPoint = point => $"{route.RouteName}: {point.Y} ({point.Participation:P1})"
                    });
                }

                // Configure legend
                pieChartFocusRoutes.LegendLocation = LegendLocation.Right;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading focus route chart: {ex.Message}");
            }
        }
    }
}
