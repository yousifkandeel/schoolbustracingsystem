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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            btnManageStudents = new Button();
            btnManageBus = new Button();
            button1btnDriver = new Button();
            btnModerator = new Button();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // btnManageStudents
            // 
            btnManageStudents.Location = new Point(40, 30);
            btnManageStudents.Margin = new Padding(2);
            btnManageStudents.Name = "btnManageStudents";
            btnManageStudents.Size = new Size(160, 80);
            btnManageStudents.TabIndex = 0;
            btnManageStudents.Text = " Manage Students";
            btnManageStudents.UseVisualStyleBackColor = true;
            btnManageStudents.Click += button1_Click;
            // 
            // btnManageBus
            // 
            btnManageBus.Location = new Point(40, 114);
            btnManageBus.Margin = new Padding(2);
            btnManageBus.Name = "btnManageBus";
            btnManageBus.Size = new Size(160, 80);
            btnManageBus.TabIndex = 1;
            btnManageBus.Text = "Manage bus and operations";
            btnManageBus.UseVisualStyleBackColor = true;
            btnManageBus.Click += button1_Click_1;
            // 
            // button1btnDriver
            // 
            button1btnDriver.Location = new Point(40, 199);
            button1btnDriver.Margin = new Padding(2);
            button1btnDriver.Name = "button1btnDriver";
            button1btnDriver.Size = new Size(160, 80);
            button1btnDriver.TabIndex = 2;
            button1btnDriver.Text = "Manage drivers";
            button1btnDriver.UseVisualStyleBackColor = true;
            button1btnDriver.Click += button1btnDriver_Click;
            // 
            // btnModerator
            // 
            btnModerator.Location = new Point(40, 284);
            btnModerator.Margin = new Padding(2);
            btnModerator.Name = "btnModerator";
            btnModerator.Size = new Size(160, 80);
            btnModerator.TabIndex = 3;
            btnModerator.Text = "Manage moderators";
            btnModerator.UseVisualStyleBackColor = true;
            btnModerator.Click += btnModerator_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(205, 135);
            label1.Name = "label1";
            label1.Size = new Size(375, 40);
            label1.TabIndex = 4;
            label1.Text = "In Add, if you add both route and bus at the same time.\r\nThe route will be assigned to the bus.";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(245, 376);
            label2.Name = "label2";
            label2.Size = new Size(434, 120);
            label2.TabIndex = 5;
            label2.Text = resources.GetString("label2.Text");
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(942, 595);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnModerator);
            Controls.Add(button1btnDriver);
            Controls.Add(btnManageBus);
            Controls.Add(btnManageStudents);
            Margin = new Padding(2);
            Name = "Form1";
            Text = "School Bus tracking system";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnManageStudents;
        private Button btnManageBus;
        private Button button1btnDriver;
        private Button btnModerator;
        private Label label1;
        private Label label2;
    }
}
