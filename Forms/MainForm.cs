using ClockInProject;
using ClockInProject.Models;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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
    }
}
