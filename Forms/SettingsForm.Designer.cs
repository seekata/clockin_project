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
            radioButton4 = new RadioButton();
            radioButton3 = new RadioButton();
            radioButton2 = new RadioButton();
            lbShirt = new Label();
            rbBrownHair = new RadioButton();
            rbRedHair = new RadioButton();
            lbHair = new Label();
            rbBlondHair = new RadioButton();
            tbChrctrName = new TextBox();
            rbBlackHair = new RadioButton();
            lbCharName = new Label();
            bxFocusSettings = new GroupBox();
            lvFocusRoute = new ListView();
            lbNewRoute = new Label();
            tbFocusRoute = new TextBox();
            btnAddFocusRoute = new Button();
            groupBox1 = new GroupBox();
            rbTanBackground = new RadioButton();
            rbPinkBackground = new RadioButton();
            rbBlueBackground = new RadioButton();
            lbPomoEndSound = new Label();
            label1 = new Label();
            label5 = new Label();
            lbRepeat = new Label();
            bxTimer = new GroupBox();
            radioButton1 = new RadioButton();
            tbxLongBreakSet = new MaskedTextBox();
            lbPomodoro = new Label();
            tbxPomodoroSet = new MaskedTextBox();
            tbxShortBreakSet = new MaskedTextBox();
            lbInterval = new Label();
            lbLBreak = new Label();
            lbSBreak = new Label();
            bxSettings.SuspendLayout();
            gbCharacterSettings.SuspendLayout();
            bxFocusSettings.SuspendLayout();
            groupBox1.SuspendLayout();
            bxTimer.SuspendLayout();
            SuspendLayout();
            // 
            // bxSettings
            // 
            bxSettings.BackColor = Color.Tan;
            bxSettings.Controls.Add(gbCharacterSettings);
            bxSettings.Controls.Add(bxFocusSettings);
            bxSettings.Controls.Add(groupBox1);
            bxSettings.Controls.Add(label5);
            bxSettings.Controls.Add(lbRepeat);
            bxSettings.Controls.Add(bxTimer);
            bxSettings.Font = new Font("Silkscreen", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bxSettings.Location = new Point(0, 0);
            bxSettings.Name = "bxSettings";
            bxSettings.Size = new Size(425, 620);
            bxSettings.TabIndex = 20;
            bxSettings.TabStop = false;
            bxSettings.Text = "Settings";
            // 
            // gbCharacterSettings
            // 
            gbCharacterSettings.Controls.Add(radioButton4);
            gbCharacterSettings.Controls.Add(radioButton3);
            gbCharacterSettings.Controls.Add(radioButton2);
            gbCharacterSettings.Controls.Add(lbShirt);
            gbCharacterSettings.Controls.Add(rbBrownHair);
            gbCharacterSettings.Controls.Add(rbRedHair);
            gbCharacterSettings.Controls.Add(lbHair);
            gbCharacterSettings.Controls.Add(rbBlondHair);
            gbCharacterSettings.Controls.Add(tbChrctrName);
            gbCharacterSettings.Controls.Add(rbBlackHair);
            gbCharacterSettings.Controls.Add(lbCharName);
            gbCharacterSettings.Location = new Point(6, 376);
            gbCharacterSettings.Name = "gbCharacterSettings";
            gbCharacterSettings.Size = new Size(413, 142);
            gbCharacterSettings.TabIndex = 40;
            gbCharacterSettings.TabStop = false;
            gbCharacterSettings.Text = "character";
            // 
            // radioButton4
            // 
            radioButton4.AutoSize = true;
            radioButton4.BackColor = Color.Tan;
            radioButton4.Location = new Point(238, 111);
            radioButton4.Name = "radioButton4";
            radioButton4.Size = new Size(81, 17);
            radioButton4.TabIndex = 47;
            radioButton4.Text = "green";
            radioButton4.UseVisualStyleBackColor = false;
            // 
            // radioButton3
            // 
            radioButton3.AutoSize = true;
            radioButton3.BackColor = Color.Tan;
            radioButton3.Location = new Point(325, 111);
            radioButton3.Name = "radioButton3";
            radioButton3.Size = new Size(68, 17);
            radioButton3.TabIndex = 46;
            radioButton3.Text = "blue";
            radioButton3.UseVisualStyleBackColor = false;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.BackColor = Color.Tan;
            radioButton2.Location = new Point(162, 111);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(59, 17);
            radioButton2.TabIndex = 45;
            radioButton2.Text = "red";
            radioButton2.UseVisualStyleBackColor = false;
            // 
            // lbShirt
            // 
            lbShirt.AutoSize = true;
            lbShirt.Location = new Point(30, 113);
            lbShirt.Name = "lbShirt";
            lbShirt.Size = new Size(54, 13);
            lbShirt.TabIndex = 44;
            lbShirt.Text = "shirt";
            // 
            // rbBrownHair
            // 
            rbBrownHair.AutoSize = true;
            rbBrownHair.Location = new Point(162, 54);
            rbBrownHair.Name = "rbBrownHair";
            rbBrownHair.Size = new Size(87, 17);
            rbBrownHair.TabIndex = 43;
            rbBrownHair.Text = "brown";
            rbBrownHair.UseVisualStyleBackColor = true;
            // 
            // rbRedHair
            // 
            rbRedHair.AutoSize = true;
            rbRedHair.Location = new Point(279, 77);
            rbRedHair.Name = "rbRedHair";
            rbRedHair.Size = new Size(59, 17);
            rbRedHair.TabIndex = 42;
            rbRedHair.Text = "red";
            rbRedHair.UseVisualStyleBackColor = true;
            // 
            // lbHair
            // 
            lbHair.AutoSize = true;
            lbHair.Location = new Point(31, 56);
            lbHair.Name = "lbHair";
            lbHair.Size = new Size(45, 13);
            lbHair.TabIndex = 37;
            lbHair.Text = "hair";
            // 
            // rbBlondHair
            // 
            rbBlondHair.AutoSize = true;
            rbBlondHair.BackColor = Color.Tan;
            rbBlondHair.Location = new Point(279, 54);
            rbBlondHair.Name = "rbBlondHair";
            rbBlondHair.Size = new Size(83, 17);
            rbBlondHair.TabIndex = 41;
            rbBlondHair.Text = "Blond";
            rbBlondHair.UseVisualStyleBackColor = false;
            // 
            // tbChrctrName
            // 
            tbChrctrName.Location = new Point(162, 21);
            tbChrctrName.Name = "tbChrctrName";
            tbChrctrName.Size = new Size(120, 22);
            tbChrctrName.TabIndex = 36;
            tbChrctrName.TextChanged += tbChrctrName_TextChanged;
            // 
            // rbBlackHair
            // 
            rbBlackHair.AutoSize = true;
            rbBlackHair.BackColor = Color.Tan;
            rbBlackHair.Location = new Point(162, 77);
            rbBlackHair.Name = "rbBlackHair";
            rbBlackHair.Size = new Size(81, 17);
            rbBlackHair.TabIndex = 40;
            rbBlackHair.Text = "black";
            rbBlackHair.UseVisualStyleBackColor = false;
            // 
            // lbCharName
            // 
            lbCharName.AutoSize = true;
            lbCharName.Location = new Point(31, 24);
            lbCharName.Name = "lbCharName";
            lbCharName.Size = new Size(53, 13);
            lbCharName.TabIndex = 35;
            lbCharName.Text = "name";
            // 
            // bxFocusSettings
            // 
            bxFocusSettings.BackColor = Color.Tan;
            bxFocusSettings.Controls.Add(lvFocusRoute);
            bxFocusSettings.Controls.Add(lbNewRoute);
            bxFocusSettings.Controls.Add(tbFocusRoute);
            bxFocusSettings.Controls.Add(btnAddFocusRoute);
            bxFocusSettings.Location = new Point(6, 197);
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
            btnAddFocusRoute.Location = new Point(303, 25);
            btnAddFocusRoute.Name = "btnAddFocusRoute";
            btnAddFocusRoute.Size = new Size(78, 22);
            btnAddFocusRoute.TabIndex = 21;
            btnAddFocusRoute.Text = "add";
            btnAddFocusRoute.UseVisualStyleBackColor = true;
            btnAddFocusRoute.Click += btnAddFocusRoute_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rbTanBackground);
            groupBox1.Controls.Add(rbPinkBackground);
            groupBox1.Controls.Add(rbBlueBackground);
            groupBox1.Controls.Add(lbPomoEndSound);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(6, 524);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(413, 84);
            groupBox1.TabIndex = 33;
            groupBox1.TabStop = false;
            groupBox1.Text = "costumize";
            // 
            // rbTanBackground
            // 
            rbTanBackground.AutoSize = true;
            rbTanBackground.Location = new Point(325, 27);
            rbTanBackground.Name = "rbTanBackground";
            rbTanBackground.Size = new Size(61, 17);
            rbTanBackground.TabIndex = 39;
            rbTanBackground.TabStop = true;
            rbTanBackground.Text = "Tan";
            rbTanBackground.UseVisualStyleBackColor = true;
            // 
            // rbPinkBackground
            // 
            rbPinkBackground.AutoSize = true;
            rbPinkBackground.BackColor = Color.Tan;
            rbPinkBackground.Location = new Point(162, 27);
            rbPinkBackground.Name = "rbPinkBackground";
            rbPinkBackground.Size = new Size(68, 17);
            rbPinkBackground.TabIndex = 38;
            rbPinkBackground.TabStop = true;
            rbPinkBackground.Text = "pink";
            rbPinkBackground.UseVisualStyleBackColor = false;
            // 
            // rbBlueBackground
            // 
            rbBlueBackground.AutoSize = true;
            rbBlueBackground.BackColor = Color.Tan;
            rbBlueBackground.Location = new Point(238, 27);
            rbBlueBackground.Name = "rbBlueBackground";
            rbBlueBackground.Size = new Size(68, 17);
            rbBlueBackground.TabIndex = 37;
            rbBlueBackground.TabStop = true;
            rbBlueBackground.Text = "blue";
            rbBlueBackground.UseVisualStyleBackColor = false;
            // 
            // lbPomoEndSound
            // 
            lbPomoEndSound.AutoSize = true;
            lbPomoEndSound.Location = new Point(31, 56);
            lbPomoEndSound.Name = "lbPomoEndSound";
            lbPomoEndSound.Size = new Size(64, 13);
            lbPomoEndSound.TabIndex = 36;
            lbPomoEndSound.Text = "sound";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(31, 27);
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
            bxTimer.Controls.Add(radioButton1);
            bxTimer.Controls.Add(tbxLongBreakSet);
            bxTimer.Controls.Add(lbPomodoro);
            bxTimer.Controls.Add(tbxPomodoroSet);
            bxTimer.Controls.Add(tbxShortBreakSet);
            bxTimer.Controls.Add(lbInterval);
            bxTimer.Controls.Add(lbLBreak);
            bxTimer.Controls.Add(lbSBreak);
            bxTimer.Location = new Point(6, 21);
            bxTimer.Name = "bxTimer";
            bxTimer.Size = new Size(413, 170);
            bxTimer.TabIndex = 31;
            bxTimer.TabStop = false;
            bxTimer.Text = "Timer";
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.CheckAlign = ContentAlignment.MiddleRight;
            radioButton1.Location = new Point(31, 109);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(152, 17);
            radioButton1.TabIndex = 30;
            radioButton1.TabStop = true;
            radioButton1.Text = "Repeat pomos";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // tbxLongBreakSet
            // 
            tbxLongBreakSet.Font = new Font("Silkscreen", 10.8F);
            tbxLongBreakSet.Location = new Point(289, 43);
            tbxLongBreakSet.Mask = "00:00";
            tbxLongBreakSet.Name = "tbxLongBreakSet";
            tbxLongBreakSet.Size = new Size(63, 25);
            tbxLongBreakSet.TabIndex = 38;
            tbxLongBreakSet.Text = "1500";
            tbxLongBreakSet.ValidatingType = typeof(DateTime);
            tbxLongBreakSet.TextChanged += tbxLongBreakSet_TextChanged;
            // 
            // lbPomodoro
            // 
            lbPomodoro.AutoSize = true;
            lbPomodoro.Location = new Point(22, 27);
            lbPomodoro.Name = "lbPomodoro";
            lbPomodoro.Size = new Size(126, 13);
            lbPomodoro.TabIndex = 21;
            lbPomodoro.Text = "PomodoroSet";
            // 
            // tbxPomodoroSet
            // 
            tbxPomodoroSet.Font = new Font("Silkscreen", 10.8F);
            tbxPomodoroSet.Location = new Point(31, 43);
            tbxPomodoroSet.Mask = "00:00";
            tbxPomodoroSet.Name = "tbxPomodoroSet";
            tbxPomodoroSet.Size = new Size(63, 25);
            tbxPomodoroSet.TabIndex = 36;
            tbxPomodoroSet.Text = "2500";
            tbxPomodoroSet.ValidatingType = typeof(DateTime);
            tbxPomodoroSet.MaskInputRejected += tbxPomodoroSet_MaskInputRejected;
            tbxPomodoroSet.TextChanged += tbxPomodoroSet_TextChanged;
            // 
            // tbxShortBreakSet
            // 
            tbxShortBreakSet.Font = new Font("Silkscreen", 10.8F);
            tbxShortBreakSet.Location = new Point(162, 43);
            tbxShortBreakSet.Mask = "00:00";
            tbxShortBreakSet.Name = "tbxShortBreakSet";
            tbxShortBreakSet.Size = new Size(63, 25);
            tbxShortBreakSet.TabIndex = 37;
            tbxShortBreakSet.Text = "0500";
            tbxShortBreakSet.ValidatingType = typeof(DateTime);
            tbxShortBreakSet.TextChanged += tbxShortBreakSet_TextChanged;
            // 
            // lbInterval
            // 
            lbInterval.AutoSize = true;
            lbInterval.Location = new Point(31, 137);
            lbInterval.Name = "lbInterval";
            lbInterval.Size = new Size(198, 13);
            lbInterval.TabIndex = 32;
            lbInterval.Text = "Long break interval";
            // 
            // lbLBreak
            // 
            lbLBreak.AutoSize = true;
            lbLBreak.Location = new Point(266, 27);
            lbLBreak.Name = "lbLBreak";
            lbLBreak.Size = new Size(111, 13);
            lbLBreak.TabIndex = 0;
            lbLBreak.Text = "long break";
            // 
            // lbSBreak
            // 
            lbSBreak.AutoSize = true;
            lbSBreak.Location = new Point(135, 27);
            lbSBreak.Name = "lbSBreak";
            lbSBreak.Size = new Size(120, 13);
            lbSBreak.TabIndex = 22;
            lbSBreak.Text = "short break";
            // 
            // SettingsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(422, 609);
            Controls.Add(bxSettings);
            MaximizeBox = false;
            Name = "SettingsForm";
            Text = "Settings";
            FormClosing += SettingsForm_FormClosing;
            bxSettings.ResumeLayout(false);
            bxSettings.PerformLayout();
            gbCharacterSettings.ResumeLayout(false);
            gbCharacterSettings.PerformLayout();
            bxFocusSettings.ResumeLayout(false);
            bxFocusSettings.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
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
        private RadioButton radioButton1;
        private GroupBox bxTimer;
        private GroupBox groupBox1;
        private Label label1;
        private Label lbInterval;
        private GroupBox bxFocusSettings;
        private Button btnAddFocusRoute;
        private Label lbNewRoute;
        private TextBox tbFocusRoute;
        private ListView lvFocusRoute;
        private Label lbPomoEndSound;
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
        private RadioButton radioButton4;
        private RadioButton radioButton3;
        private RadioButton radioButton2;
        private Label lbShirt;
        public MaskedTextBox tbxPomodoroSet;
        public MaskedTextBox tbxLongBreakSet;
        public MaskedTextBox tbxShortBreakSet;
    }
}