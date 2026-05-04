namespace schoolbustracingsystem
{
    partial class Form1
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
            ManageStudents = new Button();
            ManageBus = new Button();
            SuspendLayout();
            // 
            // ManageStudents
            // 
            ManageStudents.Location = new Point(50, 37);
            ManageStudents.Name = "ManageStudents";
            ManageStudents.Size = new Size(211, 83);
            ManageStudents.TabIndex = 0;
            ManageStudents.Text = " Manage Students";
            ManageStudents.UseVisualStyleBackColor = true;
            ManageStudents.Click += button1_Click;
            // 
            // ManageBus
            // 
            ManageBus.Location = new Point(50, 144);
            ManageBus.Name = "ManageBus";
            ManageBus.Size = new Size(211, 81);
            ManageBus.TabIndex = 1;
            ManageBus.Text = "Manage bus and operations";
            ManageBus.UseVisualStyleBackColor = true;
            ManageBus.Click += button1_Click_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1178, 744);
            Controls.Add(ManageBus);
            Controls.Add(ManageStudents);
            Name = "Form1";
            Text = "School Bus tracking system";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button ManageStudents;
        private Button ManageBus;
    }
}
