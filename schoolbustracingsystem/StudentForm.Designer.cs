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
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            dgvStudents = new DataGridView();
            Route = new ComboBox();
            AssignedBus = new ComboBox();
            AssignedModerator = new ComboBox();
            btnClear = new Button();
            groupBox1 = new GroupBox();
            btnReturn = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 27);
            label1.Name = "label1";
            label1.Size = new Size(96, 25);
            label1.TabIndex = 0;
            label1.Text = "Student ID";
            label1.Click += label1_Click;
            // 
            // txtStudentID
            // 
            txtStudentID.Location = new Point(6, 55);
            txtStudentID.Name = "txtStudentID";
            txtStudentID.Size = new Size(150, 31);
            txtStudentID.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(175, 27);
            label2.Name = "label2";
            label2.Size = new Size(94, 25);
            label2.TabIndex = 2;
            label2.Text = "First name";
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(175, 55);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(150, 31);
            txtFirstName.TabIndex = 3;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(345, 55);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(150, 31);
            txtLastName.TabIndex = 4;
            txtLastName.TextChanged += txtLastName_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(345, 27);
            label3.Name = "label3";
            label3.Size = new Size(92, 25);
            label3.TabIndex = 5;
            label3.Text = "Last name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 89);
            label4.Name = "label4";
            label4.Size = new Size(113, 25);
            label4.TabIndex = 6;
            label4.Text = "Date of birth";
            // 
            // dtpDOB
            // 
            dtpDOB.Location = new Point(6, 117);
            dtpDOB.Name = "dtpDOB";
            dtpDOB.Size = new Size(150, 31);
            dtpDOB.TabIndex = 7;
            // 
            // txtBuilding
            // 
            txtBuilding.Location = new Point(6, 179);
            txtBuilding.Name = "txtBuilding";
            txtBuilding.Size = new Size(150, 31);
            txtBuilding.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 151);
            label5.Name = "label5";
            label5.Size = new Size(76, 25);
            label5.TabIndex = 9;
            label5.Text = "Building";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(345, 151);
            label6.Name = "label6";
            label6.Size = new Size(42, 25);
            label6.TabIndex = 10;
            label6.Text = "City";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 222);
            label7.Name = "label7";
            label7.Size = new Size(129, 25);
            label7.TabIndex = 11;
            label7.Text = "Phone number";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(175, 151);
            label8.Name = "label8";
            label8.Size = new Size(57, 25);
            label8.TabIndex = 12;
            label8.Text = "Street";
            // 
            // txtCity
            // 
            txtCity.Location = new Point(345, 179);
            txtCity.Name = "txtCity";
            txtCity.Size = new Size(150, 31);
            txtCity.TabIndex = 13;
            txtCity.TextChanged += textBox2_TextChanged;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(6, 250);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(150, 31);
            txtPhone.TabIndex = 14;
            // 
            // txtStreet
            // 
            txtStreet.Location = new Point(175, 179);
            txtStreet.Name = "txtStreet";
            txtStreet.Size = new Size(150, 31);
            txtStreet.TabIndex = 15;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Green;
            btnAdd.Location = new Point(12, 698);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(150, 34);
            btnAdd.TabIndex = 16;
            btnAdd.Text = "Add student";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(128, 128, 255);
            btnUpdate.Location = new Point(168, 698);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(150, 34);
            btnUpdate.TabIndex = 17;
            btnUpdate.Text = "Update student";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += button2_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Red;
            btnDelete.Location = new Point(1018, 698);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(148, 34);
            btnDelete.TabIndex = 18;
            btnDelete.Text = "Delete student";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // dgvStudents
            // 
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(666, 14);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.RowHeadersWidth = 62;
            dgvStudents.Size = new Size(500, 400);
            dgvStudents.TabIndex = 19;
            // 
            // Route
            // 
            Route.FormattingEnabled = true;
            Route.Location = new Point(12, 535);
            Route.Name = "Route";
            Route.Size = new Size(209, 33);
            Route.TabIndex = 20;
            Route.Text = "Route";
            // 
            // AssignedBus
            // 
            AssignedBus.FormattingEnabled = true;
            AssignedBus.Location = new Point(12, 420);
            AssignedBus.Name = "AssignedBus";
            AssignedBus.Size = new Size(209, 33);
            AssignedBus.TabIndex = 21;
            AssignedBus.Text = "Assigned Bus";
            // 
            // AssignedModerator
            // 
            AssignedModerator.FormattingEnabled = true;
            AssignedModerator.Location = new Point(12, 479);
            AssignedModerator.Name = "AssignedModerator";
            AssignedModerator.Size = new Size(209, 33);
            AssignedModerator.TabIndex = 22;
            AssignedModerator.Text = "Assigned Moderator";
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Yellow;
            btnClear.Location = new Point(868, 698);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(144, 34);
            btnClear.TabIndex = 24;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtStudentID);
            groupBox1.Controls.Add(txtFirstName);
            groupBox1.Controls.Add(txtLastName);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(dtpDOB);
            groupBox1.Controls.Add(txtBuilding);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(txtStreet);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(txtPhone);
            groupBox1.Controls.Add(txtCity);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(514, 402);
            groupBox1.TabIndex = 25;
            groupBox1.TabStop = false;
            groupBox1.Text = "Student info";
            // 
            // btnReturn
            // 
            btnReturn.Location = new Point(540, 698);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(112, 34);
            btnReturn.TabIndex = 26;
            btnReturn.Text = "Return Back";
            btnReturn.UseVisualStyleBackColor = true;
            // 
            // StudentForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1178, 744);
            Controls.Add(btnReturn);
            Controls.Add(groupBox1);
            Controls.Add(btnClear);
            Controls.Add(dgvStudents);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(AssignedModerator);
            Controls.Add(btnAdd);
            Controls.Add(AssignedBus);
            Controls.Add(Route);
            Name = "StudentForm";
            RightToLeftLayout = true;
            Text = "Student Management System";
            Load += StudentForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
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
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private DataGridView dgvStudents;
        private ComboBox comboBox1;
        private ComboBox AssignedBus;
        private ComboBox AssignedModerator;
        private ComboBox Route;
        private Button btnClear;
        private GroupBox groupBox1;
        private Button btnReturn;
    }
}