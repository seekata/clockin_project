using ClockInProject;
using ClockInProject.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;

namespace ClockinProject.Forms
{
    public partial class MainForm : Form
    {
        private readonly LocalDbService _dbService;
        private readonly ILogger<MainForm> _logger;
        private User _user;
        private System.Windows.Forms.Timer timer;
        private String _timerType = "pomodoro";
        private int _lap = 1;
        private bool _pomodoroFinished = false;

        public MainForm(LocalDbService dbService, ILogger<MainForm> logger)
        {
            InitializeComponent();
            _dbService = dbService;
            _logger = logger;
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 1000; // 1 second interval
            timer.Tick += Timer_Tick;
        }

        public void SetUser(User user)
        {
            lbChrctrName.Text = user.Username;
            lbTimer.Text = user.PomodoroTime;
            breakTime.Text = user.ShortBreakTime;

            xpProgressBar.Value = Math.Max(xpProgressBar.Minimum, Math.Min(user.XP, xpProgressBar.Maximum));
            lvlProgressBar.Value = Math.Max(lvlProgressBar.Minimum, Math.Min(user.Lvl, lvlProgressBar.Maximum));
            hpProgressBar.Value = Math.Max(hpProgressBar.Minimum, Math.Min(user.HP, hpProgressBar.Maximum));
            _user = user;
        }


        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (TimeSpan.TryParseExact(lbTimer.Text, @"mm\:ss", null, out TimeSpan currentTime))
            {
                currentTime = currentTime.Subtract(TimeSpan.FromSeconds(1));
                lbTimer.Text = currentTime.ToString(@"mm\:ss");

                if (currentTime.TotalSeconds == 0)
                {
                    timer.Stop();
                    System.Media.SystemSounds.Exclamation.Play();
                    bool needLongBreak = _lap % 4 == 0;

                    if (_timerType == "pomodoro")
                    {
                        if (needLongBreak)
                        {
                            _timerType = "long_break";
                            lbTimer.Text = _user.LongBreakTime;
                        }
                        else
                        {
                            _timerType = "short_break";
                            lbTimer.Text = _user.ShortBreakTime;
                        }
                        
                        btnStartStop.Text = "STOP";
                        timer.Start();
                    }
                    else if (_timerType == "short_break")
                    {
                        _lap++;
                        lbLapCounter.Text = _lap.ToString();

                        _timerType = "pomodoro";
                        lbTimer.Text = _user.PomodoroTime;

                        btnStartStop.Text = "STOP";
                        timer.Start();
                    }
                    else if (_timerType == "long_break")
                    {
                        _timerType = "pomodoro";
                        lbTimer.Text = _user.PomodoroTime;
                        btnStartStop.Text = "START";
                        _pomodoroFinished = true;
                    }
                }
            }
            else
            {
                lbTimer.Text = "00:00";
            }
        }

        private void btnStartStop_Click(object sender, EventArgs e)
        {
            if (_pomodoroFinished)
            {
                _pomodoroFinished = false;
                _lap = 1;
                lbLapCounter.Text = _lap.ToString();
            }

            if (timer.Enabled)
            {
                btnStartStop.Text = "START";
                timer.Stop();
            }
            else
            {
                btnStartStop.Text = "STOP";
                timer.Start();
            }
        }

        private void repeatButton_Click(object sender, EventArgs e)
        {
            lbTimer.Text = _user.PomodoroTime;
            breakTime.Text = _user.ShortBreakTime;
            btnStartStop.Text = "START";
            timer.Stop();
        }


        private void btnTimeAdd_Click(object sender, EventArgs e)
        {
            if (TimeSpan.TryParseExact(lbTimer.Text, @"mm\:ss", null, out TimeSpan currentTime))
            {
                currentTime = currentTime.Add(TimeSpan.FromMinutes(5));
                lbTimer.Text = currentTime.ToString(@"mm\:ss");
            }
            else
            {
                lbTimer.Text = "05:00";
            }
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            var settingsForm = Program.ServiceProvider.GetRequiredService<SettingsForm>();
            settingsForm.SetUser(_user);

            settingsForm.StartPosition = FormStartPosition.CenterScreen; // Set the start position to center of the screen
            settingsForm.ShowDialog(); // Change from Show() to ShowDialog() to open as a modal
        }


        private async void MainForm_Activated(object sender, EventArgs e)
        {
            try
            {
                var user = await _dbService.GetUserById(_user.Id);
                if (user != null)
                {
                    _user = user;
                    SetUser(_user);
                    // UpdateFormData();
                }

                LoadFocusRoutes();

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading user");
            }
        }

        private async void LoadFocusRoutes()
        {
            try
            {
                var focusRoutes = await _dbService.GetAllFocusRoutes();
                cbxFocusRoute.DataSource = focusRoutes;
                cbxFocusRoute.DisplayMember = "Name";
                cbxFocusRoute.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading focus routes");
            }
        }

        private async void xpLabel_DoubleClick(object sender, EventArgs e)
        {
            Random random = new Random();
            _user.XP = random.Next(xpProgressBar.Minimum, xpProgressBar.Maximum); // Set XP value randomly between 0 and 1000
            await _dbService.UpdateUser(_user);

            SetUser(_user);
        }

        private async void hpLabel_DoubleClick(object sender, EventArgs e)
        {
            Random random = new Random();
            _user.HP = random.Next(hpProgressBar.Minimum, hpProgressBar.Maximum); // Set HP value randomly between 0 and 1000
            await _dbService.UpdateUser(_user);

            SetUser(_user);
        }

        private async void lvlLabel_DoubleClick(object sender, EventArgs e)
        {
            Random random = new Random();
            _user.Lvl = random.Next(lvlProgressBar.Minimum, lvlProgressBar.Maximum); // Set lvl value randomly between 0 and 1000
            await _dbService.UpdateUser(_user);

            SetUser(_user);
        }
    }
}
