using ClockInProject;
using ClockInProject.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ClockinProject.Forms
{
    public partial class SettingsForm : Form
    {
        /////////////////////////////// Private Fields ///////////////////////////////
        private readonly LocalDbService _DbService;
        private readonly ILogger<SettingsForm> _logger;
        private User _user;
        private FocusRoute _selectedRoute;

        /////////////////////////////// Initialization ///////////////////////////////
        public SettingsForm(LocalDbService dbService, ILogger<SettingsForm> logger)
        {
            InitializeComponent();
            _DbService = dbService;
            _logger = logger;

            this.KeyPreview = true;
            this.KeyDown += SettingsForm_KeyDown;

            LoadFocusRoutes();
        }

        public void SetUser(User user)
        {
            _user = user;
            tbxPomodoroSet.Text = _user.PomodoroTime;
            tbxShortBreakSet.Text = _user.ShortBreakTime;
            tbxLongBreakSet.Text = _user.LongBreakTime;
            tbChrctrName.Text = _user.Username;

            // Set and enable/disable hair options based on level >= 15
            foreach (RadioButton rb in pHairOptions.Controls.OfType<RadioButton>())
            {
                rb.Enabled = Gamification.IsHairEnabled(_user.Lvl);
                if (rb.Tag.ToString() == _user.Hair)
                {
                    rb.Checked = true;
                }
            }

            // Set and enable/disable shirt options based on level >= 10
            foreach (RadioButton rb in pShirtOptions.Controls.OfType<RadioButton>())
            {
                rb.Enabled = Gamification.IsShirtEnabled(_user.Lvl);
                if (rb.Tag.ToString() == _user.Shirt)
                {
                    rb.Checked = true;
                }
            }

            // Set and enable/disable background options based on level >= 5
            foreach (RadioButton rb in pBackgroundOptions.Controls.OfType<RadioButton>())
            {
                rb.Enabled = Gamification.IsBackgroundEnabled(_user.Lvl);
                if (rb.Tag.ToString() == _user.BackgroundColor)
                {
                    rb.Checked = true;
                }
            }
        }

        /////////////////////////////// Focus Route Management ///////////////////////////////
        private async void LoadFocusRoutes()
        {
            try
            {
                List<FocusRoute> focusRoutes = await _DbService.GetAllFocusRoutes();
                lvFocusRoute.Items.Clear();
                foreach (var route in focusRoutes)
                {
                    ListViewItem item = new ListViewItem(route.Name);
                    item.Tag = route;
                    lvFocusRoute.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading focus routes: {ex.Message}");
            }
        }

        private void lvFocusRoute_DoubleClick(object sender, EventArgs e)
        {
            if (lvFocusRoute.SelectedItems.Count > 0)
            {
                _selectedRoute = (FocusRoute)lvFocusRoute.SelectedItems[0].Tag;
                tbFocusRoute.Text = _selectedRoute.Name;
            }
        }

        private async void btnAddFocusRoute_Click(object sender, EventArgs e)
        {
            string routeName = tbFocusRoute.Text.Trim();
            if (string.IsNullOrEmpty(routeName))
            {
                return;
            }
            var dateTime = DateTime.Now;

            if (_selectedRoute != null)
            {
                _selectedRoute.Name = routeName;
                _selectedRoute.ModifiedAt = dateTime;

                try
                {
                    await _DbService.UpdateFocusRoute(_selectedRoute);
                    _selectedRoute = null;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error updating focus route: {ex.Message}");
                }
            }
            else
            {
                FocusRoute newRoute = new FocusRoute
                {
                    Name = routeName,
                    InsertedAt = dateTime,
                    ModifiedAt = dateTime
                };

                try
                {
                    await _DbService.CreateFocusRoute(newRoute);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error adding focus route: {ex.Message}");
                }
            }

            tbFocusRoute.Text = "";
            LoadFocusRoutes();
        }

        /////////////////////////////// Timer Settings ///////////////////////////////
        private void tbxPomodoroSet_TextChanged(object sender, EventArgs e)
        {
            _user.PomodoroTime = tbxPomodoroSet.Text;
        }

        private void tbxShortBreakSet_TextChanged(object sender, EventArgs e)
        {
            _user.ShortBreakTime = tbxShortBreakSet.Text;
        }

        private void tbxLongBreakSet_TextChanged(object sender, EventArgs e)
        {
            _user.LongBreakTime = tbxLongBreakSet.Text;
        }

        /////////////////////////////// Character Customization ///////////////////////////////
        private void HairOption_CheckedChanged(object sender, EventArgs e)
        {
            if (sender is RadioButton rb && rb.Checked)
            {
                _user.Hair = rb.Tag.ToString();
            }
        }

        private void ShirtOption_CheckedChanged(object sender, EventArgs e)
        {
            if (sender is RadioButton rb && rb.Checked)
            {
                _user.Shirt = rb.Tag.ToString();
            }
        }

        private void BackgroundOption_CheckedChanged(object sender, EventArgs e)
        {
            if (sender is RadioButton rb && rb.Checked)
            {
                _user.BackgroundColor = rb.Tag.ToString();
            }
        }

        /////////////////////////////// Form Events ///////////////////////////////
        private void tbChrctrName_TextChanged(object sender, EventArgs e)
        {
            _user.Username = tbChrctrName.Text;
        }

        private async void SettingsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            await _DbService.UpdateUser(_user);
        }

        private void SettingsForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

        private void tbFocusRoute_KeyPress(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                e.SuppressKeyPress = true;
                btnAddFocusRoute_Click(sender, e);
            }
        }

        /////////////////////////////// Empty Event Handlers ///////////////////////////////
        public void tbxPomodoroSet_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {
        }

        private void lbNewRoute_Click(object sender, EventArgs e)
        {
        }
    }
}
