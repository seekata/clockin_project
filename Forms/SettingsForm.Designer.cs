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
            bxFocusSettings = new GroupBox();
            lvFocusRoute = new ListView();
            listBox1 = new ListBox();
            lbNewRoute = new Label();
            tbFocusRoute = new TextBox();
            lbFocusRoutes = new Label();
            btnAddFocusRoute = new Button();
            groupBox1 = new GroupBox();
            comboBox1 = new ComboBox();
            lbName = new Label();
            label1 = new Label();
            radioButton1 = new RadioButton();
            label5 = new Label();
            lbRepeat = new Label();
            lbPomodoro = new Label();
            bxTimer = new GroupBox();
            tbxLongBreakSet = new MaskedTextBox();
            tbxPomodoroSet = new MaskedTextBox();
            tbxShortBreakSet = new MaskedTextBox();
            button1 = new Button();
            lbInterval = new Label();
            lbLBreak = new Label();
            lbSBreak = new Label();
            bxSettings.SuspendLayout();
            bxFocusSettings.SuspendLayout();
            groupBox1.SuspendLayout();
            bxTimer.SuspendLayout();
            SuspendLayout();
            // 
            // bxSettings
            // 
            bxSettings.BackColor = Color.Tan;
            bxSettings.Controls.Add(bxFocusSettings);
            bxSettings.Controls.Add(groupBox1);
            bxSettings.Controls.Add(radioButton1);
            bxSettings.Controls.Add(label5);
            bxSettings.Controls.Add(lbRepeat);
            bxSettings.Controls.Add(lbPomodoro);
            bxSettings.Controls.Add(bxTimer);
            bxSettings.Font = new Font("Silkscreen", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bxSettings.Location = new Point(0, 0);
            bxSettings.Name = "bxSettings";
            bxSettings.Size = new Size(425, 604);
            bxSettings.TabIndex = 20;
            bxSettings.TabStop = false;
            bxSettings.Text = "Settings";
            // 
            // bxFocusSettings
            // 
            bxFocusSettings.Controls.Add(lvFocusRoute);
            bxFocusSettings.Controls.Add(listBox1);
            bxFocusSettings.Controls.Add(lbNewRoute);
            bxFocusSettings.Controls.Add(tbFocusRoute);
            bxFocusSettings.Controls.Add(lbFocusRoutes);
            bxFocusSettings.Controls.Add(btnAddFocusRoute);
            bxFocusSettings.Location = new Point(6, 284);
            bxFocusSettings.Name = "bxFocusSettings";
            bxFocusSettings.Size = new Size(413, 214);
            bxFocusSettings.TabIndex = 21;
            bxFocusSettings.TabStop = false;
            bxFocusSettings.Text = "Focus";
            // 
            // lvFocusRoute
            // 
            lvFocusRoute.Location = new Point(15, 93);
            lvFocusRoute.Name = "lvFocusRoute";
            lvFocusRoute.Size = new Size(389, 98);
            lvFocusRoute.TabIndex = 27;
            lvFocusRoute.UseCompatibleStateImageBehavior = false;
            lvFocusRoute.View = View.List;
            lvFocusRoute.DoubleClick += lvFocusRoute_DoubleClick;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 13;
            listBox1.Location = new Point(177, 27);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(120, 17);
            listBox1.TabIndex = 26;
            // 
            // lbNewRoute
            // 
            lbNewRoute.AutoSize = true;
            lbNewRoute.Location = new Point(15, 66);
            lbNewRoute.Name = "lbNewRoute";
            lbNewRoute.Size = new Size(100, 13);
            lbNewRoute.TabIndex = 25;
            lbNewRoute.Text = "New route";
            lbNewRoute.Click += lbNewRoute_Click;
            // 
            // tbFocusRoute
            // 
            tbFocusRoute.Location = new Point(177, 63);
            tbFocusRoute.Name = "tbFocusRoute";
            tbFocusRoute.Size = new Size(120, 22);
            tbFocusRoute.TabIndex = 24;
            tbFocusRoute.KeyDown += tbFocusRoute_KeyPress;
            // 
            // lbFocusRoutes
            // 
            lbFocusRoutes.AutoSize = true;
            lbFocusRoutes.Location = new Point(15, 34);
            lbFocusRoutes.Name = "lbFocusRoutes";
            lbFocusRoutes.Size = new Size(129, 13);
            lbFocusRoutes.TabIndex = 23;
            lbFocusRoutes.Text = "Focus routes";
            // 
            // btnAddFocusRoute
            // 
            btnAddFocusRoute.Location = new Point(303, 63);
            btnAddFocusRoute.Name = "btnAddFocusRoute";
            btnAddFocusRoute.Size = new Size(78, 22);
            btnAddFocusRoute.TabIndex = 21;
            btnAddFocusRoute.Text = "add";
            btnAddFocusRoute.UseVisualStyleBackColor = true;
            btnAddFocusRoute.Click += btnAddFocusRoute_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(comboBox1);
            groupBox1.Controls.Add(lbName);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(6, 504);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(413, 94);
            groupBox1.TabIndex = 33;
            groupBox1.TabStop = false;
            groupBox1.Text = "look";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(187, 23);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(151, 21);
            comboBox1.TabIndex = 27;
            // 
            // lbName
            // 
            lbName.AutoSize = true;
            lbName.Location = new Point(26, 53);
            lbName.Name = "lbName";
            lbName.Size = new Size(53, 13);
            lbName.TabIndex = 35;
            lbName.Text = "name";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 31);
            label1.Name = "label1";
            label1.Size = new Size(67, 13);
            label1.TabIndex = 34;
            label1.Text = "color ";
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(43, 181);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(152, 17);
            radioButton1.TabIndex = 30;
            radioButton1.TabStop = true;
            radioButton1.Text = "Repeat pomos";
            radioButton1.UseVisualStyleBackColor = true;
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
            // lbPomodoro
            // 
            lbPomodoro.AutoSize = true;
            lbPomodoro.Location = new Point(32, 81);
            lbPomodoro.Name = "lbPomodoro";
            lbPomodoro.Size = new Size(97, 13);
            lbPomodoro.TabIndex = 21;
            lbPomodoro.Text = "Pomodoro";
            // 
            // bxTimer
            // 
            bxTimer.Controls.Add(tbxLongBreakSet);
            bxTimer.Controls.Add(tbxPomodoroSet);
            bxTimer.Controls.Add(tbxShortBreakSet);
            bxTimer.Controls.Add(button1);
            bxTimer.Controls.Add(lbInterval);
            bxTimer.Controls.Add(lbLBreak);
            bxTimer.Controls.Add(lbSBreak);
            bxTimer.Location = new Point(6, 21);
            bxTimer.Name = "bxTimer";
            bxTimer.Size = new Size(413, 248);
            bxTimer.TabIndex = 31;
            bxTimer.TabStop = false;
            bxTimer.Text = "Timer";
            // 
            // tbxLongBreakSet
            // 
            tbxLongBreakSet.Font = new Font("Silkscreen", 10.8F);
            tbxLongBreakSet.Location = new Point(295, 76);
            tbxLongBreakSet.Mask = "00:00";
            tbxLongBreakSet.Name = "tbxLongBreakSet";
            tbxLongBreakSet.Size = new Size(63, 25);
            tbxLongBreakSet.TabIndex = 38;
            tbxLongBreakSet.Text = "1500";
            tbxLongBreakSet.ValidatingType = typeof(DateTime);
            // 
            // tbxPomodoroSet
            // 
            tbxPomodoroSet.Font = new Font("Silkscreen", 10.8F);
            tbxPomodoroSet.Location = new Point(37, 76);
            tbxPomodoroSet.Mask = "00:00";
            tbxPomodoroSet.Name = "tbxPomodoroSet";
            tbxPomodoroSet.Size = new Size(63, 25);
            tbxPomodoroSet.TabIndex = 36;
            tbxPomodoroSet.Text = "2500";
            tbxPomodoroSet.ValidatingType = typeof(DateTime);
            tbxPomodoroSet.MaskInputRejected += tbxPomodoroSet_MaskInputRejected;
            // 
            // tbxShortBreakSet
            // 
            tbxShortBreakSet.Font = new Font("Silkscreen", 10.8F);
            tbxShortBreakSet.Location = new Point(168, 76);
            tbxShortBreakSet.Mask = "00:00";
            tbxShortBreakSet.Name = "tbxShortBreakSet";
            tbxShortBreakSet.Size = new Size(63, 25);
            tbxShortBreakSet.TabIndex = 37;
            tbxShortBreakSet.Text = "0500";
            tbxShortBreakSet.ValidatingType = typeof(DateTime);
            // 
            // button1
            // 
            button1.Location = new Point(142, 125);
            button1.Name = "button1";
            button1.Size = new Size(145, 29);
            button1.TabIndex = 29;
            button1.Text = "Set new pomo";
            button1.UseVisualStyleBackColor = true;
            // 
            // lbInterval
            // 
            lbInterval.AutoSize = true;
            lbInterval.Location = new Point(63, 186);
            lbInterval.Name = "lbInterval";
            lbInterval.Size = new Size(198, 13);
            lbInterval.TabIndex = 32;
            lbInterval.Text = "Long break interval";
            // 
            // lbLBreak
            // 
            lbLBreak.AutoSize = true;
            lbLBreak.Location = new Point(272, 60);
            lbLBreak.Name = "lbLBreak";
            lbLBreak.Size = new Size(111, 13);
            lbLBreak.TabIndex = 0;
            lbLBreak.Text = "long break";
            // 
            // lbSBreak
            // 
            lbSBreak.AutoSize = true;
            lbSBreak.Location = new Point(141, 60);
            lbSBreak.Name = "lbSBreak";
            lbSBreak.Size = new Size(120, 13);
            lbSBreak.TabIndex = 22;
            lbSBreak.Text = "short break";
            // 
            // SettingsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(422, 601);
            Controls.Add(bxSettings);
            Name = "SettingsForm";
            Text = "SettingsForm";
            bxSettings.ResumeLayout(false);
            bxSettings.PerformLayout();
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
        private Button button1;
        private RadioButton radioButton1;
        private GroupBox bxTimer;
        private GroupBox groupBox1;
        private Label label1;
        private Label lbInterval;
        private Label lbName;
        private MaskedTextBox tbxPomodoroSet;
        private MaskedTextBox tbxLongBreakSet;
        private MaskedTextBox tbxShortBreakSet;
        private GroupBox bxFocusSettings;
        private Button btnAddFocusRoute;
        private Label lbFocusRoutes;
        private Label lbNewRoute;
        private TextBox tbFocusRoute;
        private ListBox listBox1;
        private ComboBox comboBox1;
        private ListView lvFocusRoute;
    }
}