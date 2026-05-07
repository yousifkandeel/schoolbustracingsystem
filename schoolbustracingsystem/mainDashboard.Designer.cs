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
            btnManageStudents = new Button();
            btnManageBus = new Button();
            button1btnDriver = new Button();
            btnModerator = new Button();
            SuspendLayout();
            // 
            // btnManageStudents
            // 
            btnManageStudents.Location = new Point(50, 37);
            btnManageStudents.Name = "btnManageStudents";
            btnManageStudents.Size = new Size(200, 100);
            btnManageStudents.TabIndex = 0;
            btnManageStudents.Text = " Manage Students";
            btnManageStudents.UseVisualStyleBackColor = true;
            btnManageStudents.Click += button1_Click;
            // 
            // btnManageBus
            // 
            btnManageBus.Location = new Point(50, 143);
            btnManageBus.Name = "btnManageBus";
            btnManageBus.Size = new Size(200, 100);
            btnManageBus.TabIndex = 1;
            btnManageBus.Text = "Manage bus and operations";
            btnManageBus.UseVisualStyleBackColor = true;
            btnManageBus.Click += button1_Click_1;
            // 
            // button1btnDriver
            // 
            button1btnDriver.Location = new Point(50, 249);
            button1btnDriver.Name = "button1btnDriver";
            button1btnDriver.Size = new Size(200, 100);
            button1btnDriver.TabIndex = 2;
            button1btnDriver.Text = "Manage drivers";
            button1btnDriver.UseVisualStyleBackColor = true;
            // 
            // btnModerator
            // 
            btnModerator.Location = new Point(50, 355);
            btnModerator.Name = "btnModerator";
            btnModerator.Size = new Size(200, 100);
            btnModerator.TabIndex = 3;
            btnModerator.Text = "Manage moderators";
            btnModerator.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1178, 744);
            Controls.Add(btnModerator);
            Controls.Add(button1btnDriver);
            Controls.Add(btnManageBus);
            Controls.Add(btnManageStudents);
            Name = "Form1";
            Text = "School Bus tracking system";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnManageStudents;
        private Button btnManageBus;
        private Button button1btnDriver;
        private Button btnModerator;
    }
}
