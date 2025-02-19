using ClockInProject;
using ClockInProject.Forms;
using ClockInProject.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ClockinProject.Forms
{
    public partial class MainForm : Form
    {
        private const int MAX_XP = 1000;
        private const int MAX_HP = 100;
        private const int MAX_LVL = 100;
        private const float ZOOM_SCALE = 1.1f;
        private const int PULSE_STEPS = 4;
        private const int PULSE_DURATION = 25;
        private const int XP_PER_MINUTE = 60; // Each minute of completed timer gives 2 XP

        private readonly LocalDbService _dbService;
        private readonly ILogger<MainForm> _logger;
        private User _user;
        private System.Windows.Forms.Timer timer;
        private string _timerType = "pomodoro";
        private int _lap = 1;
        private bool _pomodoroFinished = true;
        private PomodoroSet _currentPomodoroSet;
        private ClockInProject.Models.Timer _currentTimer;
        private TimeSpan _currentTimeSpan;
        private PictureBox pbCharacterHack;
        private System.Windows.Forms.Timer clickTimer;
        private int healClickCount = 0;
        private bool isHealing = false;
        private Color originalBackColor;
        private System.Windows.Forms.Timer flashTimer;
        private System.Windows.Forms.Timer pulseTimer;
        private bool isZoomedIn = false;
        private Size originalSize;
        private Point originalLocation;
        private int currentPulseStep = 0;

        public MainForm(LocalDbService dbService, ILogger<MainForm> logger)
        {
            InitializeComponent();
            _dbService = dbService;
            _logger = logger;
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 1000; // 1 second interval
            timer.Tick += Timer_Tick;

            // Initialize click timer
            clickTimer = new System.Windows.Forms.Timer();
            clickTimer.Interval = 1000; // 1 second
            clickTimer.Tick += ClickTimer_Tick;

            // Initialize flash timer
            flashTimer = new System.Windows.Forms.Timer();
            flashTimer.Interval = PULSE_DURATION;
            flashTimer.Tick += FlashTimer_Tick;

            // Initialize pulse timer
            pulseTimer = new System.Windows.Forms.Timer();
            pulseTimer.Interval = PULSE_DURATION;
            pulseTimer.Tick += PulseTimer_Tick;

            // Set progress bar maximums
            xpProgressBar.Maximum = MAX_XP;
            hpProgressBar.Maximum = MAX_HP;
            lvlProgressBar.Maximum = MAX_LVL;

            Control[] controls = pCharacter.Controls.Find("pbCharacter", false);
            pbCharacterHack = controls.OfType<PictureBox>().FirstOrDefault();

            if (pbCharacterHack != null)
            {
                pbCharacterHack.Click += PbCharacter_Click;
                originalSize = pbCharacterHack.Size;
                originalLocation = pbCharacterHack.Location;
            }
        }

        public void SetUser(User user)
        {
            _user = user;

            UpdateUi();
        }

        private void UpdateUi()
        {
            lbChrctrName.Text = _user.Username;
            if (!timer.Enabled)
            {
                lbTimer.Text = _user.PomodoroTime;
                lbNextCounterValue.Text = _user.ShortBreakTime;
            }

            xpProgressBar.Value = Math.Max(xpProgressBar.Minimum, Math.Min(_user.XP, MAX_XP));
            lvlProgressBar.Value = Math.Max(lvlProgressBar.Minimum, Math.Min(_user.Lvl, MAX_LVL));
            hpProgressBar.Value = Math.Max(hpProgressBar.Minimum, Math.Min(_user.HP, MAX_HP));

            lXpValue.Text = $"{_user.XP} / {MAX_XP}";
            lLvlValue.Text = $"{_user.Lvl} / {MAX_LVL}";
            lHpValue.Text = $"{_user.HP} / {MAX_HP}";
            lDeathCounterValue.Text = _user.DeathCount.ToString();

            lDeadEyes.Visible = _user.HP == 0;

            ApplyBackgroundColors();
            UpdateCharacterImage();
            LoadFocusRoutes();
            LoadTodaysTimers();
            LoadTodaysPomodoroSets();
            LoadWeeklyPomodoroSets();
            LoadAndDisplayStreak();
        }

        private void ApplyBackgroundColors()
        {
            // Define color pairs (dark, light) for each background option
            Dictionary<string, (Color Dark, Color Light)> colorSchemes = new()
            {
                { BackgroundColor.Pink.ToString(), (Color.FromArgb(255, 192, 203), Color.FromArgb(255, 218, 224)) },
                { BackgroundColor.Blue.ToString(), (Color.FromArgb(173, 216, 230), Color.FromArgb(207, 226, 243)) },
                { BackgroundColor.Tan.ToString(), (Color.FromArgb(210, 180, 140), Color.FromArgb(225, 206, 181)) }
            };

            if (colorSchemes.TryGetValue(_user.BackgroundColor, out var colors))
            {
                // Set dark background for controls with BackgroundDark tag
                foreach (Control control in this.Controls)
                {
                    if (control.Tag?.ToString() == "BackgroundDark")
                    {
                        control.BackColor = colors.Dark;
                    }
                    else if (control.Tag?.ToString() == "BackgroundLight")
                    {
                        control.BackColor = colors.Light;
                    }
                }

                // Set form background
                this.BackColor = colors.Dark;

                if (pbCharacterHack != null)
                {
                    pbCharacterHack.BackColor = colors.Light;
                }
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            clickTimer?.Dispose();
            flashTimer?.Dispose();
            pulseTimer?.Dispose();
            Application.Exit();
        }

        private async void Timer_Tick(object sender, EventArgs e)
        {
            _currentTimeSpan = _currentTimeSpan.Subtract(TimeSpan.FromSeconds(1));

            if (_currentTimeSpan.TotalSeconds <= 0)
            {
                timer.Stop();
                await FinishTimerRecord();
                SetAndStartTimerByLastType();
                if (timer.Enabled) await CreateTimerRecord();
                SetNextCounterNameAndValue();
            }
            else
            {
                lbTimer.Text = _currentTimeSpan.ToString(@"mm\:ss");
            }
        }

        private async void SetAndStartTimerByLastType()
        {
            bool shouldTakeLongBreak = _lap % 4 == 0;

            if (_timerType == "pomodoro")
            {
                if (shouldTakeLongBreak)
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
                cbxFocusRoute.Enabled = false;
                TimerStart();
            }
            else if (_timerType == "short_break")
            {
                System.Media.SystemSounds.Exclamation.Play();

                _lap++;
                lbLapCounter.Text = _lap.ToString();

                _timerType = "pomodoro";
                lbTimer.Text = _user.PomodoroTime;

                btnStartStop.Text = "STOP";
                cbxFocusRoute.Enabled = false;
                TimerStart();
            }
            else if (_timerType == "long_break")
            {
                _lap++;
                _timerType = "pomodoro";
                lbTimer.Text = _user.PomodoroTime;
                btnStartStop.Text = "START";
                _pomodoroFinished = true;
                cbxFocusRoute.Enabled = true;
                System.Media.SystemSounds.Exclamation.Play();

                // Update pomodoro set state to Finished
                if (_currentPomodoroSet != null)
                {
                    _currentPomodoroSet.State = PomodoroSetState.Finished.ToString();
                    await _dbService.UpdatePomodoroSet(_currentPomodoroSet);
                }

                // Increase HP if pomodoro set completed successfully and HP is not at max
                if (_user.HP < MAX_HP)
                {
                    _user.HP++;
                    await _dbService.UpdateUser(_user);
                    SetUser(_user);
                }

                await _dbService.ProcessDailyStreak(_currentPomodoroSet);
                await LoadAndDisplayStreak();
            }
        }

        private void SetNextCounterNameAndValue()
        {
            // set next counter name and value

            bool nextBreakWillBeLongBreak = _lap % 4 == 0;

            if (_timerType == "pomodoro")
            {
                if (nextBreakWillBeLongBreak)
                {
                    lbNextCounterName.Text = "long break:";
                    lbNextCounterValue.Text = _user.LongBreakTime;
                }
                else
                {
                    lbNextCounterName.Text = "short break:";
                    lbNextCounterValue.Text = _user.ShortBreakTime;
                }
            }
            else if (_timerType == "short_break")
            {
                lbNextCounterName.Text = "pomodoro:";
                lbNextCounterValue.Text = _user.PomodoroTime;
            }
            else if (_timerType == "long_break")
            {
                lbNextCounterName.Text = "nothing:";
                lbNextCounterValue.Text = "-:-";
            }
        }

        private void TimerStart()
        {
            _currentTimeSpan = TimeSpan.ParseExact(lbTimer.Text, @"mm\:ss", null);
            timer.Start();

            if (_timerType == "pomodoro")
            {
                System.Media.SystemSounds.Hand.Play();
            }
            else if (_timerType == "short_break" || _timerType == "long_break")
            {
                System.Media.SystemSounds.Exclamation.Play();
            }
        }

        private async void BtnStartStop_Click(object sender, EventArgs e)
        {
            if (timer.Enabled)
            {
                btnStartStop.Text = "START";
                timer.Stop();
                cbxFocusRoute.Enabled = true;
                btnSettings.Enabled = true;

                // Update pomodoro set state to Failed
                if (_currentPomodoroSet != null)
                {
                    _currentPomodoroSet.State = PomodoroSetState.Failed.ToString();
                    await _dbService.UpdatePomodoroSet(_currentPomodoroSet);
                }

                // Decrease HP when stopping timer early
                if (_user.HP > 0)
                {
                    _user.HP--;

                    // Increment death count if HP reaches 0
                    if (_user.HP == 0)
                    {
                        lDeadEyes.Visible = true;
                        _user.DeathCount++;
                    }

                    await _dbService.UpdateUser(_user);
                    SetUser(_user);

                    if (_user.HP == 0)
                    {
                        MessageBox.Show(
                            "You have been defeated! Take a rest and try again.",
                            "OOOPS",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                    }
                }
            }
            else
            {
                var selectedFocusRoute = (FocusRoute)cbxFocusRoute.SelectedItem;
                if (selectedFocusRoute == null || selectedFocusRoute.Id == 0)
                {
                    MessageBox.Show(
                        "Please select a focus route before starting the timer.",
                        "Focus Route Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                btnStartStop.Text = "STOP";
                cbxFocusRoute.Enabled = false;
                btnSettings.Enabled = false;
                TimerStart();

                if (_pomodoroFinished)
                {
                    // start a new pomodoro
                    _pomodoroFinished = false;
                    _lap = 1;
                    lbLapCounter.Text = _lap.ToString();
                    await CreatePomodoroSet();
                }
            }
        }

        private void RepeatButton_Click(object sender, EventArgs e)
        {
            lbTimer.Text = _user.PomodoroTime;
            lbNextCounterValue.Text = _user.ShortBreakTime;
            btnStartStop.Text = "START";
            timer.Stop();
            cbxFocusRoute.Enabled = true;
            btnSettings.Enabled = true;
        }

        private void BtnTimeAdd_Click(object sender, EventArgs e)
        {
            _currentTimeSpan = _currentTimeSpan.Add(TimeSpan.FromMinutes(5));
            lbTimer.Text = _currentTimeSpan.ToString(@"mm\:ss");
        }

        private void BtnSettings_Click(object sender, EventArgs e)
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
                }

                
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
                // Store the currently selected focus route ID
                var selectedId = ((FocusRoute)cbxFocusRoute.SelectedItem)?.Id ?? 0;

                // Load and set up the new list
                var focusRoutes = await _dbService.GetAllFocusRoutesOrderByName();
                var routesList = new List<FocusRoute>();
                routesList.Add(new FocusRoute { Id = 0, Name = "Select One" });
                routesList.AddRange(focusRoutes);

                // Update the combobox
                cbxFocusRoute.DataSource = routesList;
                cbxFocusRoute.DisplayMember = "Name";
                cbxFocusRoute.ValueMember = "Id";

                // Restore the previously selected item
                if (selectedId != 0)
                {
                    var index = routesList.FindIndex(r => r.Id == selectedId);
                    if (index != -1)
                    {
                        cbxFocusRoute.SelectedIndex = index;
                    }
                }
                else
                {
                    cbxFocusRoute.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading focus routes");
            }
        }

        private async void XpLabel_DoubleClick(object sender, EventArgs e)
        {
            Random random = new Random();
            _user.XP = random.Next(xpProgressBar.Minimum, MAX_XP);
            await _dbService.UpdateUser(_user);
            SetUser(_user);
        }

        private async void HpLabel_DoubleClick(object sender, EventArgs e)
        {
            Random random = new Random();
            _user.HP = random.Next(hpProgressBar.Minimum, MAX_HP);
            await _dbService.UpdateUser(_user);
            SetUser(_user);
        }

        private async void LvlLabel_DoubleClick(object sender, EventArgs e)
        {
            Random random = new Random();
            _user.Lvl = random.Next(lvlProgressBar.Minimum, MAX_LVL);
            await _dbService.UpdateUser(_user);
            SetUser(_user);
        }

        private async Task CreatePomodoroSet()
        {
            try
            {
                var selectedFocusRoute = (FocusRoute)cbxFocusRoute.SelectedItem;
                if (selectedFocusRoute == null || selectedFocusRoute.Id == 0)
                {
                    MessageBox.Show(
                        "Please select a focus route before starting the timer.",
                        "Focus Route Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                var pomodoro = new PomodoroSet
                {
                    UserId = _user.Id,
                    FocusRouteId = selectedFocusRoute.Id,
                    PomodoroTimeSeconds = _user.PomodoroTimeSeconds,
                    ShortBreakTimeSeconds = _user.ShortBreakTimeSeconds,
                    LongBreakTimeSeconds = _user.LongBreakTimeSeconds,
                    XP = _user.XP,
                    HP = _user.HP,
                    Lvl = _user.Lvl,
                    FocusRoute = selectedFocusRoute
                };

                await _dbService.CreatePomodoroSet(pomodoro);
                _currentPomodoroSet = pomodoro;

                await CreateTimerRecord();
                LoadTodaysPomodoroSets();
                LoadWeeklyPomodoroSets();
                await LoadAndDisplayStreak();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating pomodoro record");
            }
        }
        private async Task CreateTimerRecord()
        {
            TimeSpan.TryParseExact(GetTimerLengthByType(_timerType), @"mm\:ss", null, out TimeSpan currentTime);
            var timer = new ClockInProject.Models.Timer
            {
                PomodoroSetId = _currentPomodoroSet.Id,
                Type = _timerType,
                State = "started",
                Lap = _lap,
                StartedAt = DateTime.Now,
                Seconds = (int)currentTime.TotalSeconds
            };

            await _dbService.CreateTimer(timer);
            _currentTimer = timer;
        }

        private async Task FinishTimerRecord()
        {
            _currentTimer.FinishedAt = DateTime.Now;
            _currentTimer.State = "finished";

            // Calculate and award XP based on timer duration
            int xpEarned = XP_PER_MINUTE * _currentTimer.Seconds / 60;

            if (_user.XP + xpEarned <= MAX_XP)
            {
                _user.XP += xpEarned;
                await _dbService.UpdateUser(_user);
                SetUser(_user);

                // Show XP earned notification
                //if (xpEarned > 0)
                //{
                //    MessageBox.Show(
                //        $"You earned {xpEarned} XP for completing {timerMinutes} minutes!",
                //        "XP Earned!",
                //        MessageBoxButtons.OK,
                //        MessageBoxIcon.Information
                //    );
                //}
            }

            await _dbService.UpdateTimer(_currentTimer);
            LoadTodaysTimers();
        }
        private async void LoadTodaysTimers()
        {
            try
            {
                var todaysTimers = await _dbService.GetTodaysTimers();

                lbTodayTimers.DataSource = todaysTimers;
                lbTodayTimers.DisplayMember = "DisplayValue";
                lbTodayTimers.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading today's timers");
            }
        }

        private async void LoadTodaysPomodoroSets()
        {
            try
            {
                var todaysPomodoroSets = await _dbService.GetTodaysPomodoroSets();
                lbPomodoroSets.DataSource = todaysPomodoroSets;
                lbPomodoroSets.DisplayMember = "DisplayValue";
                lbPomodoroSets.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading today's pomodoro sets");
            }
        }

        private async void LoadWeeklyPomodoroSets()
        {
            try
            {
                var weeklyPomodoroSets = await _dbService.GetLastWeekPomodoroSets();
                lbWeeklyPomodoroSets.DataSource = weeklyPomodoroSets;
                lbWeeklyPomodoroSets.DisplayMember = "WeeklyDisplayValue";
                lbWeeklyPomodoroSets.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading weekly pomodoro sets");
            }
        }

        private string GetTimerLengthByType(string timerType)
        {
            return timerType switch
            {
                "pomodoro" => _user.PomodoroTime,
                "short_break" => _user.ShortBreakTime,
                "long_break" => _user.LongBreakTime,
                _ => "25:00" // default fallback value
            };
        }

        private async Task LoadAndDisplayStreak()
        {
            try
            {
                var todayStreak = await _dbService.GetTodayStreak(_user.Id);
                if (todayStreak != null)
                {
                    lStreakCounter.Text = todayStreak.StreakCount.ToString();
                    return;
                }

                var yesterdayStreak = await _dbService.GetYesterdayStreak(_user.Id);
                if (yesterdayStreak != null)
                {
                    lStreakCounter.Text = yesterdayStreak.StreakCount.ToString();
                    return;
                }

                lStreakCounter.Text = "0";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading streak count");
                lStreakCounter.Text = "0";
            }
        }

        private void hpProgressBar_Click(object sender, EventArgs e)
        {

        }

        private void UpdateCharacterImage()
        {
            try
            {
                // Construct the resource name from user settings
                string resourceName = $"{_user.Hair.ToLower()}hair_{_user.Shirt.ToLower()}shirt";

                // Get the image using ResourceManager
                var resourceManager = ClockInProject.Properties.Resources.ResourceManager;
                var image = (System.Drawing.Image)resourceManager.GetObject(resourceName);

                if (image != null)
                {
                    pbCharacterHack.Image = image;
                }
                else
                {
                    _logger.LogWarning($"Resource not found: {resourceName}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating character image");
            }
        }

        private void PbCharacter_Click(object sender, EventArgs e)
        {
            if (_user.HP == 0)
            {
                if (!isHealing)
                {
                    // Start healing session
                    isHealing = true;
                    healClickCount = 0;
                    clickTimer.Start();
                }

                healClickCount++;
                ShowHealingEffect();
            }
        }

        private void ShowHealingEffect()
        {
            if (pbCharacterHack != null)
            {
                originalBackColor = pbCharacterHack.BackColor;
                pbCharacterHack.BackColor = Color.GreenYellow;
                flashTimer.Start();

                // Start pulse effect
                if (!isZoomedIn)
                {
                    isZoomedIn = true;
                    currentPulseStep = 0;
                    AnimatePulse();
                    pulseTimer.Start();
                }
            }
        }

        private void AnimatePulse()
        {
            float currentScale = 1.0f;

            // Calculate current scale based on animation step
            if (currentPulseStep < PULSE_STEPS / 2)
            {
                // Zoom in phase
                currentScale = 1.0f + (ZOOM_SCALE - 1.0f) * ((float)currentPulseStep / (PULSE_STEPS / 2));
            }
            else
            {
                // Zoom out phase
                float progress = (float)(currentPulseStep - PULSE_STEPS / 2) / (PULSE_STEPS / 2);
                currentScale = ZOOM_SCALE - (ZOOM_SCALE - 1.0f) * progress;
            }

            int widthIncrease = (int)(originalSize.Width * (currentScale - 1));
            int heightIncrease = (int)(originalSize.Height * (currentScale - 1));

            pbCharacterHack.Size = new Size(
                (int)(originalSize.Width * currentScale),
                (int)(originalSize.Height * currentScale)
            );

            pbCharacterHack.Location = new Point(
                originalLocation.X - widthIncrease / 2,
                originalLocation.Y - heightIncrease / 2
            );
        }

        private void FlashTimer_Tick(object sender, EventArgs e)
        {
            flashTimer.Stop();
            if (pbCharacterHack != null)
            {
                pbCharacterHack.BackColor = originalBackColor;
            }
        }

        private void PulseTimer_Tick(object sender, EventArgs e)
        {
            currentPulseStep++;

            if (currentPulseStep >= PULSE_STEPS)
            {
                pulseTimer.Stop();
                if (pbCharacterHack != null && isZoomedIn)
                {
                    // Reset to original size and position
                    pbCharacterHack.Size = originalSize;
                    pbCharacterHack.Location = originalLocation;
                    isZoomedIn = false;
                }
            }
            else
            {
                AnimatePulse();
            }
        }

        private async void ClickTimer_Tick(object sender, EventArgs e)
        {
            clickTimer.Stop();
            if (isHealing && healClickCount > 0)
            {
                // Apply healing based on click count
                _user.HP = Math.Min(MAX_HP, healClickCount);
                await _dbService.UpdateUser(_user);
                SetUser(_user);

                MessageBox.Show(
                    $"You have been healed for {healClickCount} HP!",
                    "Healed!",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }

            // Reset healing state
            isHealing = false;
            healClickCount = 0;
        }

        private void lCharts_Click(object sender, EventArgs e)
        {
            var reportsForm = Program.ServiceProvider.GetRequiredService<ReportsForm>();
            reportsForm.SetUser(_user);

            reportsForm.StartPosition = FormStartPosition.CenterScreen; // Set the start position to center of the screen
            reportsForm.ShowDialog(); // Change from Show() to ShowDialog() to open as a modal
        }
    }
}
