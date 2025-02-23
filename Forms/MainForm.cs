using ClockInProject;
using ClockInProject.Forms;
using ClockInProject.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Windows.Forms;

namespace ClockinProject.Forms
{
    public partial class MainForm : Form
    {
        /////////////////////////////// File Overview ///////////////////////////////
        // MainForm.cs: Primary form handling timer functionality, user progress, and UI
        // Core Features:
        // - Pomodoro timer management
        // - Character progress system
        // - Focus route handling
        // - UI updates and animations
        // - Database interactions

        /////////////////////////////// Constants ///////////////////////////////
        // Maximum values for user progress
        private const int MAX_XP = 1000;
        private const int MAX_HP = 100;
        private const int MAX_LVL = 100;
        // Animation and visual effect constants
        private const float ZOOM_SCALE = 1.1f;
        private const int PULSE_STEPS = 4;
        private const int PULSE_DURATION = 25;
        private const int XP_PER_MINUTE = 60; // Each minute of completed _timer gives 2 XP

        /////////////////////////////// Private Fields ///////////////////////////////
        // Service dependencies
        private readonly LocalDbService _dbService;
        private readonly ILogger<MainForm> _logger;

        // User and session state
        private User _user;
        private System.Windows.Forms.Timer _timer;
        private string _timerType = "pomodoro";
        private int _lap = 1;
        private bool _pomodoroFinished = true;

        // Current session tracking
        private PomodoroSet _currentPomodoroSet;
        private ClockInProject.Models.Timer _currentTimer;
        private TimeSpan _currentTimeSpan;

        // UI and animation state
        private PictureBox _pbCharacterHack;
        private System.Windows.Forms.Timer _clickTimer;
        private int _healClickCount = 0;
        private bool _isHealing = false;
        private Color _originalBackColor;
        private System.Windows.Forms.Timer _flashTimer;
        private System.Windows.Forms.Timer _pulseTimer;
        private bool _isZoomedIn = false;
        private Size _originalSize;
        private Point _originalLocation;
        private int _currentPulseStep = 0;

        /////////////////////////////// Form Initialization ///////////////////////////////
        public MainForm(LocalDbService dbService, ILogger<MainForm> logger)
        {
            InitializeComponent();
            _dbService = dbService;
            _logger = logger;
            _timer = new System.Windows.Forms.Timer();
            _timer.Interval = 1000; // 1 second interval
            _timer.Tick += Timer_Tick;

            // Initialize click _timer
            _clickTimer = new System.Windows.Forms.Timer();
            _clickTimer.Interval = 1000; // 1 second
            _clickTimer.Tick += ClickTimer_Tick;

            // Initialize flash _timer
            _flashTimer = new System.Windows.Forms.Timer();
            _flashTimer.Interval = PULSE_DURATION;
            _flashTimer.Tick += FlashTimer_Tick;

            // Initialize pulse _timer
            _pulseTimer = new System.Windows.Forms.Timer();
            _pulseTimer.Interval = PULSE_DURATION;
            _pulseTimer.Tick += PulseTimer_Tick;

            // Set progress bar maximums
            xpProgressBar.Maximum = MAX_XP;
            hpProgressBar.Maximum = MAX_HP;
            lvlProgressBar.Maximum = MAX_LVL;

            Control[] controls = pCharacter.Controls.Find("pbCharacter", false);
            _pbCharacterHack = controls.OfType<PictureBox>().FirstOrDefault();

            if (_pbCharacterHack != null)
            {
                _pbCharacterHack.Click += PbCharacter_Click;
                _originalSize = _pbCharacterHack.Size;
                _originalLocation = _pbCharacterHack.Location;
            }
        }

        /////////////////////////////// User Management ///////////////////////////////
        public void SetUser(User user)
        {
            _user = user;

            UpdateUi();
        }

        private void UpdateUi()
        {
            lbChrctrName.Text = _user.Username;
            if (!_timer.Enabled)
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

            nudXp.Value = _user.XP;
            nudLvl.Value = _user.Lvl;
            nudHp.Value = _user.HP;

            lDeadEyes.Visible = _user.HP == 0;
            btnStartStop.Enabled = _user.HP > 0;  // Disable start button when HP is 0

            ApplyBackgroundColors();
            UpdateCharacterImage();
            LoadFocusRoutes();
            LoadTodaysTimers();
            LoadTodaysPomodoroSets();
            LoadWeeklyPomodoroSets();
            LoadWeeklyTimers();
            LoadAndDisplayStreak();
            MaybeShowDevilControls();
        }
        //for testing purposes (d+v1l) - see if costumization functions unlock at the correct level
        private void MaybeShowDevilControls()
        {
            gbDevbox.Visible = _user.Username.ToLower() == "d3v1l";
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

                if (_pbCharacterHack != null)
                {
                    _pbCharacterHack.BackColor = colors.Light;
                }
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _clickTimer?.Dispose();
            _flashTimer?.Dispose();
            _pulseTimer?.Dispose();
            Application.Exit();
        }

