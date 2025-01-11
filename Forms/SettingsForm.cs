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

        private async void btnAddFocusRoute_Click(object sender, EventArgs e)
        {
            string routeName = tbFocusRoute.Text.Trim();
            if (string.IsNullOrEmpty(routeName))
            {
                MessageBox.Show("Please enter a route name.");
                return;
            }
            var dateTime = DateTime.Now;

            FocusRoute newRoute = new FocusRoute
            {
                Name = routeName,
                InsertedAt = dateTime,
                ModifiedAt = dateTime
            };

            try
            {
                await _DbService.CreateFocusRoute(newRoute);
                tbFocusRoute.Text = "";
                LoadFocusRoutes(); // Refresh the list
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding focus route: {ex.Message}");
            }
        }
    }
}
