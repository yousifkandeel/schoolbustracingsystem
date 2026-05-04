namespace schoolbustracingsystem
{
    partial class assignmentForm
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
            grpAssignment = new GroupBox();
            cmbModerator = new ComboBox();
            cmbBus = new ComboBox();
            dtpAssignmentDate = new ComboBox();
            label1 = new Label();
            grpAssignment.SuspendLayout();
            SuspendLayout();
            // 
            // grpAssignment
            // 
            grpAssignment.Controls.Add(label1);
            grpAssignment.Controls.Add(dtpAssignmentDate);
            grpAssignment.Controls.Add(cmbBus);
            grpAssignment.Controls.Add(cmbModerator);
            grpAssignment.Location = new Point(29, 34);
            grpAssignment.Name = "grpAssignment";
            grpAssignment.Size = new Size(371, 247);
            grpAssignment.TabIndex = 0;
            grpAssignment.TabStop = false;
            grpAssignment.Text = "Manage Bus Assignments";
            // 
            // cmbModerator
            // 
            cmbModerator.FormattingEnabled = true;
            cmbModerator.Location = new Point(20, 53);
            cmbModerator.Name = "cmbModerator";
            cmbModerator.Size = new Size(182, 33);
            cmbModerator.TabIndex = 0;
            cmbModerator.Text = "Moderator";
            // 
            // cmbBus
            // 
            cmbBus.FormattingEnabled = true;
            cmbBus.Location = new Point(20, 104);
            cmbBus.Name = "cmbBus";
            cmbBus.Size = new Size(182, 33);
            cmbBus.TabIndex = 1;
            cmbBus.Text = "Bus";
            // 
            // dtpAssignmentDate
            // 
            dtpAssignmentDate.FormattingEnabled = true;
            dtpAssignmentDate.Location = new Point(20, 181);
            dtpAssignmentDate.Name = "dtpAssignmentDate";
            dtpAssignmentDate.Size = new Size(182, 33);
            dtpAssignmentDate.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 153);
            label1.Name = "label1";
            label1.Size = new Size(189, 25);
            label1.TabIndex = 3;
            label1.Text = "Assignment Start Date";
            label1.Click += label1_Click;
            // 
            // assignmentForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1178, 744);
            Controls.Add(grpAssignment);
            Name = "assignmentForm";
            Text = "Bus Assignments";
            grpAssignment.ResumeLayout(false);
            grpAssignment.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpAssignment;
        private ComboBox dtpAssignmentDate;
        private ComboBox cmbBus;
        private ComboBox cmbModerator;
        private Label label1;
    }
}