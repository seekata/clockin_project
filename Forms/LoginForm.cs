using ClockinProject.Forms;
using ClockInProject.Models;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows.Forms;

namespace ClockInProject.Forms
{
    public partial class LoginForm : Form
    {
        /////////////////////////////// Private Fields ///////////////////////////////
        private readonly LocalDbService _dbService;
        private bool _exitOnClosing = true;

        /////////////////////////////// Initialization ///////////////////////////////
        public LoginForm(LocalDbService dbService)
        {
            InitializeComponent();
            _dbService = dbService;
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        /////////////////////////////// User Authentication ///////////////////////////////
        private async void BtnLogin_Click(object sender, EventArgs e)
        {
            var user = new User
            {
                Username = tbUsername.Text,
                InsertedAt = DateTime.Now,
                ModifiedAt = DateTime.Now,
                LastLoggedInAt = DateTime.Now
            };

            await _dbService.CreateUser(user);

            var mainForm = Program.ServiceProvider.GetRequiredService<MainForm>();
            mainForm.SetUser(user);
            mainForm.Show();

            _exitOnClosing = false;
            Close();
        }

        /////////////////////////////// Form Events ///////////////////////////////
        private void LoginForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_exitOnClosing)
            {
                Application.Exit();
            }
        }

        private void tbUsername_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
