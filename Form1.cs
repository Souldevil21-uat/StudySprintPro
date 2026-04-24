namespace StudySprintPro
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            DatabaseHelper.InitializeDatabase();

            UpdateSummary();
        }

        private void btnAddSession_Click(object sender, EventArgs e)
        {
            SessionEntryForm sessionForm = new SessionEntryForm();
            sessionForm.ShowDialog();

            // Refresh summary after user adds data
            UpdateSummary();
        }

        private void btnViewReports_Click(object sender, EventArgs e)
        {
            // Create a new instance of the ReportForm
            ReportForm reportForm = new ReportForm();

            // Show it as a popup window
            reportForm.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit?",
                "Confirm Exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void UpdateSummary()
        {
            // Get all sessions from storage
            List<StudySession> sessions = DatabaseHelper.GetStudySessions();

            // Calculate total sessions
            int totalSessions = sessions.Count;

            // Calculate average minutes
            double averageMinutes = PredictionHelper.GetAverageMinutes(sessions);

            // Update label text
            lblSummary.Text = $"Total Sessions: {totalSessions}\n" +
                              $"Average Minutes: {averageMinutes:F2}";
        }
    }
}
