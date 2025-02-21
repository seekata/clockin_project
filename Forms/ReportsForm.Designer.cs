namespace ClockInProject.Forms
{
    partial class ReportsForm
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
            cartesianChart1 = new LiveCharts.WinForms.CartesianChart();
            dtpickerMonthly = new DateTimePicker();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            tabPage2 = new TabPage();
            pieChartFocusRoutes = new LiveCharts.WinForms.PieChart();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            SuspendLayout();
            // 
            // cartesianChart1
            // 
            cartesianChart1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            cartesianChart1.Location = new Point(3, 4);
            cartesianChart1.Name = "cartesianChart1";
            cartesianChart1.Size = new Size(981, 410);
            cartesianChart1.TabIndex = 0;
            cartesianChart1.Text = "cartesianChart1";
            // 
            // dtpickerMonthly
            // 
            dtpickerMonthly.Anchor = AnchorStyles.Top;
            dtpickerMonthly.CalendarFont = new Font("Silkscreen", 9F);
            dtpickerMonthly.CustomFormat = "";
            dtpickerMonthly.Font = new Font("Silkscreen", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpickerMonthly.Location = new Point(348, 17);
            dtpickerMonthly.Name = "dtpickerMonthly";
            dtpickerMonthly.Size = new Size(335, 22);
            dtpickerMonthly.TabIndex = 1;
            dtpickerMonthly.ValueChanged += dtpickerMonthly_ValueChanged;
            // 
            // tabControl1
            // 
            tabControl1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Font = new Font("Silkscreen", 9F);
            tabControl1.Location = new Point(5, 45);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(998, 446);
            tabControl1.TabIndex = 2;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(cartesianChart1);
            tabPage1.Location = new Point(4, 22);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(990, 420);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Daily pomos";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(pieChartFocusRoutes);
            tabPage2.Location = new Point(4, 22);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(990, 420);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "root-pie";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // pieChartFocusRoutes
            // 
            pieChartFocusRoutes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pieChartFocusRoutes.Location = new Point(133, 6);
            pieChartFocusRoutes.Name = "pieChartFocusRoutes";
            pieChartFocusRoutes.Size = new Size(682, 411);
            pieChartFocusRoutes.TabIndex = 0;
            pieChartFocusRoutes.Text = "pieChart1";
            // 
            // ReportsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1006, 493);
            Controls.Add(tabControl1);
            Controls.Add(dtpickerMonthly);
            Name = "ReportsForm";
            Text = "ReportsForm";
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private LiveCharts.WinForms.CartesianChart cartesianChart1;
        private DateTimePicker dtpickerMonthly;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private LiveCharts.WinForms.PieChart pieChartFocusRoutes;
    }
}