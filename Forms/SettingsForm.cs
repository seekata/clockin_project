using ClockInProject;
using ClockInProject.Models;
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
    public partial class SettingsForm : Form
    {
        private readonly LocalDbService _DbService;

        public SettingsForm(LocalDbService dbService)
        {
            InitializeComponent();
            _DbService = dbService;

            //string[] focusRoutes = { "Route1", "Route2", "Route3" };
            //lvFocusRoute.Items.AddRange(focusRoutes.Select(route => new ListViewItem(route)).ToArray());

            LoadFocusRoutes();
        }

        private void tbFocusRoute_KeyPress(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                e.SuppressKeyPress = true; // Prevents the sound played at enter press
                btnAddFocusRoute_Click(sender, e);
            }
        }

        private async void LoadFocusRoutes()
        {
            try
            {
                List<FocusRoute> focusRoutes = await _DbService.GetAllFocusRoutes();
                lvFocusRoute.Items.Clear();
                foreach (var route in focusRoutes)
                {
                    ListViewItem item = new ListViewItem(route.Name);
                    item.Tag = route; // Store the entire route object for later use if needed
                    lvFocusRoute.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading focus routes: {ex.Message}");
            }
        }

        public void tbxPomodoroSet_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void lbNewRoute_Click(object sender, EventArgs e)
        {

        }

        private FocusRoute _selectedRoute;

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
            LoadFocusRoutes(); // Refresh the list
        }
    }
}
