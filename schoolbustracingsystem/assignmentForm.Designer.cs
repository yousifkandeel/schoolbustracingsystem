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
            label1 = new Label();
            cmbAssignedBus = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtName = new TextBox();
            txtSSN = new TextBox();
            txtPhone = new TextBox();
            txtLicence = new TextBox();
            dataGridView1 = new DataGridView();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnclear = new Button();
            btnDelete = new Button();
            btnReturn = new Button();
            grpAssignment.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // grpAssignment
            // 
            grpAssignment.Controls.Add(txtPhone);
            grpAssignment.Controls.Add(txtSSN);
            grpAssignment.Controls.Add(txtLicence);
            grpAssignment.Controls.Add(txtName);
            grpAssignment.Controls.Add(label4);
            grpAssignment.Controls.Add(label2);
            grpAssignment.Controls.Add(label3);
            grpAssignment.Controls.Add(label1);
            grpAssignment.Location = new Point(12, 12);
            grpAssignment.Name = "grpAssignment";
            grpAssignment.Size = new Size(371, 324);
            grpAssignment.TabIndex = 0;
            grpAssignment.TabStop = false;
            grpAssignment.Text = "Driver info";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 27);
            label1.Name = "label1";
            label1.Size = new Size(59, 25);
            label1.TabIndex = 3;
            label1.Text = "Name";
            label1.Click += label1_Click;
            // 
            // cmbAssignedBus
            // 
            cmbAssignedBus.FormattingEnabled = true;
            cmbAssignedBus.Location = new Point(12, 342);
            cmbAssignedBus.Name = "cmbAssignedBus";
            cmbAssignedBus.Size = new Size(182, 33);
            cmbAssignedBus.TabIndex = 1;
            cmbAssignedBus.Text = "Assigned Bus";
            cmbAssignedBus.SelectedIndexChanged += cmbBus_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 89);
            label2.Name = "label2";
            label2.Size = new Size(97, 25);
            label2.TabIndex = 3;
            label2.Text = "Driver SSN";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 151);
            label3.Name = "label3";
            label3.Size = new Size(68, 25);
            label3.TabIndex = 4;
            label3.Text = "Licence";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 213);
            label4.Name = "label4";
            label4.Size = new Size(62, 25);
            label4.TabIndex = 5;
            label4.Text = "Phone";
            // 
            // txtName
            // 
            txtName.Location = new Point(6, 55);
            txtName.Name = "txtName";
            txtName.Size = new Size(150, 31);
            txtName.TabIndex = 6;
            // 
            // txtSSN
            // 
            txtSSN.Location = new Point(6, 117);
            txtSSN.Name = "txtSSN";
            txtSSN.Size = new Size(150, 31);
            txtSSN.TabIndex = 7;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(6, 241);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(150, 31);
            txtPhone.TabIndex = 8;
            // 
            // txtLicence
            // 
            txtLicence.Location = new Point(6, 179);
            txtLicence.Name = "txtLicence";
            txtLicence.Size = new Size(150, 31);
            txtLicence.TabIndex = 3;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(666, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(500, 400);
            dataGridView1.TabIndex = 2;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Lime;
            btnAdd.Location = new Point(12, 698);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 34);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(128, 128, 255);
            btnUpdate.Location = new Point(130, 698);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(112, 34);
            btnUpdate.TabIndex = 4;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnclear
            // 
            btnclear.BackColor = Color.Yellow;
            btnclear.Location = new Point(936, 698);
            btnclear.Name = "btnclear";
            btnclear.Size = new Size(112, 34);
            btnclear.TabIndex = 5;
            btnclear.Text = "Clear";
            btnclear.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Red;
            btnDelete.Location = new Point(1054, 698);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 34);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnReturn
            // 
            btnReturn.Location = new Point(531, 698);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(112, 34);
            btnReturn.TabIndex = 7;
            btnReturn.Text = "Return Back";
            btnReturn.UseVisualStyleBackColor = true;
            // 
            // assignmentForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1178, 744);
            Controls.Add(btnReturn);
            Controls.Add(btnDelete);
            Controls.Add(btnclear);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(dataGridView1);
            Controls.Add(grpAssignment);
            Controls.Add(cmbAssignedBus);
            Name = "assignmentForm";
            Text = "Bus Driver";
            grpAssignment.ResumeLayout(false);
            grpAssignment.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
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
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnclear;
        private Button btnDelete;
        private Button btnReturn;
    }
}