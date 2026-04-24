using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudySprintPro
{
    public partial class SessionEntryForm : Form
    {
        public SessionEntryForm()
        {
            InitializeComponent();
        }

        private void btnSaveSession_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) ||
                string.IsNullOrWhiteSpace(txtSubject.Text) ||
                !int.TryParse(txtMinutes.Text, out int minutes) ||
                minutes <= 0 ||
                cboProductivity.SelectedItem == null)
            {
                MessageBox.Show("Please enter valid session information.");
                return;
            }

            StudySession newSession = new StudySession(
                txtTitle.Text.Trim(),
                txtSubject.Text.Trim(),
                minutes,
                cboProductivity.SelectedItem.ToString()
            );

            DatabaseHelper.InsertStudySession(newSession);

            MessageBox.Show("Study session saved successfully.");

            txtTitle.Clear();
            txtSubject.Clear();
            txtMinutes.Clear();
            cboProductivity.SelectedIndex = 0;
        }

        private void SessionEntryForm_Load(object sender, EventArgs e)
{
    cboProductivity.Items.Clear();
    cboProductivity.Items.Add("Poor");
    cboProductivity.Items.Add("Average");
    cboProductivity.Items.Add("Good");
    cboProductivity.Items.Add("Excellent");

    cboProductivity.DropDownStyle = ComboBoxStyle.DropDownList;
    cboProductivity.SelectedIndex = 0;
}
    }
}
