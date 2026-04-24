namespace StudySprintPro
{
    partial class ReportForm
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
            dgvSessions = new DataGridView();
            lblSessions = new Label();
            lblAverageMinutes = new Label();
            lblPrediction = new Label();
            btnLoadData = new Button();
            btnRunPerformanceTest = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvSessions).BeginInit();
            SuspendLayout();
            // 
            // dgvSessions
            // 
            dgvSessions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSessions.Location = new Point(46, 78);
            dgvSessions.Name = "dgvSessions";
            dgvSessions.Size = new Size(722, 240);
            dgvSessions.TabIndex = 0;
            // 
            // lblSessions
            // 
            lblSessions.AutoSize = true;
            lblSessions.Location = new Point(371, 60);
            lblSessions.Name = "lblSessions";
            lblSessions.Size = new Size(51, 15);
            lblSessions.TabIndex = 1;
            lblSessions.Text = "Sessions";
            // 
            // lblAverageMinutes
            // 
            lblAverageMinutes.AutoSize = true;
            lblAverageMinutes.Location = new Point(104, 303);
            lblAverageMinutes.Name = "lblAverageMinutes";
            lblAverageMinutes.Size = new Size(0, 15);
            lblAverageMinutes.TabIndex = 4;
            // 
            // lblPrediction
            // 
            lblPrediction.AutoSize = true;
            lblPrediction.Location = new Point(491, 303);
            lblPrediction.Name = "lblPrediction";
            lblPrediction.Size = new Size(0, 15);
            lblPrediction.TabIndex = 5;
            // 
            // btnLoadData
            // 
            btnLoadData.Location = new Point(126, 364);
            btnLoadData.Name = "btnLoadData";
            btnLoadData.Size = new Size(75, 23);
            btnLoadData.TabIndex = 6;
            btnLoadData.Text = "Load Data";
            btnLoadData.UseVisualStyleBackColor = true;
            btnLoadData.Click += btnLoadData_Click;
            // 
            // btnRunPerformanceTest
            // 
            btnRunPerformanceTest.Location = new Point(426, 364);
            btnRunPerformanceTest.Name = "btnRunPerformanceTest";
            btnRunPerformanceTest.Size = new Size(160, 23);
            btnRunPerformanceTest.TabIndex = 7;
            btnRunPerformanceTest.Text = "Run Performance Test";
            btnRunPerformanceTest.UseVisualStyleBackColor = true;
            btnRunPerformanceTest.Click += btnRunPerformanceTest_Click;
            // 
            // ReportForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnRunPerformanceTest);
            Controls.Add(btnLoadData);
            Controls.Add(lblPrediction);
            Controls.Add(lblAverageMinutes);
            Controls.Add(lblSessions);
            Controls.Add(dgvSessions);
            Name = "ReportForm";
            Text = "ReportForm";
            ((System.ComponentModel.ISupportInitialize)dgvSessions).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvSessions;
        private Label lblSessions;
        private Label lblAverageMinutes;
        private Label lblPrediction;
        private Button btnLoadData;
        private Button btnRunPerformanceTest;
    }
}