        /////////////////////////////// Timer Management ///////////////////////////////
        private async void Timer_Tick(object sender, EventArgs e)
        {
            _currentTimeSpan = _currentTimeSpan.Subtract(TimeSpan.FromSeconds(1));

            // Check if the timer has reached 0 seconds, stop it if so and start the next timer
            if (_currentTimeSpan.TotalSeconds <= 0)
            {
                _timer.Stop();
                await FinishTimerRecord();
                SetAndStartTimerByLastType();
                if (_timer.Enabled) await CreateTimerRecord();
                SetNextCounterNameAndValue();
            }
            else
            {
                lbTimer.Text = _currentTimeSpan.ToString(@"mm\:ss");
            }
        }

        private async void SetAndStartTimerByLastType()
        {
            // Check if the last timer was a pomodoro, short break, or long break
            bool shouldTakeLongBreak = _lap % 4 == 0;
            // If the last timer was a pomodoro, start the next timer as a short break or long break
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
                btnSettings.Enabled = false;  // Keep settings disabled during breaks
                TimerStart();
            }
            else if (_timerType == "short_break")
            // If the last timer was a short break, start the next timer as a pomodoro, play sound
            {
                System.Media.SystemSounds.Exclamation.Play();

                _lap++;
                lbLapCounter.Text = _lap.ToString();

                _timerType = "pomodoro";
                lbTimer.Text = _user.PomodoroTime;
                btnStartStop.Text = "STOP";
                cbxFocusRoute.Enabled = false;
                btnSettings.Enabled = false;  // Keep settings disabled during pomodoro
                TimerStart();
            }
            else if (_timerType == "long_break")
            // If the last timer was a long break, pomodoro set is finished, play sound
            {
                _lap++;
                _timerType = "pomodoro";
                lbTimer.Text = _user.PomodoroTime;
                btnStartStop.Text = "START";
                _pomodoroFinished = true;
                cbxFocusRoute.Enabled = true;
                btnSettings.Enabled = true;  // Re-enable settings when set is finished
                System.Media.SystemSounds.Exclamation.Play();

                // Update pomodoro set state to Finished
                if (_currentPomodoroSet != null)
                {
                    _currentPomodoroSet.State = PomodoroSetState.Finished.ToString();
                    await _dbService.UpdatePomodoroSet(_currentPomodoroSet);

                    // Show congratulatory message
                    showSpeech($"Congratulations! You've completed a full pomodoro set!\n" +
                              $"Focus Route: {_currentPomodoroSet.FocusRoute?.Name ?? "Unknown"}");
                }

                // Increase HP if pomodoro set completed successfully and HP is not at max
                if (_user.HP < MAX_HP)
                {
                    _user.HP++;
                    await _dbService.UpdateUser(_user);
                    SetUser(_user);
                }

                // Process daily streak and update streak counter
                await _dbService.ProcessDailyStreak(_currentPomodoroSet);
                await LoadAndDisplayStreak();
            }
        }

