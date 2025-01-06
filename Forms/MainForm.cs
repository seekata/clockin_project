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
        }

        public void SetUser(User user)
        {
            _user = user;
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
