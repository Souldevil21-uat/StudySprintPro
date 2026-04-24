namespace StudySprintPro
{
    partial class SessionEntryForm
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
            txtTitle = new TextBox();
            lblTitle = new Label();
            txtSubject = new TextBox();
            lblSubject = new Label();
            txtMinutes = new TextBox();
            lblMinutes = new Label();
            lblProductivity = new Label();
            btnSaveSession = new Button();
            cboProductivity = new ComboBox();
            SuspendLayout();
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(131, 104);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(100, 23);
            txtTitle.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(131, 86);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(30, 15);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Title";
            // 
            // txtSubject
            // 
            txtSubject.Location = new Point(131, 172);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new Size(100, 23);
            txtSubject.TabIndex = 2;
            // 
            // lblSubject
            // 
            lblSubject.AutoSize = true;
            lblSubject.Location = new Point(131, 154);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(46, 15);
            lblSubject.TabIndex = 3;
            lblSubject.Text = "Subject";
            // 
            // txtMinutes
            // 
            txtMinutes.Location = new Point(304, 104);
            txtMinutes.Name = "txtMinutes";
            txtMinutes.Size = new Size(100, 23);
            txtMinutes.TabIndex = 4;
            // 
            // lblMinutes
            // 
            lblMinutes.AutoSize = true;
            lblMinutes.Location = new Point(305, 81);
            lblMinutes.Name = "lblMinutes";
            lblMinutes.Size = new Size(50, 15);
            lblMinutes.TabIndex = 5;
            lblMinutes.Text = "Minutes";
            // 
            // lblProductivity
            // 
            lblProductivity.AutoSize = true;
            lblProductivity.Location = new Point(309, 152);
            lblProductivity.Name = "lblProductivity";
            lblProductivity.Size = new Size(71, 15);
            lblProductivity.TabIndex = 7;
            lblProductivity.Text = "Productivity";
            // 
            // btnSaveSession
            // 
            btnSaveSession.Location = new Point(216, 262);
            btnSaveSession.Name = "btnSaveSession";
            btnSaveSession.Size = new Size(92, 23);
            btnSaveSession.TabIndex = 8;
            btnSaveSession.Text = "Save Session";
            btnSaveSession.UseVisualStyleBackColor = true;
            btnSaveSession.Click += btnSaveSession_Click;
            // 
            // cboProductivity
            // 
            cboProductivity.FormattingEnabled = true;
            cboProductivity.Location = new Point(307, 176);
            cboProductivity.Name = "cboProductivity";
            cboProductivity.Size = new Size(121, 23);
            cboProductivity.TabIndex = 9;
            // 
            // SessionEntryForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(cboProductivity);
            Controls.Add(btnSaveSession);
            Controls.Add(lblProductivity);
            Controls.Add(lblMinutes);
            Controls.Add(txtMinutes);
            Controls.Add(lblSubject);
            Controls.Add(txtSubject);
            Controls.Add(lblTitle);
            Controls.Add(txtTitle);
            Name = "SessionEntryForm";
            Text = "SessionEntryForm";
            Load += SessionEntryForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtTitle;
        private Label lblTitle;
        private TextBox txtSubject;
        private Label lblSubject;
        private TextBox txtMinutes;
        private Label lblMinutes;
        private Label lblProductivity;
        private Button btnSaveSession;
        private ComboBox cboProductivity;
    }
}