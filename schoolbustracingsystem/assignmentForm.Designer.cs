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
            IDLabel = new Label();
            txtID = new TextBox();
            txtPhone = new TextBox();
            txtSSN = new TextBox();
            txtLicence = new TextBox();
            txtName = new TextBox();
            label4 = new Label();
            label2 = new Label();
            label3 = new Label();
            label1 = new Label();
            cmbAssignedBus = new ComboBox();
            dataGridView1 = new DataGridView();
            btnOperation = new Button();
            btnclear = new Button();
            operationType = new ComboBox();
            btnDisplayAll = new Button();
            SearchBy = new ComboBox();
            searchLabel = new Label();
            txtLName = new TextBox();
            label5 = new Label();
            grpAssignment.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // grpAssignment
            // 
            grpAssignment.Controls.Add(txtLName);
            grpAssignment.Controls.Add(label5);
            grpAssignment.Controls.Add(IDLabel);
            grpAssignment.Controls.Add(txtID);
            grpAssignment.Controls.Add(txtPhone);
            grpAssignment.Controls.Add(txtSSN);
            grpAssignment.Controls.Add(txtLicence);
            grpAssignment.Controls.Add(txtName);
            grpAssignment.Controls.Add(label4);
            grpAssignment.Controls.Add(label2);
            grpAssignment.Controls.Add(label3);
            grpAssignment.Controls.Add(label1);
            grpAssignment.Location = new Point(10, 150);
            grpAssignment.Margin = new Padding(2);
            grpAssignment.Name = "grpAssignment";
            grpAssignment.Padding = new Padding(2);
            grpAssignment.Size = new Size(316, 345);
            grpAssignment.TabIndex = 0;
            grpAssignment.TabStop = false;
            grpAssignment.Text = "Driver info";
            // 
            // IDLabel
            // 
            IDLabel.AutoSize = true;
            IDLabel.Location = new Point(6, 22);
            IDLabel.Name = "IDLabel";
            IDLabel.Size = new Size(68, 20);
            IDLabel.TabIndex = 10;
            IDLabel.Text = "Driver ID";
            IDLabel.Click += label5_Click;
            // 
            // txtID
            // 
            txtID.Location = new Point(6, 49);
            txtID.Name = "txtID";
            txtID.Size = new Size(125, 27);
            txtID.TabIndex = 9;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(5, 203);
            txtPhone.Margin = new Padding(2);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(121, 27);
            txtPhone.TabIndex = 8;
            // 
            // txtSSN
            // 
            txtSSN.Location = new Point(5, 101);
            txtSSN.Margin = new Padding(2);
            txtSSN.Name = "txtSSN";
            txtSSN.Size = new Size(121, 27);
            txtSSN.TabIndex = 7;
            // 
            // txtLicence
            // 
            txtLicence.Location = new Point(5, 152);
            txtLicence.Margin = new Padding(2);
            txtLicence.Name = "txtLicence";
            txtLicence.Size = new Size(121, 27);
            txtLicence.TabIndex = 3;
            // 
            // txtName
            // 
            txtName.Location = new Point(5, 254);
            txtName.Margin = new Padding(2);
            txtName.Name = "txtName";
            txtName.Size = new Size(121, 27);
            txtName.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 181);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(50, 20);
            label4.TabIndex = 5;
            label4.Text = "Phone";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(5, 79);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(80, 20);
            label2.TabIndex = 3;
            label2.Text = "Driver SSN";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(5, 130);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(58, 20);
            label3.TabIndex = 4;
            label3.Text = "Licence";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 232);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(80, 20);
            label1.TabIndex = 3;
            label1.Text = "First Name";
            label1.Click += label1_Click;
            // 
            // cmbAssignedBus
            // 
            cmbAssignedBus.FormattingEnabled = true;
            cmbAssignedBus.Location = new Point(10, 499);
            cmbAssignedBus.Margin = new Padding(2);
            cmbAssignedBus.Name = "cmbAssignedBus";
            cmbAssignedBus.Size = new Size(146, 28);
            cmbAssignedBus.TabIndex = 1;
            cmbAssignedBus.Text = "Assigned Bus";
            cmbAssignedBus.SelectedIndexChanged += cmbBus_SelectedIndexChanged;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(533, 10);
            dataGridView1.Margin = new Padding(2);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(400, 320);
            dataGridView1.TabIndex = 2;
            // 
            // btnOperation
            // 
            btnOperation.BackColor = Color.Lime;
            btnOperation.Location = new Point(10, 558);
            btnOperation.Margin = new Padding(2);
            btnOperation.Name = "btnOperation";
            btnOperation.Size = new Size(90, 27);
            btnOperation.TabIndex = 3;
            btnOperation.Text = "Add";
            btnOperation.UseVisualStyleBackColor = false;
            btnOperation.Click += btnAdd_Click;
            // 
            // btnclear
            // 
            btnclear.BackColor = Color.Yellow;
            btnclear.Location = new Point(104, 558);
            btnclear.Margin = new Padding(2);
            btnclear.Name = "btnclear";
            btnclear.Size = new Size(90, 27);
            btnclear.TabIndex = 5;
            btnclear.Text = "Clear";
            btnclear.UseVisualStyleBackColor = false;
            btnclear.Click += btnclear_Click;
            // 
            // operationType
            // 
            operationType.FormattingEnabled = true;
            operationType.Items.AddRange(new object[] { "Add", "Update", "Delete Driver", "Delete Phone", "Search" });
            operationType.Location = new Point(16, 36);
            operationType.Name = "operationType";
            operationType.Size = new Size(151, 28);
            operationType.TabIndex = 8;
            operationType.SelectedIndexChanged += operationType_SelectedIndexChanged;
            // 
            // btnDisplayAll
            // 
            btnDisplayAll.Location = new Point(696, 431);
            btnDisplayAll.Name = "btnDisplayAll";
            btnDisplayAll.Size = new Size(94, 29);
            btnDisplayAll.TabIndex = 9;
            btnDisplayAll.Text = "Display All";
            btnDisplayAll.UseVisualStyleBackColor = true;
            btnDisplayAll.Click += button1_Click;
            // 
            // SearchBy
            // 
            SearchBy.FormattingEnabled = true;
            SearchBy.Items.AddRange(new object[] { "Driver ID", "Driver SSN", "Licence", "Phone", "First Name", "Last Name", "Bus" });
            SearchBy.Location = new Point(16, 106);
            SearchBy.Name = "SearchBy";
            SearchBy.Size = new Size(151, 28);
            SearchBy.TabIndex = 10;
            SearchBy.SelectedIndexChanged += SearchBy_SelectedIndexChanged;
            // 
            // searchLabel
            // 
            searchLabel.AutoSize = true;
            searchLabel.Location = new Point(16, 83);
            searchLabel.Name = "searchLabel";
            searchLabel.Size = new Size(73, 20);
            searchLabel.TabIndex = 11;
            searchLabel.Text = "Search by";
            // 
            // txtLName
            // 
            txtLName.Location = new Point(174, 254);
            txtLName.Margin = new Padding(2);
            txtLName.Name = "txtLName";
            txtLName.Size = new Size(121, 27);
            txtLName.TabIndex = 13;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(174, 232);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(79, 20);
            label5.TabIndex = 12;
            label5.Text = "Last Name";
            label5.Click += label5_Click_1;
            // 
            // assignmentForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(942, 595);
            Controls.Add(searchLabel);
            Controls.Add(SearchBy);
            Controls.Add(btnDisplayAll);
            Controls.Add(operationType);
            Controls.Add(btnclear);
            Controls.Add(btnOperation);
            Controls.Add(dataGridView1);
            Controls.Add(grpAssignment);
            Controls.Add(cmbAssignedBus);
            Margin = new Padding(2);
            Name = "assignmentForm";
            Text = "Bus Driver";
            Load += assignmentForm_Load;
            grpAssignment.ResumeLayout(false);
            grpAssignment.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpAssignment;
        private ComboBox cmbAssignedBus;
        private Label label1;
        private TextBox txtSSN;
        private TextBox txtLicence;
        private TextBox txtName;
        private Label label4;
        private Label label2;
        private Label label3;
        private TextBox txtPhone;
        private DataGridView dataGridView1;
        private Button btnOperation;
        private Button btnclear;
        private ComboBox operationType;
        private Button btnDisplayAll;
        private Label IDLabel;
        private TextBox txtID;
        private ComboBox SearchBy;
        private Label searchLabel;
        private TextBox txtLName;
        private Label label5;
    }
}