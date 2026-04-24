namespace StudySprintPro
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblWelcome = new Label();
            btnAddSession = new Button();
            btnViewReports = new Button();
            btnExit = new Button();
            lblSummary = new Label();
            SuspendLayout();
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Location = new Point(206, 28);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(293, 30);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome to StudySprint Pro!\nUse the buttons below to manage your study sessions.";
            // 
            // btnAddSession
            // 
            btnAddSession.Location = new Point(175, 176);
            btnAddSession.Name = "btnAddSession";
            btnAddSession.Size = new Size(90, 23);
            btnAddSession.TabIndex = 1;
            btnAddSession.Text = "Add Session";
            btnAddSession.UseVisualStyleBackColor = true;
            btnAddSession.Click += btnAddSession_Click;
            // 
            // btnViewReports
            // 
            btnViewReports.Location = new Point(319, 176);
            btnViewReports.Name = "btnViewReports";
            btnViewReports.Size = new Size(85, 23);
            btnViewReports.TabIndex = 2;
            btnViewReports.Text = "View Reports";
            btnViewReports.UseVisualStyleBackColor = true;
            btnViewReports.Click += btnViewReports_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(479, 180);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(75, 23);
            btnExit.TabIndex = 3;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // lblSummary
            // 
            lblSummary.AutoSize = true;
            lblSummary.Location = new Point(245, 272);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(61, 15);
            lblSummary.TabIndex = 4;
            lblSummary.Text = "Summary:";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblSummary);
            Controls.Add(btnExit);
            Controls.Add(btnViewReports);
            Controls.Add(btnAddSession);
            Controls.Add(lblWelcome);
            Name = "MainForm";
            Text = "Main Form";
            Load += MainForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblWelcome;
        private Button btnAddSession;
        private Button btnViewReports;
        private Button btnExit;
        private Label lblSummary;
    }
}
