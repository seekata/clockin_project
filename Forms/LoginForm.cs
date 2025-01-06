using ClockInProject.Models;
using System;
using System.Windows.Forms;

namespace ClockInProject.Forms
{
    public partial class LoginForm : Form
    {
        private readonly LocalDbService _dbService;

        public LoginForm(LocalDbService dbService)
        {
            InitializeComponent();
            _dbService = dbService;
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            
        }

        private async void BtnLogin_Click(object sender, EventArgs e)
        {
            await _dbService.CreateUser(new User
            {
                Username = tbUsername.Text,
                Password = tbPassword.Text,
                InsertedAt = DateTime.Now,
                ModifiedAt = DateTime.Now,
                LastLoggedInAt = DateTime.Now
            });
        }
    }
}
