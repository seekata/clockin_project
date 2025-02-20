namespace ClockinProject.Forms
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            PictureBox pbCharacter;
            xpLabel = new Label();
            hpLabel = new Label();
            lvlLabel = new Label();
            lvlProgressBar = new ProgressBar();
            hpProgressBar = new ProgressBar();
            xpProgressBar = new ProgressBar();
            startButton = new Button();
            reportBox = new GroupBox();
            lCharts = new Label();
            lDeathCounterValue = new Label();
            label8 = new Label();
            lStreakCounter = new Label();
            tabControl1 = new TabControl();
            tpWeeklySets = new TabPage();
            lbWeeklyPomodoroSets = new ListBox();
            tpWeeklyTimers = new TabPage();
            lbWeeklyTimers = new ListBox();
            tcToday = new TabControl();
            Sets = new TabPage();
            lbPomodoroSets = new ListBox();
            Timers = new TabPage();
            lbTodayTimers = new ListBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            lbTimer = new Label();
            lbNextCounterName = new Label();
            lbNextCounterValue = new Label();
            timeToBox = new GroupBox();
            gbDevbox = new GroupBox();
            nudLvl = new NumericUpDown();
            nudHp = new NumericUpDown();
            nudXp = new NumericUpDown();
            label9 = new Label();
            label11 = new Label();
            label10 = new Label();
            label2 = new Label();
            lbLapCounter = new Label();
            lbLap = new Label();
            cbxFocusRoute = new ComboBox();
            label1 = new Label();
            btnTimeAdd = new Button();
            btnSettings = new Button();
            btnStartStop = new Button();
            groupBox4 = new GroupBox();
            lLvlValue = new Label();
            lHpValue = new Label();
            lXpValue = new Label();
            lbChrctrName = new Label();
            pCharacter = new Panel();
            lDeadEyes = new Label();
            label7 = new Label();
            label6 = new Label();
            gbSpeech = new GroupBox();
            lbNotification = new Label();
            btnCloseSpeech = new Button();
            pbCharacter = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pbCharacter).BeginInit();
            reportBox.SuspendLayout();
            tabControl1.SuspendLayout();
            tpWeeklySets.SuspendLayout();
            tpWeeklyTimers.SuspendLayout();
            tcToday.SuspendLayout();
            Sets.SuspendLayout();
            Timers.SuspendLayout();
            timeToBox.SuspendLayout();
            gbDevbox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudLvl).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudHp).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudXp).BeginInit();
            groupBox4.SuspendLayout();
            pCharacter.SuspendLayout();
            gbSpeech.SuspendLayout();
            SuspendLayout();
            // 
            // pbCharacter
            // 
            pbCharacter.BackColor = Color.BlanchedAlmond;
            pbCharacter.Image = ClockInProject.Properties.Resources.blackhair_redshirt;
            pbCharacter.Location = new Point(4, 78);
            pbCharacter.Name = "pbCharacter";
            pbCharacter.Size = new Size(268, 294);
            pbCharacter.SizeMode = PictureBoxSizeMode.Zoom;
            pbCharacter.TabIndex = 0;
            pbCharacter.TabStop = false;
            pbCharacter.Tag = "BakcgroundLight";
            // 
            // xpLabel
            // 
            xpLabel.AutoSize = true;
            xpLabel.BackColor = Color.Transparent;
            xpLabel.Font = new Font("Silkscreen", 9F, FontStyle.Bold);
            xpLabel.Location = new Point(9, 29);
            xpLabel.Name = "xpLabel";
            xpLabel.Size = new Size(33, 13);
            xpLabel.TabIndex = 1;
            xpLabel.Text = "xp";
            xpLabel.DoubleClick += XpLabel_DoubleClick;
            // 
            // hpLabel
            // 
            hpLabel.AutoSize = true;
            hpLabel.BackColor = Color.Transparent;
            hpLabel.Font = new Font("Silkscreen", 9F, FontStyle.Bold);
            hpLabel.Location = new Point(8, 58);
            hpLabel.Name = "hpLabel";
            hpLabel.Size = new Size(31, 13);
            hpLabel.TabIndex = 2;
            hpLabel.Text = "hp";
            hpLabel.DoubleClick += HpLabel_DoubleClick;
            // 
            // lvlLabel
            // 
            lvlLabel.AutoSize = true;
            lvlLabel.Font = new Font("Silkscreen", 9F, FontStyle.Bold);
            lvlLabel.Location = new Point(8, 89);
            lvlLabel.Name = "lvlLabel";
            lvlLabel.Size = new Size(41, 13);
            lvlLabel.TabIndex = 3;
            lvlLabel.Text = "lvl";
            lvlLabel.DoubleClick += LvlLabel_DoubleClick;
            // 
            // lvlProgressBar
            // 
            lvlProgressBar.ForeColor = Color.Green;
            lvlProgressBar.Location = new Point(50, 91);
            lvlProgressBar.Name = "lvlProgressBar";
            lvlProgressBar.Size = new Size(214, 9);
            lvlProgressBar.TabIndex = 9;
            // 
            // hpProgressBar
            // 
            hpProgressBar.ForeColor = Color.Green;
            hpProgressBar.Location = new Point(50, 62);
            hpProgressBar.Name = "hpProgressBar";
            hpProgressBar.Size = new Size(214, 9);
            hpProgressBar.TabIndex = 8;
            // 
            // xpProgressBar
            // 
            xpProgressBar.ForeColor = Color.Green;
            xpProgressBar.Location = new Point(50, 32);
            xpProgressBar.Maximum = 1000;
            xpProgressBar.Name = "xpProgressBar";
            xpProgressBar.Size = new Size(214, 9);
            xpProgressBar.TabIndex = 7;
            // 
            // startButton
            // 
            startButton.BackColor = Color.Transparent;
            startButton.Font = new Font("Silkscreen", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            startButton.Location = new Point(122, 200);
            startButton.Name = "startButton";
            startButton.Size = new Size(0, 0);
            startButton.TabIndex = 10;
            startButton.Text = "startStopButton";
            startButton.UseVisualStyleBackColor = false;
            startButton.Visible = false;
            // 
            // reportBox
            // 
            reportBox.BackColor = Color.BlanchedAlmond;
            reportBox.Controls.Add(lCharts);
            reportBox.Controls.Add(lDeathCounterValue);
            reportBox.Controls.Add(label8);
            reportBox.Controls.Add(lStreakCounter);
            reportBox.Controls.Add(tabControl1);
            reportBox.Controls.Add(tcToday);
            reportBox.Controls.Add(label5);
            reportBox.Controls.Add(label4);
            reportBox.Controls.Add(label3);
            reportBox.FlatStyle = FlatStyle.Flat;
            reportBox.Font = new Font("Silkscreen", 9F, FontStyle.Bold);
            reportBox.Location = new Point(857, 18);
            reportBox.Name = "reportBox";
            reportBox.Size = new Size(276, 574);
            reportBox.TabIndex = 15;
            reportBox.TabStop = false;
            reportBox.Tag = "BackgroundLight";
            reportBox.Text = "Progress Report";
            // 
            // lCharts
            // 
            lCharts.BackColor = Color.Transparent;
            lCharts.Cursor = Cursors.Hand;
            lCharts.Location = new Point(186, 24);
            lCharts.Name = "lCharts";
            lCharts.Size = new Size(77, 13);
            lCharts.TabIndex = 43;
            lCharts.Text = "Charts";
            lCharts.Click += lCharts_Click;
            // 
            // lDeathCounterValue
            // 
            lDeathCounterValue.AutoSize = true;
            lDeathCounterValue.BackColor = Color.Transparent;
            lDeathCounterValue.Location = new Point(182, 551);
            lDeathCounterValue.Name = "lDeathCounterValue";
            lDeathCounterValue.Size = new Size(19, 13);
            lDeathCounterValue.TabIndex = 42;
            lDeathCounterValue.Text = "0";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.Location = new Point(161, 535);
            label8.Name = "label8";
            label8.Size = new Size(68, 13);
            label8.TabIndex = 41;
            label8.Text = "Death:";
            // 
            // lStreakCounter
            // 
            lStreakCounter.AutoSize = true;
            lStreakCounter.BackColor = Color.Transparent;
            lStreakCounter.Location = new Point(42, 551);
            lStreakCounter.Name = "lStreakCounter";
            lStreakCounter.Size = new Size(19, 13);
            lStreakCounter.TabIndex = 40;
            lStreakCounter.Text = "0";
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tpWeeklySets);
            tabControl1.Controls.Add(tpWeeklyTimers);
            tabControl1.Location = new Point(6, 40);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(264, 232);
            tabControl1.TabIndex = 39;
            // 
            // tpWeeklySets
            // 
            tpWeeklySets.Controls.Add(lbWeeklyPomodoroSets);
            tpWeeklySets.Location = new Point(4, 22);
            tpWeeklySets.Name = "tpWeeklySets";
            tpWeeklySets.Padding = new Padding(3);
            tpWeeklySets.Size = new Size(256, 206);
            tpWeeklySets.TabIndex = 0;
            tpWeeklySets.Text = "Sets";
            tpWeeklySets.UseVisualStyleBackColor = true;
            // 
            // lbWeeklyPomodoroSets
            // 
            lbWeeklyPomodoroSets.FormattingEnabled = true;
            lbWeeklyPomodoroSets.ItemHeight = 13;
            lbWeeklyPomodoroSets.Location = new Point(1, 3);
            lbWeeklyPomodoroSets.Name = "lbWeeklyPomodoroSets";
            lbWeeklyPomodoroSets.Size = new Size(252, 199);
            lbWeeklyPomodoroSets.TabIndex = 0;
            // 
            // tpWeeklyTimers
            // 
            tpWeeklyTimers.Controls.Add(lbWeeklyTimers);
            tpWeeklyTimers.Location = new Point(4, 22);
            tpWeeklyTimers.Name = "tpWeeklyTimers";
            tpWeeklyTimers.Padding = new Padding(3);
            tpWeeklyTimers.Size = new Size(256, 206);
            tpWeeklyTimers.TabIndex = 1;
            tpWeeklyTimers.Text = "Timers";
            tpWeeklyTimers.UseVisualStyleBackColor = true;
            // 
            // lbWeeklyTimers
            // 
            lbWeeklyTimers.FormattingEnabled = true;
            lbWeeklyTimers.ItemHeight = 13;
            lbWeeklyTimers.Location = new Point(1, 3);
            lbWeeklyTimers.Name = "lbWeeklyTimers";
            lbWeeklyTimers.Size = new Size(252, 199);
            lbWeeklyTimers.TabIndex = 37;
            // 
            // tcToday
            // 
            tcToday.Controls.Add(Sets);
            tcToday.Controls.Add(Timers);
            tcToday.Location = new Point(6, 295);
            tcToday.Name = "tcToday";
            tcToday.SelectedIndex = 0;
            tcToday.Size = new Size(264, 232);
            tcToday.TabIndex = 38;
            // 
            // Sets
            // 
            Sets.Controls.Add(lbPomodoroSets);
            Sets.Location = new Point(4, 22);
            Sets.Name = "Sets";
            Sets.Padding = new Padding(3);
            Sets.Size = new Size(256, 206);
            Sets.TabIndex = 0;
            Sets.Text = "Sets";
            Sets.UseVisualStyleBackColor = true;
            // 
            // lbPomodoroSets
            // 
            lbPomodoroSets.FormattingEnabled = true;
            lbPomodoroSets.ItemHeight = 13;
            lbPomodoroSets.Location = new Point(1, 3);
            lbPomodoroSets.Name = "lbPomodoroSets";
            lbPomodoroSets.Size = new Size(252, 199);
            lbPomodoroSets.TabIndex = 0;
            // 
            // Timers
            // 
            Timers.Controls.Add(lbTodayTimers);
            Timers.Location = new Point(4, 22);
            Timers.Name = "Timers";
            Timers.Padding = new Padding(3);
            Timers.Size = new Size(256, 206);
            Timers.TabIndex = 1;
            Timers.Text = "Timers";
            Timers.UseVisualStyleBackColor = true;
            // 
            // lbTodayTimers
            // 
            lbTodayTimers.FormattingEnabled = true;
            lbTodayTimers.ItemHeight = 13;
            lbTodayTimers.Location = new Point(1, 3);
            lbTodayTimers.Name = "lbTodayTimers";
            lbTodayTimers.Size = new Size(252, 199);
            lbTodayTimers.TabIndex = 37;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Location = new Point(6, 278);
            label5.Name = "label5";
            label5.Size = new Size(67, 13);
            label5.TabIndex = 36;
            label5.Text = "today";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Location = new Point(6, 25);
            label4.Name = "label4";
            label4.Size = new Size(103, 13);
            label4.TabIndex = 35;
            label4.Text = "this weak";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Location = new Point(11, 535);
            label3.Name = "label3";
            label3.Size = new Size(80, 13);
            label3.TabIndex = 34;
            label3.Text = "Streak:";
            // 
            // lbTimer
            // 
            lbTimer.AutoSize = true;
            lbTimer.Font = new Font("Silkscreen", 72F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbTimer.Location = new Point(46, 162);
            lbTimer.Name = "lbTimer";
            lbTimer.Size = new Size(418, 105);
            lbTimer.TabIndex = 17;
            lbTimer.Text = "00:05";
            lbTimer.Click += BtnSettings_Click;
            // 
            // lbNextCounterName
            // 
            lbNextCounterName.AutoSize = true;
            lbNextCounterName.Font = new Font("Silkscreen", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbNextCounterName.Location = new Point(275, 289);
            lbNextCounterName.Name = "lbNextCounterName";
            lbNextCounterName.Size = new Size(135, 15);
            lbNextCounterName.TabIndex = 18;
            lbNextCounterName.Text = "Short Break:";
            // 
            // lbNextCounterValue
            // 
            lbNextCounterValue.AutoSize = true;
            lbNextCounterValue.Font = new Font("Silkscreen", 25.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbNextCounterValue.Location = new Point(189, 305);
            lbNextCounterValue.Name = "lbNextCounterValue";
            lbNextCounterValue.Size = new Size(120, 39);
            lbNextCounterValue.TabIndex = 19;
            lbNextCounterValue.Text = "5:00";
            // 
            // timeToBox
            // 
            timeToBox.BackColor = Color.Transparent;
            timeToBox.Controls.Add(gbDevbox);
            timeToBox.Controls.Add(label2);
            timeToBox.Controls.Add(lbLapCounter);
            timeToBox.Controls.Add(lbLap);
            timeToBox.Controls.Add(cbxFocusRoute);
            timeToBox.Controls.Add(label1);
            timeToBox.Controls.Add(btnTimeAdd);
            timeToBox.Controls.Add(btnSettings);
            timeToBox.Controls.Add(btnStartStop);
            timeToBox.Controls.Add(lbNextCounterValue);
            timeToBox.Controls.Add(lbNextCounterName);
            timeToBox.Controls.Add(lbTimer);
            timeToBox.Controls.Add(startButton);
            timeToBox.Font = new Font("Silkscreen", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            timeToBox.Location = new Point(321, 12);
            timeToBox.Name = "timeToBox";
            timeToBox.Size = new Size(510, 580);
            timeToBox.TabIndex = 21;
            timeToBox.TabStop = false;
            timeToBox.Text = " ";
            // 
            // gbDevbox
            // 
            gbDevbox.Controls.Add(nudLvl);
            gbDevbox.Controls.Add(nudHp);
            gbDevbox.Controls.Add(nudXp);
            gbDevbox.Controls.Add(label9);
            gbDevbox.Controls.Add(label11);
            gbDevbox.Controls.Add(label10);
            gbDevbox.Location = new Point(6, 478);
            gbDevbox.Name = "gbDevbox";
            gbDevbox.Size = new Size(498, 96);
            gbDevbox.TabIndex = 36;
            gbDevbox.TabStop = false;
            gbDevbox.Text = "Devbox";
            // 
            // nudLvl
            // 
            nudLvl.Location = new Point(367, 43);
            nudLvl.Name = "nudLvl";
            nudLvl.Size = new Size(91, 22);
            nudLvl.TabIndex = 42;
            nudLvl.ValueChanged += nudLvl_ValueChanged;
            // 
            // nudHp
            // 
            nudHp.Location = new Point(212, 44);
            nudHp.Name = "nudHp";
            nudHp.Size = new Size(91, 22);
            nudHp.TabIndex = 41;
            nudHp.ValueChanged += nudHp_ValueChanged;
            // 
            // nudXp
            // 
            nudXp.Location = new Point(78, 43);
            nudXp.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudXp.Name = "nudXp";
            nudXp.Size = new Size(91, 22);
            nudXp.TabIndex = 40;
            nudXp.ValueChanged += nudXp_ValueChanged;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Silkscreen", 9F, FontStyle.Bold);
            label9.Location = new Point(320, 45);
            label9.Name = "label9";
            label9.Size = new Size(41, 13);
            label9.TabIndex = 39;
            label9.Text = "lvl";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = Color.Transparent;
            label11.Font = new Font("Silkscreen", 9F, FontStyle.Bold);
            label11.Location = new Point(39, 45);
            label11.Name = "label11";
            label11.Size = new Size(33, 13);
            label11.TabIndex = 37;
            label11.Text = "xp";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.Transparent;
            label10.Font = new Font("Silkscreen", 9F, FontStyle.Bold);
            label10.Location = new Point(175, 45);
            label10.Name = "label10";
            label10.Size = new Size(31, 13);
            label10.TabIndex = 38;
            label10.Text = "hp";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Silkscreen", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(138, 289);
            label2.Name = "label2";
            label2.Size = new Size(133, 15);
            label2.TabIndex = 35;
            label2.Text = "Next will be";
            // 
            // lbLapCounter
            // 
            lbLapCounter.AutoSize = true;
            lbLapCounter.Font = new Font("Silkscreen", 25.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbLapCounter.Location = new Point(189, 365);
            lbLapCounter.Name = "lbLapCounter";
            lbLapCounter.Size = new Size(43, 39);
            lbLapCounter.TabIndex = 34;
            lbLapCounter.Text = "1";
            // 
            // lbLap
            // 
            lbLap.AutoSize = true;
            lbLap.Font = new Font("Silkscreen", 9F);
            lbLap.Location = new Point(139, 351);
            lbLap.Name = "lbLap";
            lbLap.Size = new Size(42, 13);
            lbLap.TabIndex = 33;
            lbLap.Text = "lap:";
            // 
            // cbxFocusRoute
            // 
            cbxFocusRoute.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxFocusRoute.Location = new Point(188, 78);
            cbxFocusRoute.Name = "cbxFocusRoute";
            cbxFocusRoute.Size = new Size(151, 21);
            cbxFocusRoute.TabIndex = 31;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Silkscreen", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(32, 80);
            label1.Name = "label1";
            label1.Size = new Size(133, 15);
            label1.TabIndex = 28;
            label1.Text = "Focus route:";
            // 
            // btnTimeAdd
            // 
            btnTimeAdd.Font = new Font("Silkscreen", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnTimeAdd.Location = new Point(294, 443);
            btnTimeAdd.Name = "btnTimeAdd";
            btnTimeAdd.Size = new Size(45, 29);
            btnTimeAdd.TabIndex = 27;
            btnTimeAdd.Text = "+5";
            btnTimeAdd.UseVisualStyleBackColor = true;
            btnTimeAdd.Click += BtnTimeAdd_Click;
            // 
            // btnSettings
            // 
            btnSettings.Font = new Font("Silkscreen", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSettings.Location = new Point(447, 22);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new Size(48, 29);
            btnSettings.TabIndex = 26;
            btnSettings.Text = "set";
            btnSettings.UseVisualStyleBackColor = true;
            btnSettings.Click += BtnSettings_Click;
            // 
            // btnStartStop
            // 
            btnStartStop.Font = new Font("Silkscreen", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnStartStop.Location = new Point(177, 443);
            btnStartStop.Name = "btnStartStop";
            btnStartStop.Size = new Size(94, 29);
            btnStartStop.TabIndex = 21;
            btnStartStop.Text = "START";
            btnStartStop.UseVisualStyleBackColor = true;
            btnStartStop.Click += BtnStartStop_Click;
            // 
            // groupBox4
            // 
            groupBox4.BackColor = Color.BlanchedAlmond;
            groupBox4.Controls.Add(hpProgressBar);
            groupBox4.Controls.Add(lvlProgressBar);
            groupBox4.Controls.Add(lLvlValue);
            groupBox4.Controls.Add(lHpValue);
            groupBox4.Controls.Add(xpProgressBar);
            groupBox4.Controls.Add(lXpValue);
            groupBox4.Controls.Add(lvlLabel);
            groupBox4.Controls.Add(hpLabel);
            groupBox4.Controls.Add(xpLabel);
            groupBox4.Font = new Font("Silkscreen", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox4.Location = new Point(23, 478);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(276, 114);
            groupBox4.TabIndex = 25;
            groupBox4.TabStop = false;
            groupBox4.Tag = "BackgroundLight";
            groupBox4.Text = "stats";
            // 
            // lLvlValue
            // 
            lLvlValue.BackColor = Color.Transparent;
            lLvlValue.Font = new Font("Silkscreen", 5F, FontStyle.Bold);
            lLvlValue.Location = new Point(116, 82);
            lLvlValue.Name = "lLvlValue";
            lLvlValue.Size = new Size(80, 8);
            lLvlValue.TabIndex = 36;
            lLvlValue.Text = "100 / 100";
            lLvlValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lHpValue
            // 
            lHpValue.BackColor = Color.Transparent;
            lHpValue.Font = new Font("Silkscreen", 5F, FontStyle.Bold);
            lHpValue.Location = new Point(116, 52);
            lHpValue.Name = "lHpValue";
            lHpValue.Size = new Size(80, 8);
            lHpValue.TabIndex = 35;
            lHpValue.Text = "100 / 100";
            lHpValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lXpValue
            // 
            lXpValue.BackColor = Color.Transparent;
            lXpValue.Font = new Font("Silkscreen", 5F, FontStyle.Bold);
            lXpValue.Location = new Point(116, 22);
            lXpValue.Name = "lXpValue";
            lXpValue.Size = new Size(80, 8);
            lXpValue.TabIndex = 33;
            lXpValue.Text = "1000 / 1000";
            lXpValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbChrctrName
            // 
            lbChrctrName.Font = new Font("Silkscreen", 15F, FontStyle.Bold);
            lbChrctrName.Location = new Point(1, 388);
            lbChrctrName.Name = "lbChrctrName";
            lbChrctrName.Size = new Size(272, 22);
            lbChrctrName.TabIndex = 32;
            lbChrctrName.Text = "character name";
            lbChrctrName.TextAlign = ContentAlignment.TopCenter;
            // 
            // pCharacter
            // 
            pCharacter.BackColor = Color.BlanchedAlmond;
            pCharacter.Controls.Add(lDeadEyes);
            pCharacter.Controls.Add(label7);
            pCharacter.Controls.Add(label6);
            pCharacter.Controls.Add(lbChrctrName);
            pCharacter.Controls.Add(pbCharacter);
            pCharacter.Font = new Font("Silkscreen", 9F, FontStyle.Bold);
            pCharacter.Location = new Point(23, 18);
            pCharacter.Name = "pCharacter";
            pCharacter.Size = new Size(275, 434);
            pCharacter.TabIndex = 26;
            pCharacter.Tag = "BackgroundLight";
            // 
            // lDeadEyes
            // 
            lDeadEyes.BackColor = Color.FromArgb(250, 193, 155);
            lDeadEyes.Font = new Font("Silkscreen", 32F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lDeadEyes.Location = new Point(95, 174);
            lDeadEyes.Name = "lDeadEyes";
            lDeadEyes.Size = new Size(110, 47);
            lDeadEyes.TabIndex = 35;
            lDeadEyes.Text = "XX";
            lDeadEyes.TextAlign = ContentAlignment.TopRight;
            lDeadEyes.Visible = false;
            // 
            // label7
            // 
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Silkscreen", 8F, FontStyle.Bold);
            label7.ForeColor = Color.Tomato;
            label7.Location = new Point(0, 49);
            label7.Name = "label7";
            label7.Size = new Size(272, 19);
            label7.TabIndex = 34;
            label7.Text = "TIME TO CLOCK IN";
            label7.TextAlign = ContentAlignment.TopCenter;
            // 
            // label6
            // 
            label6.Font = new Font("Silkscreen", 20F, FontStyle.Bold);
            label6.Location = new Point(0, 20);
            label6.Name = "label6";
            label6.Size = new Size(272, 29);
            label6.TabIndex = 33;
            label6.Text = "ClockIn";
            label6.TextAlign = ContentAlignment.TopCenter;
            // 
            // gbSpeech
            // 
            gbSpeech.BackColor = Color.SeaShell;
            gbSpeech.Controls.Add(btnCloseSpeech);
            gbSpeech.Controls.Add(lbNotification);
            gbSpeech.Font = new Font("Silkscreen", 9F, FontStyle.Bold);
            gbSpeech.Location = new Point(245, 65);
            gbSpeech.Name = "gbSpeech";
            gbSpeech.Size = new Size(525, 106);
            gbSpeech.TabIndex = 27;
            gbSpeech.TabStop = false;
            gbSpeech.Text = "Hey!";
            gbSpeech.Visible = false;
            // 
            // lbNotification
            // 
            lbNotification.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lbNotification.AutoSize = true;
            lbNotification.Font = new Font("Silkscreen", 15F, FontStyle.Bold);
            lbNotification.Location = new Point(17, 24);
            lbNotification.MaximumSize = new Size(485, 50);
            lbNotification.MinimumSize = new Size(485, 50);
            lbNotification.Name = "lbNotification";
            lbNotification.Size = new Size(485, 50);
            lbNotification.TabIndex = 33;
            lbNotification.Text = "character name";
            lbNotification.TextAlign = ContentAlignment.TopCenter;
            // 
            // btnCloseSpeech
            // 
            btnCloseSpeech.Font = new Font("Silkscreen", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCloseSpeech.Location = new Point(449, 71);
            btnCloseSpeech.Name = "btnCloseSpeech";
            btnCloseSpeech.Size = new Size(70, 29);
            btnCloseSpeech.TabIndex = 34;
            btnCloseSpeech.Text = "close";
            btnCloseSpeech.UseVisualStyleBackColor = true;
            btnCloseSpeech.Click += btnCloseSpeech_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Tan;
            ClientSize = new Size(1154, 612);
            Controls.Add(gbSpeech);
            Controls.Add(pCharacter);
            Controls.Add(groupBox4);
            Controls.Add(reportBox);
            Controls.Add(timeToBox);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Tag = "BakcgroundDark";
            Text = "CLockIn";
            Activated += MainForm_Activated;
            FormClosing += MainForm_FormClosing;
            ((System.ComponentModel.ISupportInitialize)pbCharacter).EndInit();
            reportBox.ResumeLayout(false);
            reportBox.PerformLayout();
            tabControl1.ResumeLayout(false);
            tpWeeklySets.ResumeLayout(false);
            tpWeeklyTimers.ResumeLayout(false);
            tcToday.ResumeLayout(false);
            Sets.ResumeLayout(false);
            Timers.ResumeLayout(false);
            timeToBox.ResumeLayout(false);
            timeToBox.PerformLayout();
            gbDevbox.ResumeLayout(false);
            gbDevbox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudLvl).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudHp).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudXp).EndInit();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            pCharacter.ResumeLayout(false);
            gbSpeech.ResumeLayout(false);
            gbSpeech.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Label xpLabel;
        private Label hpLabel;
        private Label lvlLabel;
        private ProgressBar lvlProgressBar;
        private ProgressBar xpProgressBar;
        private ProgressBar hpProgressBar;
        private Label label5;
        private Button btnStartStop;
        private PictureBox pbCharacter;
        private GroupBox groupBox1;
        private Label lLvlValue;
        private Label lbNextCounterName;
        private Label lbNextCounterValue;
        private Button button3;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private Button startButton;
        private GroupBox reportBox;
        private GroupBox timeToBox;
        private Button btnSettings;
        private GroupBox groupBox4;
        private Label label1;
        private Label lNameLabel;
        private ComboBox cbxFocusRoute;
        public Label lbTimer;
        public Label lbChrctrName;
        private Label lbLap;
        private Label label4;
        private Label label3;
        private Label lbLapCounter;
        private Label label2;
        private ListBox lbTodayTimers;
        private TabControl tcToday;
        private TabPage Sets;
        private TabPage Timers;
        private ListBox lbPomodoroSets;
        private TabControl tabControl1;
        private TabPage tpWeeklySets;
        private ListBox lbWeeklyPomodoroSets;
        private TabPage tpWeeklyTimers;
        private ListBox lbWeeklyTimers;
        private Label lStreakCounter;
        private Label lXpValue;
        private Label lHpValue;
        private Panel pCharacter;
        public Label label6;
        private Label lDeathCounterValue;
        private Label label8;
        private Label lCharts;
        public Label label7;
        public Label lDeadEyes;
        private Button btnTimeAdd;
        private GroupBox gbDevbox;
        private Label label9;
        private Label label11;
        private Label label10;
        private NumericUpDown nudLvl;
        private NumericUpDown nudHp;
        private NumericUpDown nudXp;
        private GroupBox gbSpeech;
        public Label lbNotification;
        private Button btnCloseSpeech;
    }
}