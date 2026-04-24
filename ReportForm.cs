using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Windows.Forms;
namespace StudySprintPro;
using System.Diagnostics;
using System.Data;
    public partial class ReportForm : Form
    {
        public ReportForm()
        {
            InitializeComponent();
        }

        private void btnLoadData_Click(object sender, EventArgs e)
        {
            // Load the list of study sessions from the JSON-based database helper.
            List<StudySession> sessions = DatabaseHelper.GetStudySessions();

        dgvSessions.DataSource = null;
        dgvSessions.DataSource = sessions;

        // Make the grid easier to read
        dgvSessions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvSessions.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        dgvSessions.ReadOnly = true;
        dgvSessions.AllowUserToAddRows = false;
        dgvSessions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvSessions.MultiSelect = false;
        dgvSessions.RowHeadersVisible = false;

        // Make text and rows easier to read
        dgvSessions.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        dgvSessions.DefaultCellStyle.Font = new Font("Segoe UI", 10);
        dgvSessions.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        dgvSessions.RowTemplate.Height = 35;

        // Rename columns to look cleaner
        if (dgvSessions.Columns["Id"] != null)
            dgvSessions.Columns["Id"].Visible = false;

        if (dgvSessions.Columns["Title"] != null)
            dgvSessions.Columns["Title"].HeaderText = "Session Name";

        if (dgvSessions.Columns["Subject"] != null)
            dgvSessions.Columns["Subject"].HeaderText = "Subject";

        if (dgvSessions.Columns["MinutesStudied"] != null)
            dgvSessions.Columns["MinutesStudied"].HeaderText = "Minutes";

        if (dgvSessions.Columns["ProductivityRating"] != null)
            dgvSessions.Columns["ProductivityRating"].HeaderText = "Productivity";

        if (dgvSessions.Columns["DateCreated"] != null)
            dgvSessions.Columns["DateCreated"].HeaderText = "Date";
    }

    private void btnRunPerformanceTest_Click(object sender, EventArgs e)
    {
        Stopwatch stopwatch = new Stopwatch();

        // Start timing
        stopwatch.Start();

        // Load sessions from JSON (now using List instead of DataTable)
        List<StudySession> sessions = DatabaseHelper.GetStudySessions();

        // Stop timing
        stopwatch.Stop();

        MessageBox.Show($"Loading study sessions took {stopwatch.ElapsedMilliseconds} ms.");
    }
}