        private void SetNextCounterNameAndValue()
        {
            // Set the "next:" counter label name and value based on the current lap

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
        // Start the timer with the current time span and play sound
        {
            _currentTimeSpan = TimeSpan.ParseExact(lbTimer.Text, @"mm\:ss", null);
            _timer.Start();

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
            if (_timer.Enabled)
            {
                btnStartStop.Text = "START";
                _timer.Stop();
                cbxFocusRoute.Enabled = true;
                btnSettings.Enabled = true;

                // Update pomodoro set state to Failed
                if (_currentPomodoroSet != null)
                {
                    _currentPomodoroSet.State = PomodoroSetState.Failed.ToString();
                    await _dbService.UpdatePomodoroSet(_currentPomodoroSet);
                    // Reset current pomodoro set and force creation of new one on next start
                    _currentPomodoroSet = null;
                    _pomodoroFinished = true;
                    _lap = 1;
                    lbLapCounter.Text = _lap.ToString();
                }

                // Decrease HP when stopping timer early
                if (_user.HP > 0)
                {
                    _user.HP--;

                    // Show health loss notification
                    showSpeech($"Ouch! You lost 1 HP for stopping early. Current HP: {_user.HP}/{MAX_HP}");

                    // Increment death count if HP reaches 0
                    if (_user.HP == 0)
                    {
                        lDeadEyes.Visible = true;
                        _user.DeathCount++;
                        
                        MessageBox.Show(
                            "You have been defeated! Take a rest and try again.\nClick on your character\n as many times you canto heal!",
                            "OOOPS",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                    }

                    await _dbService.UpdateUser(_user);
                    SetUser(_user);
                }
            }
            else
            {
                // Check if a focus route is selected before starting the _timer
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
                // Start the _timer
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

        private void BtnTimeAdd_Click(object sender, EventArgs e)
        {
            _currentTimeSpan = _currentTimeSpan.Add(TimeSpan.FromMinutes(5));
            lbTimer.Text = _currentTimeSpan.ToString(@"mm\:ss");
        }

        /////////////////////////////// Settings Form Activation ///////////////////////////////
        private void BtnSettings_Click(object sender, EventArgs e)
        {
            var settingsForm = Program.ServiceProvider.GetRequiredService<SettingsForm>();
            settingsForm.SetUser(_user);

            settingsForm.StartPosition = FormStartPosition.CenterScreen; // Set the start position to center of the screen
            settingsForm.ShowDialog(); // Change from Show() to ShowDialog() to open as a modal
        }
        /////////////////////////////// Main Form Activation ///////////////////////////////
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

        private async Task CreatePomodoroSet()
        {
            try
            {
                var selectedFocusRoute = (FocusRoute)cbxFocusRoute.SelectedItem;
                if (selectedFocusRoute == null || selectedFocusRoute.Id == 0)
                {
                    MessageBox.Show(
                        "Please select a focus route before starting the _timer.",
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

        /////////////////////////////// Progress System ///////////////////////////////
        private async Task FinishTimerRecord()
        {
            _currentTimer.FinishedAt = DateTime.Now;
            _currentTimer.State = "finished";

            // Get current streak and calculate XP with bonus
            var earlierLvl = _user.Lvl;
            var streak = int.Parse(lStreakCounter.Text);
            int xpEarned = Gamification.CalculateTimerXP(_currentTimer.Seconds, streak);
            _user = Gamification.UpdateUserXP(_user, xpEarned);
            
            await _dbService.UpdateUser(_user);
            await _dbService.UpdateTimer(_currentTimer);
            MaybeShowReachedCustomizationLevel(earlierLvl);
            SetUser(_user);
            LoadTodaysTimers();
            LoadWeeklyTimers();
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

        private async void LoadWeeklyTimers()
        {
            try
            {
                var weeklyTimers = await _dbService.GetWeeklyTimers();
                lbWeeklyTimers.DataSource = weeklyTimers;
                lbWeeklyTimers.DisplayMember = "DisplayValue";
                lbWeeklyTimers.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading weekly timers");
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

        private void UpdateCharacterImage()
        {
            try
            {
                // Construct the resource name from user settings
                string resourceName = $"{_user.Hair.ToLower()}hair_{_user.Shirt.ToLower()}shirt";

                // Get the image using ResourceManager
                var resourceManager = ClockInProject.Properties.Resources.ResourceManager;
                var image = (Image)resourceManager.GetObject(resourceName);

                if (image != null)
                {
                    _pbCharacterHack.Image = image;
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
                if (!_isHealing)
                {
                    // Start healing session
                    _isHealing = true;
                    _healClickCount = 0;
                    _clickTimer.Start();
                }

                _healClickCount++;
                ShowHealingEffect();
            }
        }

        private void ShowHealingEffect()
        {
            if (_pbCharacterHack != null)
            {
                _originalBackColor = _pbCharacterHack.BackColor;
                _pbCharacterHack.BackColor = Color.GreenYellow;
                _flashTimer.Start();

                // Start pulse effect
                if (!_isZoomedIn)
                {
                    _isZoomedIn = true;
                    _currentPulseStep = 0;
                    AnimatePulse();
                    _pulseTimer.Start();
                }
            }
        }

        private void AnimatePulse()
        {
            float currentScale = 1.0f;

            // Calculate current scale based on animation step
            if (_currentPulseStep < PULSE_STEPS / 2)
            {
                // Zoom in phase
                currentScale = 1.0f + (ZOOM_SCALE - 1.0f) * ((float)_currentPulseStep / (PULSE_STEPS / 2));
            }
            else
            {
                // Zoom out phase
                float progress = (float)(_currentPulseStep - PULSE_STEPS / 2) / (PULSE_STEPS / 2);
                currentScale = ZOOM_SCALE - (ZOOM_SCALE - 1.0f) * progress;
            }

            int widthIncrease = (int)(_originalSize.Width * (currentScale - 1));
            int heightIncrease = (int)(_originalSize.Height * (currentScale - 1));

            _pbCharacterHack.Size = new Size(
                (int)(_originalSize.Width * currentScale),
                (int)(_originalSize.Height * currentScale)
            );

            _pbCharacterHack.Location = new Point(
                _originalLocation.X - widthIncrease / 2,
                _originalLocation.Y - heightIncrease / 2
            );
        }

        private void FlashTimer_Tick(object sender, EventArgs e)
        {
            _flashTimer.Stop();
            if (_pbCharacterHack != null)
            {
                _pbCharacterHack.BackColor = _originalBackColor;
            }
        }

        private void PulseTimer_Tick(object sender, EventArgs e)
        {
            _currentPulseStep++;

            if (_currentPulseStep >= PULSE_STEPS)
            {
                _pulseTimer.Stop();
                if (_pbCharacterHack != null && _isZoomedIn)
                {
                    // Reset to original size and position
                    _pbCharacterHack.Size = _originalSize;
                    _pbCharacterHack.Location = _originalLocation;
                    _isZoomedIn = false;
                }
            }
            else
            {
                AnimatePulse();
            }
        }

        private async void ClickTimer_Tick(object sender, EventArgs e)
        {
            _clickTimer.Stop();
            if (_isHealing && _healClickCount > 0)
            {
                // Apply healing based on click count
                _user.HP = Math.Min(MAX_HP, _healClickCount);
                await _dbService.UpdateUser(_user);
                SetUser(_user);

                MessageBox.Show(
                    $"You have been healed for {_healClickCount} HP!",
                    "Healed!",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }

            // Reset healing state
            _isHealing = false;
            _healClickCount = 0;
        }

        private void lCharts_Click(object sender, EventArgs e)
        {
            var reportsForm = Program.ServiceProvider.GetRequiredService<ReportsForm>();
            reportsForm.SetUser(_user);

            reportsForm.StartPosition = FormStartPosition.CenterScreen; // Set the start position to center of the screen
            reportsForm.ShowDialog(); // Change from Show() to ShowDialog() to open as a modal
        }
        //for testing purposes - see if costumization functions unlock at the correct level
        private async void SetUserLevel()
        {
            try
            {
                _user.Lvl = 5;
                await _dbService.UpdateUser(_user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error setting user level");
            }
        }

        private void nudXp_ValueChanged(object sender, EventArgs e)
        {
            _user.XP = (int)nudXp.Value;
            _dbService.UpdateUser(_user);
            UpdateUi();
        }

        private void nudHp_ValueChanged(object sender, EventArgs e)
        {
            _user.HP = (int)nudHp.Value;
            _dbService.UpdateUser(_user);
            UpdateUi();
        }

        private void nudLvl_ValueChanged(object sender, EventArgs e)
        {
            if (_user.Lvl != (int)nudLvl.Value)
            {
                var earlierLvl = _user.Lvl;
                _user.Lvl = (int)nudLvl.Value;
                _dbService.UpdateUser(_user);
                UpdateUi();

                // Check if user reached a customization level
                MaybeShowReachedCustomizationLevel(earlierLvl);
            }
        }

        private void MaybeShowReachedCustomizationLevel(int earlierLvl)
        {
            if (earlierLvl < _user.Lvl && Gamification.HasReachedCustomizationLevel(_user.Lvl))
            {
                string customization = Gamification.GetReachedCustomization(_user.Lvl);
                showSpeech($"Congratulations! You've unlocked {customization} customization!");
            }
        }

        private void btnCloseSpeech_Click(object sender, EventArgs e)
        {
            gbSpeech.Visible = false;
        }

        private void showSpeech(String text)
        {
            lbNotification.Text = text; 
            gbSpeech.Visible = true;
            gbSpeech.Location = new Point(240, 120);
            
            // Play notification sound
            System.Media.SystemSounds.Asterisk.Play();
        }
    }
}
