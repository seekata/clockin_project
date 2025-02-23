namespace ClockinProject.Forms
{
    partial class SettingsForm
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
            bxSettings = new GroupBox();
            gbCharacterSettings = new GroupBox();
            pHairOptions = new Panel();
            rbBrownHair = new RadioButton();
            rbBlackHair = new RadioButton();
            rbBlondHair = new RadioButton();
            rbRedHair = new RadioButton();
            pShirtOptions = new Panel();
            rbShirtRed = new RadioButton();
            rbShirtGreen = new RadioButton();
            rbShirtBlue = new RadioButton();
            lbShirt = new Label();
            lbHair = new Label();
            tbChrctrName = new TextBox();
            lbCharName = new Label();
            bxFocusSettings = new GroupBox();
            lvFocusRoute = new ListView();
            lbNewRoute = new Label();
            tbFocusRoute = new TextBox();
            btnAddFocusRoute = new Button();
            groupBox1 = new GroupBox();
            pBackgroundOptions = new Panel();
            rbPinkBackground = new RadioButton();
            rbTanBackground = new RadioButton();
            rbBlueBackground = new RadioButton();
            label1 = new Label();
            label5 = new Label();
            lbRepeat = new Label();
            bxTimer = new GroupBox();
            tbxLongBreakSet = new MaskedTextBox();
            lbPomodoro = new Label();
            tbxPomodoroSet = new MaskedTextBox();
            tbxShortBreakSet = new MaskedTextBox();
            lbLBreak = new Label();
            lbSBreak = new Label();
            bxSettings.SuspendLayout();
            gbCharacterSettings.SuspendLayout();
            pHairOptions.SuspendLayout();
            pShirtOptions.SuspendLayout();
            bxFocusSettings.SuspendLayout();
            groupBox1.SuspendLayout();
            pBackgroundOptions.SuspendLayout();
            bxTimer.SuspendLayout();
            SuspendLayout();
            // 
            // bxSettings
            // 
            bxSettings.BackColor = Color.Transparent;
            bxSettings.Controls.Add(gbCharacterSettings);
            bxSettings.Controls.Add(bxFocusSettings);
            bxSettings.Controls.Add(groupBox1);
            bxSettings.Controls.Add(label5);
            bxSettings.Controls.Add(lbRepeat);
            bxSettings.Controls.Add(bxTimer);
            bxSettings.Font = new Font("Silkscreen", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bxSettings.Location = new Point(0, 0);
            bxSettings.Name = "bxSettings";
            bxSettings.Size = new Size(425, 571);
            bxSettings.TabIndex = 20;
            bxSettings.TabStop = false;
            bxSettings.Text = "Settings";
            // 
            // gbCharacterSettings
            // 
            gbCharacterSettings.BackColor = Color.Transparent;
            gbCharacterSettings.Controls.Add(pHairOptions);
            gbCharacterSettings.Controls.Add(pShirtOptions);
            gbCharacterSettings.Controls.Add(lbShirt);
            gbCharacterSettings.Controls.Add(lbHair);
            gbCharacterSettings.Controls.Add(tbChrctrName);
            gbCharacterSettings.Controls.Add(lbCharName);
            gbCharacterSettings.Location = new Point(6, 317);
            gbCharacterSettings.Name = "gbCharacterSettings";
            gbCharacterSettings.Size = new Size(413, 142);
            gbCharacterSettings.TabIndex = 40;
            gbCharacterSettings.TabStop = false;
            gbCharacterSettings.Text = "character";
            // 
            // pHairOptions
            // 
            pHairOptions.BackColor = Color.Transparent;
            pHairOptions.Controls.Add(rbBrownHair);
            pHairOptions.Controls.Add(rbBlackHair);
            pHairOptions.Controls.Add(rbBlondHair);
            pHairOptions.Controls.Add(rbRedHair);
            pHairOptions.Location = new Point(143, 51);
            pHairOptions.Name = "pHairOptions";
            pHairOptions.Size = new Size(250, 49);
            pHairOptions.TabIndex = 49;
            // 
            // rbBrownHair
            // 
            rbBrownHair.AutoSize = true;
            rbBrownHair.BackColor = Color.Transparent;
            rbBrownHair.Location = new Point(3, 3);
            rbBrownHair.Name = "rbBrownHair";
            rbBrownHair.Size = new Size(87, 17);
            rbBrownHair.TabIndex = 43;
            rbBrownHair.Tag = "Brown";
            rbBrownHair.Text = "Brown";
            rbBrownHair.UseVisualStyleBackColor = false;
            rbBrownHair.CheckedChanged += HairOption_CheckedChanged;
            // 
            // rbBlackHair
            // 
            rbBlackHair.AutoSize = true;
            rbBlackHair.BackColor = Color.Transparent;
            rbBlackHair.Location = new Point(3, 26);
            rbBlackHair.Name = "rbBlackHair";
            rbBlackHair.Size = new Size(81, 17);
            rbBlackHair.TabIndex = 40;
            rbBlackHair.Tag = "Black";
            rbBlackHair.Text = "black";
            rbBlackHair.UseVisualStyleBackColor = false;
            rbBlackHair.CheckedChanged += HairOption_CheckedChanged;
            // 
            // rbBlondHair
            // 
            rbBlondHair.AutoSize = true;
            rbBlondHair.BackColor = Color.Transparent;
            rbBlondHair.Location = new Point(120, 3);
            rbBlondHair.Name = "rbBlondHair";
            rbBlondHair.Size = new Size(83, 17);
            rbBlondHair.TabIndex = 41;
            rbBlondHair.Tag = "Blond";
            rbBlondHair.Text = "Blond";
            rbBlondHair.UseVisualStyleBackColor = false;
            rbBlondHair.CheckedChanged += HairOption_CheckedChanged;
            // 
            // rbRedHair
            // 
            rbRedHair.AutoSize = true;
            rbRedHair.BackColor = Color.Transparent;
            rbRedHair.Location = new Point(120, 26);
            rbRedHair.Name = "rbRedHair";
            rbRedHair.Size = new Size(59, 17);
            rbRedHair.TabIndex = 42;
            rbRedHair.Tag = "Red";
            rbRedHair.Text = "Red";
            rbRedHair.UseVisualStyleBackColor = false;
            rbRedHair.CheckedChanged += HairOption_CheckedChanged;
            // 
            // pShirtOptions
            // 
            pShirtOptions.Controls.Add(rbShirtRed);
            pShirtOptions.Controls.Add(rbShirtGreen);
            pShirtOptions.Controls.Add(rbShirtBlue);
            pShirtOptions.Location = new Point(143, 106);
            pShirtOptions.Name = "pShirtOptions";
            pShirtOptions.Size = new Size(250, 30);
            pShirtOptions.TabIndex = 48;
            // 
            // rbShirtRed
            // 
            rbShirtRed.AutoSize = true;
            rbShirtRed.BackColor = Color.Transparent;
            rbShirtRed.Location = new Point(4, 3);
            rbShirtRed.Name = "rbShirtRed";
            rbShirtRed.Size = new Size(59, 17);
            rbShirtRed.TabIndex = 45;
            rbShirtRed.Tag = "Red";
            rbShirtRed.Text = "Red";
            rbShirtRed.UseVisualStyleBackColor = false;
            rbShirtRed.CheckedChanged += ShirtOption_CheckedChanged;
            // 
            // rbShirtGreen
            // 
            rbShirtGreen.AutoSize = true;
            rbShirtGreen.BackColor = Color.Transparent;
            rbShirtGreen.Location = new Point(80, 3);
            rbShirtGreen.Name = "rbShirtGreen";
            rbShirtGreen.Size = new Size(81, 17);
            rbShirtGreen.TabIndex = 47;
            rbShirtGreen.Tag = "Green";
            rbShirtGreen.Text = "Green";
            rbShirtGreen.UseVisualStyleBackColor = false;
            rbShirtGreen.CheckedChanged += ShirtOption_CheckedChanged;
            // 
            // rbShirtBlue
            // 
            rbShirtBlue.AutoSize = true;
            rbShirtBlue.BackColor = Color.Transparent;
            rbShirtBlue.Location = new Point(167, 3);
            rbShirtBlue.Name = "rbShirtBlue";
            rbShirtBlue.Size = new Size(68, 17);
            rbShirtBlue.TabIndex = 46;
            rbShirtBlue.Tag = "Blue";
            rbShirtBlue.Text = "Blue";
            rbShirtBlue.UseVisualStyleBackColor = false;
            rbShirtBlue.CheckedChanged += ShirtOption_CheckedChanged;
            // 
            // lbShirt
            // 
            lbShirt.AutoSize = true;
            lbShirt.Location = new Point(14, 113);
            lbShirt.Name = "lbShirt";
            lbShirt.Size = new Size(54, 13);
            lbShirt.TabIndex = 44;
            lbShirt.Text = "shirt";
            // 
            // lbHair
            // 
            lbHair.AutoSize = true;
            lbHair.Location = new Point(15, 56);
            lbHair.Name = "lbHair";
            lbHair.Size = new Size(45, 13);
            lbHair.TabIndex = 37;
            lbHair.Text = "hair";
            // 
            // tbChrctrName
            // 
            tbChrctrName.Font = new Font("Silkscreen", 9F);
            tbChrctrName.Location = new Point(145, 23);
            tbChrctrName.Name = "tbChrctrName";
            tbChrctrName.Size = new Size(120, 22);
            tbChrctrName.TabIndex = 36;
            tbChrctrName.TextChanged += tbChrctrName_TextChanged;
            // 
            // lbCharName
            // 
            lbCharName.AutoSize = true;
            lbCharName.Location = new Point(15, 24);
            lbCharName.Name = "lbCharName";
            lbCharName.Size = new Size(53, 13);
            lbCharName.TabIndex = 35;
            lbCharName.Text = "name";
            // 
            // bxFocusSettings
            // 
            bxFocusSettings.BackColor = Color.Transparent;
            bxFocusSettings.Controls.Add(lvFocusRoute);
            bxFocusSettings.Controls.Add(lbNewRoute);
            bxFocusSettings.Controls.Add(tbFocusRoute);
            bxFocusSettings.Controls.Add(btnAddFocusRoute);
            bxFocusSettings.Location = new Point(6, 124);
            bxFocusSettings.Name = "bxFocusSettings";
            bxFocusSettings.Size = new Size(413, 173);
            bxFocusSettings.TabIndex = 21;
            bxFocusSettings.TabStop = false;
            bxFocusSettings.Text = "Focus routes";
            // 
            // lvFocusRoute
            // 
            lvFocusRoute.Location = new Point(15, 53);
            lvFocusRoute.Name = "lvFocusRoute";
            lvFocusRoute.Size = new Size(378, 98);
            lvFocusRoute.TabIndex = 27;
            lvFocusRoute.UseCompatibleStateImageBehavior = false;
            lvFocusRoute.View = View.List;
            lvFocusRoute.DoubleClick += lvFocusRoute_DoubleClick;
            // 
            // lbNewRoute
            // 
            lbNewRoute.AutoSize = true;
            lbNewRoute.Location = new Point(15, 28);
            lbNewRoute.Name = "lbNewRoute";
            lbNewRoute.Size = new Size(100, 13);
            lbNewRoute.TabIndex = 25;
            lbNewRoute.Text = "New route";
            lbNewRoute.Click += lbNewRoute_Click;
            // 
            // tbFocusRoute
            // 
            tbFocusRoute.Location = new Point(177, 25);
            tbFocusRoute.Name = "tbFocusRoute";
            tbFocusRoute.Size = new Size(120, 22);
            tbFocusRoute.TabIndex = 24;
            tbFocusRoute.KeyDown += tbFocusRoute_KeyPress;
            // 
            // btnAddFocusRoute
            // 
            btnAddFocusRoute.Location = new Point(315, 25);
            btnAddFocusRoute.Name = "btnAddFocusRoute";
            btnAddFocusRoute.Size = new Size(78, 22);
            btnAddFocusRoute.TabIndex = 21;
            btnAddFocusRoute.Text = "add";
            btnAddFocusRoute.UseVisualStyleBackColor = true;
            btnAddFocusRoute.Click += btnAddFocusRoute_Click;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Transparent;
            groupBox1.Controls.Add(pBackgroundOptions);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(6, 479);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(413, 61);
            groupBox1.TabIndex = 33;
            groupBox1.TabStop = false;
            groupBox1.Text = "costumize";
            // 
            // pBackgroundOptions
            // 
            pBackgroundOptions.BackColor = Color.Transparent;
            pBackgroundOptions.Controls.Add(rbPinkBackground);
            pBackgroundOptions.Controls.Add(rbTanBackground);
            pBackgroundOptions.Controls.Add(rbBlueBackground);
            pBackgroundOptions.Location = new Point(141, 22);
            pBackgroundOptions.Name = "pBackgroundOptions";
            pBackgroundOptions.Size = new Size(250, 23);
            pBackgroundOptions.TabIndex = 40;
            // 
            // rbPinkBackground
            // 
            rbPinkBackground.AutoSize = true;
            rbPinkBackground.BackColor = Color.Transparent;
            rbPinkBackground.Location = new Point(5, 3);
            rbPinkBackground.Name = "rbPinkBackground";
            rbPinkBackground.Size = new Size(68, 17);
            rbPinkBackground.TabIndex = 38;
            rbPinkBackground.TabStop = true;
            rbPinkBackground.Tag = "Pink";
            rbPinkBackground.Text = "Pink";
            rbPinkBackground.UseVisualStyleBackColor = false;
            rbPinkBackground.CheckedChanged += BackgroundOption_CheckedChanged;
            // 
            // rbTanBackground
            // 
            rbTanBackground.AutoSize = true;
            rbTanBackground.BackColor = Color.Transparent;
            rbTanBackground.Location = new Point(168, 3);
            rbTanBackground.Name = "rbTanBackground";
            rbTanBackground.Size = new Size(61, 17);
            rbTanBackground.TabIndex = 39;
            rbTanBackground.TabStop = true;
            rbTanBackground.Tag = "Tan";
            rbTanBackground.Text = "Tan";
            rbTanBackground.UseVisualStyleBackColor = false;
            rbTanBackground.CheckedChanged += BackgroundOption_CheckedChanged;
            // 
            // rbBlueBackground
            // 
            rbBlueBackground.AutoSize = true;
            rbBlueBackground.BackColor = Color.Transparent;
            rbBlueBackground.Location = new Point(81, 3);
            rbBlueBackground.Name = "rbBlueBackground";
            rbBlueBackground.Size = new Size(68, 17);
            rbBlueBackground.TabIndex = 37;
            rbBlueBackground.TabStop = true;
            rbBlueBackground.Tag = "Blue";
            rbBlueBackground.Text = "Blue";
            rbBlueBackground.UseVisualStyleBackColor = false;
            rbBlueBackground.CheckedChanged += BackgroundOption_CheckedChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(16, 28);
            label1.Name = "label1";
            label1.Size = new Size(119, 13);
            label1.TabIndex = 34;
            label1.Text = "background";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(77, 194);
            label5.Name = "label5";
            label5.Size = new Size(0, 13);
            label5.TabIndex = 27;
            // 
            // lbRepeat
            // 
            lbRepeat.AutoSize = true;
            lbRepeat.Location = new Point(43, 181);
            lbRepeat.Name = "lbRepeat";
            lbRepeat.Size = new Size(0, 13);
            lbRepeat.TabIndex = 23;
            // 
            // bxTimer
            // 
            bxTimer.BackColor = Color.Transparent;
            bxTimer.Controls.Add(tbxLongBreakSet);
            bxTimer.Controls.Add(lbPomodoro);
            bxTimer.Controls.Add(tbxPomodoroSet);
            bxTimer.Controls.Add(tbxShortBreakSet);
            bxTimer.Controls.Add(lbLBreak);
            bxTimer.Controls.Add(lbSBreak);
            bxTimer.Location = new Point(6, 21);
            bxTimer.Name = "bxTimer";
            bxTimer.Size = new Size(413, 86);
            bxTimer.TabIndex = 31;
            bxTimer.TabStop = false;
            bxTimer.Text = "Timer";
            // 
            // tbxLongBreakSet
            // 
            tbxLongBreakSet.Font = new Font("Silkscreen", 9F);
            tbxLongBreakSet.Location = new Point(303, 43);
            tbxLongBreakSet.Mask = "00:00";
            tbxLongBreakSet.Name = "tbxLongBreakSet";
            tbxLongBreakSet.Size = new Size(63, 22);
            tbxLongBreakSet.TabIndex = 38;
            tbxLongBreakSet.Text = "1500";
            tbxLongBreakSet.TextAlign = HorizontalAlignment.Center;
            tbxLongBreakSet.ValidatingType = typeof(DateTime);
            tbxLongBreakSet.TextChanged += tbxLongBreakSet_TextChanged;
            // 
            // lbPomodoro
            // 
            lbPomodoro.AutoSize = true;
            lbPomodoro.Location = new Point(16, 27);
            lbPomodoro.Name = "lbPomodoro";
            lbPomodoro.Size = new Size(97, 13);
            lbPomodoro.TabIndex = 21;
            lbPomodoro.Text = "Pomodoro";
            // 
            // tbxPomodoroSet
            // 
            tbxPomodoroSet.Font = new Font("Silkscreen", 9F);
            tbxPomodoroSet.Location = new Point(31, 43);
            tbxPomodoroSet.Mask = "00:00";
            tbxPomodoroSet.Name = "tbxPomodoroSet";
            tbxPomodoroSet.Size = new Size(63, 22);
            tbxPomodoroSet.TabIndex = 36;
            tbxPomodoroSet.Text = "2500";
            tbxPomodoroSet.TextAlign = HorizontalAlignment.Center;
            tbxPomodoroSet.ValidatingType = typeof(DateTime);
            tbxPomodoroSet.MaskInputRejected += tbxPomodoroSet_MaskInputRejected;
            tbxPomodoroSet.TextChanged += tbxPomodoroSet_TextChanged;
            // 
            // tbxShortBreakSet
            // 
            tbxShortBreakSet.Font = new Font("Silkscreen", 9F);
            tbxShortBreakSet.Location = new Point(165, 43);
            tbxShortBreakSet.Mask = "00:00";
            tbxShortBreakSet.Name = "tbxShortBreakSet";
            tbxShortBreakSet.Size = new Size(63, 22);
            tbxShortBreakSet.TabIndex = 37;
            tbxShortBreakSet.Text = "0500";
            tbxShortBreakSet.TextAlign = HorizontalAlignment.Center;
            tbxShortBreakSet.ValidatingType = typeof(DateTime);
            tbxShortBreakSet.TextChanged += tbxShortBreakSet_TextChanged;
            // 
            // lbLBreak
            // 
            lbLBreak.AutoSize = true;
            lbLBreak.Location = new Point(280, 27);
            lbLBreak.Name = "lbLBreak";
            lbLBreak.Size = new Size(111, 13);
            lbLBreak.TabIndex = 0;
            lbLBreak.Text = "long break";
            // 
            // lbSBreak
            // 
            lbSBreak.AutoSize = true;
            lbSBreak.Location = new Point(138, 27);
            lbSBreak.Name = "lbSBreak";
            lbSBreak.Size = new Size(120, 13);
            lbSBreak.TabIndex = 22;
            lbSBreak.Text = "short break";
            // 
            // SettingsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Tan;
            ClientSize = new Size(422, 545);
            Controls.Add(bxSettings);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "SettingsForm";
            Text = "Settings";
            FormClosing += SettingsForm_FormClosing;
            bxSettings.ResumeLayout(false);
            bxSettings.PerformLayout();
            gbCharacterSettings.ResumeLayout(false);
            gbCharacterSettings.PerformLayout();
            pHairOptions.ResumeLayout(false);
            pHairOptions.PerformLayout();
            pShirtOptions.ResumeLayout(false);
            pShirtOptions.PerformLayout();
            bxFocusSettings.ResumeLayout(false);
            bxFocusSettings.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            pBackgroundOptions.ResumeLayout(false);
            pBackgroundOptions.PerformLayout();
            bxTimer.ResumeLayout(false);
            bxTimer.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private GroupBox bxSettings;
        private Label lbPomodoro;
        private Label lbSBreak;
        private Label lbLBreak;
        private Label label5;
        private Label lbRepeat;
        private GroupBox bxTimer;
        private GroupBox groupBox1;
        private Label label1;
        private GroupBox bxFocusSettings;
        private Button btnAddFocusRoute;
        private Label lbNewRoute;
        private TextBox tbFocusRoute;
        private ListView lvFocusRoute;
        private RadioButton rbTanBackground;
        private RadioButton rbPinkBackground;
        private RadioButton rbBlueBackground;
        private GroupBox gbCharacterSettings;
        private Label lbCharName;
        private RadioButton rbRedHair;
        private Label lbHair;
        private RadioButton rbBlondHair;
        private TextBox tbChrctrName;
        private RadioButton rbBlackHair;
        private RadioButton rbBrownHair;
        private Label lbShirt;
        public MaskedTextBox tbxPomodoroSet;
        public MaskedTextBox tbxLongBreakSet;
        public MaskedTextBox tbxShortBreakSet;
        private Panel pShirtOptions;
        private RadioButton rbShirtRed;
        private RadioButton rbShirtGreen;
        private RadioButton rbShirtBlue;
        private Panel pHairOptions;
        private Panel pBackgroundOptions;
    }
}