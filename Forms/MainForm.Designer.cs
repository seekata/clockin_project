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
            components = new System.ComponentModel.Container();
            PictureBox character;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            xpLabel = new Label();
            hpLabel = new Label();
            lvlLabel = new Label();
            panel1 = new Panel();
            lvlProgressBar = new ProgressBar();
            hpProgressBar = new ProgressBar();
            xpProgressBar = new ProgressBar();
            label6 = new Label();
            startButton = new Button();
            reportBox = new GroupBox();
            lbTimer = new Label();
            breakLabel = new Label();
            breakTime = new Label();
            repeatButton = new Button();
            timeToBox = new GroupBox();
            btnStartStop = new Button();
            myPomosGroup = new GroupBox();
            timer = new System.Windows.Forms.Timer(components);
            character = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)character).BeginInit();
            panel1.SuspendLayout();
            timeToBox.SuspendLayout();
            SuspendLayout();
            // 
            // character
            // 
            character.BackColor = Color.BlanchedAlmond;
            character.Image = (Image)resources.GetObject("character.Image");
            character.Location = new Point(44, 67);
            character.Name = "character";
            character.Size = new Size(308, 390);
            character.SizeMode = PictureBoxSizeMode.CenterImage;
            character.TabIndex = 0;
            character.TabStop = false;
            // 
            // xpLabel
            // 
            xpLabel.AutoSize = true;
            xpLabel.BackColor = Color.AntiqueWhite;
            xpLabel.Font = new Font("Papyrus", 12F, FontStyle.Bold);
            xpLabel.Location = new Point(8, 4);
            xpLabel.Name = "xpLabel";
            xpLabel.Size = new Size(37, 31);
            xpLabel.TabIndex = 1;
            xpLabel.Text = "xp";
            xpLabel.Visible = false;
            // 
            // hpLabel
            // 
            hpLabel.AutoSize = true;
            hpLabel.BackColor = Color.AntiqueWhite;
            hpLabel.Font = new Font("Papyrus", 12F, FontStyle.Bold);
            hpLabel.Location = new Point(7, 35);
            hpLabel.Name = "hpLabel";
            hpLabel.Size = new Size(38, 31);
            hpLabel.TabIndex = 2;
            hpLabel.Text = "hp";
            hpLabel.Visible = false;
            // 
            // lvlLabel
            // 
            lvlLabel.AutoSize = true;
            lvlLabel.Font = new Font("Papyrus", 12F, FontStyle.Bold);
            lvlLabel.Location = new Point(7, 66);
            lvlLabel.Name = "lvlLabel";
            lvlLabel.Size = new Size(30, 31);
            lvlLabel.TabIndex = 3;
            lvlLabel.Text = "lvl";
            lvlLabel.Visible = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.BlanchedAlmond;
            panel1.Controls.Add(lvlProgressBar);
            panel1.Controls.Add(hpProgressBar);
            panel1.Controls.Add(xpProgressBar);
            panel1.Controls.Add(xpLabel);
            panel1.Controls.Add(hpLabel);
            panel1.Controls.Add(lvlLabel);
            panel1.Location = new Point(44, 477);
            panel1.Name = "panel1";
            panel1.Size = new Size(308, 102);
            panel1.TabIndex = 4;
            // 
            // lvlProgressBar
            // 
            lvlProgressBar.ForeColor = Color.Green;
            lvlProgressBar.Location = new Point(43, 75);
            lvlProgressBar.Name = "lvlProgressBar";
            lvlProgressBar.Size = new Size(220, 10);
            lvlProgressBar.TabIndex = 9;
            lvlProgressBar.Visible = false;
            // 
            // hpProgressBar
            // 
            hpProgressBar.ForeColor = Color.Green;
            hpProgressBar.Location = new Point(43, 46);
            hpProgressBar.Name = "hpProgressBar";
            hpProgressBar.Size = new Size(220, 10);
            hpProgressBar.TabIndex = 8;
            hpProgressBar.Visible = false;
            // 
            // xpProgressBar
            // 
            xpProgressBar.ForeColor = Color.Green;
            xpProgressBar.Location = new Point(43, 16);
            xpProgressBar.Name = "xpProgressBar";
            xpProgressBar.Size = new Size(220, 10);
            xpProgressBar.TabIndex = 7;
            xpProgressBar.Visible = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(805, 414);
            label6.Name = "label6";
            label6.Size = new Size(53, 20);
            label6.TabIndex = 8;
            label6.Text = "Streak:";
            // 
            // startButton
            // 
            startButton.BackColor = Color.Transparent;
            startButton.Font = new Font("Silkscreen", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            startButton.Location = new Point(92, 203);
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
            reportBox.Location = new Point(791, 67);
            reportBox.Name = "reportBox";
            reportBox.Size = new Size(328, 512);
            reportBox.TabIndex = 15;
            reportBox.TabStop = false;
            reportBox.Text = "Progress Report";
            // 
            // lbTimer
            // 
            lbTimer.AutoSize = true;
            lbTimer.Font = new Font("Silkscreen", 48F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbTimer.Location = new Point(41, 59);
            lbTimer.Name = "lbTimer";
            lbTimer.Size = new Size(277, 71);
            lbTimer.TabIndex = 17;
            lbTimer.Text = "00:05";
            // 
            // breakLabel
            // 
            breakLabel.AutoSize = true;
            breakLabel.Location = new Point(117, 172);
            breakLabel.Name = "breakLabel";
            breakLabel.Size = new Size(70, 13);
            breakLabel.TabIndex = 18;
            breakLabel.Text = "Break:";
            // 
            // breakTime
            // 
            breakTime.AutoSize = true;
            breakTime.Location = new Point(172, 172);
            breakTime.Name = "breakTime";
            breakTime.Size = new Size(73, 13);
            breakTime.TabIndex = 19;
            breakTime.Text = "5 mins";
            // 
            // repeatButton
            // 
            repeatButton.Font = new Font("Silkscreen", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            repeatButton.Location = new Point(181, 201);
            repeatButton.Name = "repeatButton";
            repeatButton.Size = new Size(94, 29);
            repeatButton.TabIndex = 20;
            repeatButton.Text = "Repeat";
            repeatButton.UseVisualStyleBackColor = true;
            // 
            // timeToBox
            // 
            timeToBox.Controls.Add(btnStartStop);
            timeToBox.Controls.Add(breakTime);
            timeToBox.Controls.Add(breakLabel);
            timeToBox.Controls.Add(repeatButton);
            timeToBox.Controls.Add(lbTimer);
            timeToBox.Controls.Add(startButton);
            timeToBox.Font = new Font("Silkscreen", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            timeToBox.Location = new Point(383, 67);
            timeToBox.Name = "timeToBox";
            timeToBox.Size = new Size(356, 324);
            timeToBox.TabIndex = 21;
            timeToBox.TabStop = false;
            timeToBox.Text = "Time to Lock In";
            // 
            // btnStartStop
            // 
            btnStartStop.Font = new Font("Silkscreen", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnStartStop.Location = new Point(72, 201);
            btnStartStop.Name = "btnStartStop";
            btnStartStop.Size = new Size(94, 29);
            btnStartStop.TabIndex = 21;
            btnStartStop.Text = "START";
            btnStartStop.UseVisualStyleBackColor = true;
            btnStartStop.Click += btnStartStop_Click;
            // 
            // myPomosGroup
            // 
            myPomosGroup.Font = new Font("Silkscreen", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            myPomosGroup.Location = new Point(383, 414);
            myPomosGroup.Name = "myPomosGroup";
            myPomosGroup.Size = new Size(356, 165);
            myPomosGroup.TabIndex = 24;
            myPomosGroup.TabStop = false;
            myPomosGroup.Text = "Previous Pomos";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Tan;
            ClientSize = new Size(1154, 613);
            Controls.Add(myPomosGroup);
            Controls.Add(reportBox);
            Controls.Add(label6);
            Controls.Add(character);
            Controls.Add(panel1);
            Controls.Add(timeToBox);
            Name = "MainForm";
            Text = "ClockIn";
            FormClosing += MainForm_FormClosing;
            ((System.ComponentModel.ISupportInitialize)character).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            timeToBox.ResumeLayout(false);
            timeToBox.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label xpLabel;
        private Label hpLabel;
        private Label lvlLabel;
        private Panel panel1;
        private ProgressBar lvlProgressBar;
        private ProgressBar xpProgressBar;
        private ProgressBar hpProgressBar;
        private Label label5;
        private Label label6;
        private Button btnStartStop;
        private PictureBox character;
        private GroupBox groupBox1;
        private Button button2;
        private Label label7;
        private Label breakLabel;
        private Label breakTime;
        private Button button3;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private Button startButton;
        private GroupBox reportBox;
        private Label lbTimer;
        private Button repeatButton;
        private GroupBox timeToBox;
        private GroupBox myPomosGroup;
        private System.Windows.Forms.Timer timer;
    }
}