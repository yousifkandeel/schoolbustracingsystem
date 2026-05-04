namespace schoolbustracingsystem
{
    partial class StudentForm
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
            label1 = new Label();
            txtStudentID = new TextBox();
            label2 = new Label();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            label3 = new Label();
            label4 = new Label();
            dtpDOB = new TextBox();
            txtBuilding = new TextBox();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            txtCity = new TextBox();
            txtPhone = new TextBox();
            txtStreet = new TextBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            dgvStudents = new DataGridView();
            Route = new ComboBox();
            AssignedBus = new ComboBox();
            AssignedModerator = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(31, 46);
            label1.Name = "label1";
            label1.Size = new Size(96, 25);
            label1.TabIndex = 0;
            label1.Text = "Student ID";
            label1.Click += label1_Click;
            // 
            // txtStudentID
            // 
            txtStudentID.Location = new Point(31, 74);
            txtStudentID.Name = "txtStudentID";
            txtStudentID.Size = new Size(150, 31);
            txtStudentID.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(200, 46);
            label2.Name = "label2";
            label2.Size = new Size(94, 25);
            label2.TabIndex = 2;
            label2.Text = "First name";
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(200, 74);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(150, 31);
            txtFirstName.TabIndex = 3;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(370, 74);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(150, 31);
            txtLastName.TabIndex = 4;
            txtLastName.TextChanged += txtLastName_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(370, 46);
            label3.Name = "label3";
            label3.Size = new Size(92, 25);
            label3.TabIndex = 5;
            label3.Text = "Last name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(31, 108);
            label4.Name = "label4";
            label4.Size = new Size(113, 25);
            label4.TabIndex = 6;
            label4.Text = "Date of birth";
            // 
            // dtpDOB
            // 
            dtpDOB.Location = new Point(31, 136);
            dtpDOB.Name = "dtpDOB";
            dtpDOB.Size = new Size(150, 31);
            dtpDOB.TabIndex = 7;
            // 
            // txtBuilding
            // 
            txtBuilding.Location = new Point(31, 198);
            txtBuilding.Name = "txtBuilding";
            txtBuilding.Size = new Size(150, 31);
            txtBuilding.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(31, 170);
            label5.Name = "label5";
            label5.Size = new Size(76, 25);
            label5.TabIndex = 9;
            label5.Text = "Building";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(370, 170);
            label6.Name = "label6";
            label6.Size = new Size(42, 25);
            label6.TabIndex = 10;
            label6.Text = "City";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(31, 241);
            label7.Name = "label7";
            label7.Size = new Size(129, 25);
            label7.TabIndex = 11;
            label7.Text = "Phone number";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(200, 170);
            label8.Name = "label8";
            label8.Size = new Size(57, 25);
            label8.TabIndex = 12;
            label8.Text = "Street";
            // 
            // txtCity
            // 
            txtCity.Location = new Point(370, 198);
            txtCity.Name = "txtCity";
            txtCity.Size = new Size(150, 31);
            txtCity.TabIndex = 13;
            txtCity.TextChanged += textBox2_TextChanged;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(31, 269);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(150, 31);
            txtPhone.TabIndex = 14;
            // 
            // txtStreet
            // 
            txtStreet.Location = new Point(200, 198);
            txtStreet.Name = "txtStreet";
            txtStreet.Size = new Size(150, 31);
            txtStreet.TabIndex = 15;
            // 
            // button1
            // 
            button1.BackColor = Color.Green;
            button1.Location = new Point(31, 652);
            button1.Name = "button1";
            button1.Size = new Size(150, 34);
            button1.TabIndex = 16;
            button1.Text = "Add student";
            button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(128, 128, 255);
            button2.Location = new Point(200, 652);
            button2.Name = "button2";
            button2.Size = new Size(150, 34);
            button2.TabIndex = 17;
            button2.Text = "Update student";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.Red;
            button3.Location = new Point(1002, 652);
            button3.Name = "button3";
            button3.Size = new Size(148, 34);
            button3.TabIndex = 18;
            button3.Text = "Delete student";
            button3.UseVisualStyleBackColor = false;
            // 
            // dgvStudents
            // 
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(580, 46);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.RowHeadersWidth = 62;
            dgvStudents.Size = new Size(570, 449);
            dgvStudents.TabIndex = 19;
            // 
            // Route
            // 
            Route.FormattingEnabled = true;
            Route.Location = new Point(31, 439);
            Route.Name = "Route";
            Route.Size = new Size(209, 33);
            Route.TabIndex = 20;
            Route.Text = "Route";
            // 
            // AssignedBus
            // 
            AssignedBus.FormattingEnabled = true;
            AssignedBus.Location = new Point(31, 324);
            AssignedBus.Name = "AssignedBus";
            AssignedBus.Size = new Size(209, 33);
            AssignedBus.TabIndex = 21;
            AssignedBus.Text = "Assigned Bus";
            // 
            // AssignedModerator
            // 
            AssignedModerator.FormattingEnabled = true;
            AssignedModerator.Location = new Point(31, 383);
            AssignedModerator.Name = "AssignedModerator";
            AssignedModerator.Size = new Size(209, 33);
            AssignedModerator.TabIndex = 22;
            AssignedModerator.Text = "Assigned Moderator";
            // 
            // StudentForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1178, 744);
            Controls.Add(txtStudentID);
            Controls.Add(label1);
            Controls.Add(AssignedModerator);
            Controls.Add(AssignedBus);
            Controls.Add(Route);
            Controls.Add(dgvStudents);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(txtStreet);
            Controls.Add(txtPhone);
            Controls.Add(txtCity);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(txtBuilding);
            Controls.Add(dtpDOB);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Controls.Add(label2);
            Name = "StudentForm";
            RightToLeftLayout = true;
            Text = "Student Management System";
            Load += StudentForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtStudentID;
        private Label label2;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private Label label3;
        private Label label4;
        private TextBox dtpDOB;
        private TextBox txtBuilding;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox txtCity;
        private TextBox txtPhone;
        private TextBox txtStreet;
        private Button button1;
        private Button button2;
        private Button button3;
        private DataGridView dgvStudents;
        private ComboBox comboBox1;
        private ComboBox AssignedBus;
        private ComboBox AssignedModerator;
        private ComboBox Route;
    }
}