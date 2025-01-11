using ClockInProject;
using ClockInProject.Forms;
using ClockInProject.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClockinProject.Forms
{
    public partial class MainForm : Form
    {
        private readonly LocalDbService _dbService;
        private readonly ILogger<MainForm> _logger;
        private User _user;
        private System.Windows.Forms.Timer timer;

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
                    btnStartStop.Text = "RESET";
                    timer.Stop();
                    System.Media.SystemSounds.Exclamation.Play();

                    if (TimeSpan.TryParseExact(breakTime.Text, @"mm\:ss", null, out TimeSpan breakDuration))
                    {
                        lbTimer.Text = breakDuration.ToString(@"mm\:ss");
                        btnStartStop.Text = "STOP";
                        timer.Start();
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
            lbTimer.Text = "25:00"; // Reset to original TimeSpan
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


        private void lbTimer_Click(object sender, EventArgs e)
        {
            
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            Program.ServiceProvider.GetRequiredService<SettingsForm>().Show();
        }
    }
}
