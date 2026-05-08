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
            txtBuilding = new TextBox();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            txtCity = new TextBox();
            txtPhone = new TextBox();
            txtStreet = new TextBox();
            btnOperation = new Button();
            dgvStudents = new DataGridView();
            Route = new ComboBox();
            AssignedBus = new ComboBox();
            AssignedModerator = new ComboBox();
            btnClear = new Button();
            groupBox1 = new GroupBox();
            dtpDateOfBirth = new DateTimePicker();
            operationType = new ComboBox();
            btnDisplayAll = new Button();
            searchLabel = new Label();
            searchBy = new ComboBox();
            lblUpdateInfo = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(5, 22);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(79, 20);
            label1.TabIndex = 0;
            label1.Text = "Student ID";
            label1.Click += label1_Click;
            // 
            // txtStudentID
            // 
            txtStudentID.Location = new Point(5, 44);
            txtStudentID.Margin = new Padding(2);
            txtStudentID.Name = "txtStudentID";
            txtStudentID.Size = new Size(121, 27);
            txtStudentID.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(140, 22);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(77, 20);
            label2.TabIndex = 2;
            label2.Text = "First name";
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(140, 44);
            txtFirstName.Margin = new Padding(2);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(121, 27);
            txtFirstName.TabIndex = 3;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(276, 44);
            txtLastName.Margin = new Padding(2);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(121, 27);
            txtLastName.TabIndex = 4;
            txtLastName.TextChanged += txtLastName_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(276, 22);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(76, 20);
            label3.TabIndex = 5;
            label3.Text = "Last name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(5, 71);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(94, 20);
            label4.TabIndex = 6;
            label4.Text = "Date of birth";
            // 
            // txtBuilding
            // 
            txtBuilding.Location = new Point(5, 143);
            txtBuilding.Margin = new Padding(2);
            txtBuilding.Name = "txtBuilding";
            txtBuilding.Size = new Size(121, 27);
            txtBuilding.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(5, 121);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(64, 20);
            label5.TabIndex = 9;
            label5.Text = "Building";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(276, 121);
            label6.Margin = new Padding(2, 0, 2, 0);
            label6.Name = "label6";
            label6.Size = new Size(34, 20);
            label6.TabIndex = 10;
            label6.Text = "City";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(5, 178);
            label7.Margin = new Padding(2, 0, 2, 0);
            label7.Name = "label7";
            label7.Size = new Size(105, 20);
            label7.TabIndex = 11;
            label7.Text = "Phone number";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(140, 121);
            label8.Margin = new Padding(2, 0, 2, 0);
            label8.Name = "label8";
            label8.Size = new Size(48, 20);
            label8.TabIndex = 12;
            label8.Text = "Street";
            // 
            // txtCity
            // 
            txtCity.Location = new Point(276, 143);
            txtCity.Margin = new Padding(2);
            txtCity.Name = "txtCity";
            txtCity.Size = new Size(121, 27);
            txtCity.TabIndex = 13;
            txtCity.TextChanged += textBox2_TextChanged;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(5, 200);
            txtPhone.Margin = new Padding(2);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(121, 27);
            txtPhone.TabIndex = 14;
            // 
            // txtStreet
            // 
            txtStreet.Location = new Point(140, 143);
            txtStreet.Margin = new Padding(2);
            txtStreet.Name = "txtStreet";
            txtStreet.Size = new Size(121, 27);
            txtStreet.TabIndex = 15;
            // 
            // btnOperation
            // 
            btnOperation.BackColor = Color.Green;
            btnOperation.Location = new Point(10, 558);
            btnOperation.Margin = new Padding(2);
            btnOperation.Name = "btnOperation";
            btnOperation.Size = new Size(120, 27);
            btnOperation.TabIndex = 16;
            btnOperation.Text = "Add ";
            btnOperation.UseVisualStyleBackColor = false;
            btnOperation.Click += btnAdd_Click;
            // 
            // dgvStudents
            // 
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(426, 11);
            dgvStudents.Margin = new Padding(2);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.RowHeadersWidth = 62;
            dgvStudents.Size = new Size(507, 320);
            dgvStudents.TabIndex = 19;
            // 
            // Route
            // 
            Route.FormattingEnabled = true;
            Route.Location = new Point(11, 484);
            Route.Margin = new Padding(2);
            Route.Name = "Route";
            Route.Size = new Size(168, 28);
            Route.TabIndex = 20;
            Route.Text = "Route";
            // 
            // AssignedBus
            // 
            AssignedBus.FormattingEnabled = true;
            AssignedBus.Location = new Point(11, 392);
            AssignedBus.Margin = new Padding(2);
            AssignedBus.Name = "AssignedBus";
            AssignedBus.Size = new Size(168, 28);
            AssignedBus.TabIndex = 21;
            AssignedBus.Text = "Assigned Bus";
            // 
            // AssignedModerator
            // 
            AssignedModerator.FormattingEnabled = true;
            AssignedModerator.Location = new Point(11, 439);
            AssignedModerator.Margin = new Padding(2);
            AssignedModerator.Name = "AssignedModerator";
            AssignedModerator.Size = new Size(168, 28);
            AssignedModerator.TabIndex = 22;
            AssignedModerator.Text = "Assigned Moderator";
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Yellow;
            btnClear.Location = new Point(134, 557);
            btnClear.Margin = new Padding(2);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(115, 27);
            btnClear.TabIndex = 24;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dtpDateOfBirth);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtStudentID);
            groupBox1.Controls.Add(txtFirstName);
            groupBox1.Controls.Add(txtLastName);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtBuilding);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(txtStreet);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(txtPhone);
            groupBox1.Controls.Add(txtCity);
            groupBox1.Location = new Point(11, 147);
            groupBox1.Margin = new Padding(2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(2);
            groupBox1.Size = new Size(411, 241);
            groupBox1.TabIndex = 25;
            groupBox1.TabStop = false;
            groupBox1.Text = "Student info";
            // 
            // dtpDateOfBirth
            // 
            dtpDateOfBirth.Location = new Point(5, 91);
            dtpDateOfBirth.Name = "dtpDateOfBirth";
            dtpDateOfBirth.Size = new Size(250, 27);
            dtpDateOfBirth.TabIndex = 16;
            // 
            // operationType
            // 
            operationType.FormattingEnabled = true;
            operationType.Items.AddRange(new object[] { "Add", "Update", "Delete Student", "Delete Phone", "Search" });
            operationType.Location = new Point(10, 12);
            operationType.Name = "operationType";
            operationType.Size = new Size(151, 28);
            operationType.TabIndex = 27;
            operationType.SelectedIndexChanged += operationType_SelectedIndexChanged;
            // 
            // btnDisplayAll
            // 
            btnDisplayAll.Location = new Point(628, 419);
            btnDisplayAll.Name = "btnDisplayAll";
            btnDisplayAll.Size = new Size(94, 29);
            btnDisplayAll.TabIndex = 28;
            btnDisplayAll.Text = "Display All";
            btnDisplayAll.UseVisualStyleBackColor = true;
            btnDisplayAll.Click += btnDisplayAll_Click_1;
            // 
            // searchLabel
            // 
            searchLabel.AutoSize = true;
            searchLabel.Location = new Point(10, 66);
            searchLabel.Name = "searchLabel";
            searchLabel.Size = new Size(73, 20);
            searchLabel.TabIndex = 30;
            searchLabel.Text = "Search by";
            // 
            // searchBy
            // 
            searchBy.FormattingEnabled = true;
            searchBy.Items.AddRange(new object[] { "Student ID", "First name", "Last name", "Date of birth", "Building", "Street", "City", "Phone number", "Bus", "Moderator", "Route" });
            searchBy.Location = new Point(10, 89);
            searchBy.Name = "searchBy";
            searchBy.Size = new Size(151, 28);
            searchBy.TabIndex = 29;
            searchBy.SelectedIndexChanged += searchBy_SelectedIndexChanged;
            // 
            // lblUpdateInfo
            // 
            lblUpdateInfo.AutoEllipsis = true;
            lblUpdateInfo.Location = new Point(180, 12);
            lblUpdateInfo.Name = "lblUpdateInfo";
            lblUpdateInfo.Size = new Size(240, 40);
            lblUpdateInfo.TabIndex = 31;
            lblUpdateInfo.TextAlign = ContentAlignment.MiddleLeft;
            lblUpdateInfo.Visible = false;
            // 
            // StudentForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(942, 595);
            Controls.Add(searchLabel);
            Controls.Add(searchBy);
            Controls.Add(lblUpdateInfo);
            Controls.Add(btnDisplayAll);
            Controls.Add(operationType);
            Controls.Add(groupBox1);
            Controls.Add(btnClear);
            Controls.Add(dgvStudents);
            Controls.Add(AssignedModerator);
            Controls.Add(btnOperation);
            Controls.Add(AssignedBus);
            Controls.Add(Route);
            Margin = new Padding(2);
            Name = "StudentForm";
            RightToLeftLayout = true;
            Text = "Student Management System";
            Load += StudentForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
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
        private TextBox txtBuilding;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox txtCity;
        private TextBox txtPhone;
        private TextBox txtStreet;
        private Button btnOperation;
        private DataGridView dgvStudents;
        private ComboBox searchBy;
        private ComboBox AssignedBus;
        private ComboBox AssignedModerator;
        private ComboBox Route;
        private Button btnClear;
        private GroupBox groupBox1;
        private ComboBox operationType;
        private Button btnDisplayAll;
        private Label searchLabel;
        private DateTimePicker dtpDateOfBirth;
        private Label lblUpdateInfo;
    }
}