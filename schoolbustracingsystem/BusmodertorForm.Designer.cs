namespace schoolbustracingsystem
{
    partial class BusmodertorForm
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
            label2 = new Label();
            label3 = new Label();
            txtModeratorName = new TextBox();
            txtModeratorPhone = new TextBox();
            txtModeratorID = new TextBox();
            groupBox1 = new GroupBox();
            cmpAssignedBus = new ComboBox();
            dataGridView1 = new DataGridView();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnClear = new Button();
            btnDelete = new Button();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            btnReturn = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 27);
            label1.Name = "label1";
            label1.Size = new Size(59, 25);
            label1.TabIndex = 0;
            label1.Text = "Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 151);
            label2.Name = "label2";
            label2.Size = new Size(62, 25);
            label2.TabIndex = 1;
            label2.Text = "Phone";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 89);
            label3.Name = "label3";
            label3.Size = new Size(30, 25);
            label3.TabIndex = 2;
            label3.Text = "ID";
            // 
            // txtModeratorName
            // 
            txtModeratorName.Location = new Point(0, 55);
            txtModeratorName.Name = "txtModeratorName";
            txtModeratorName.Size = new Size(150, 31);
            txtModeratorName.TabIndex = 3;
            // 
            // txtModeratorPhone
            // 
            txtModeratorPhone.Location = new Point(6, 179);
            txtModeratorPhone.Name = "txtModeratorPhone";
            txtModeratorPhone.Size = new Size(150, 31);
            txtModeratorPhone.TabIndex = 4;
            // 
            // txtModeratorID
            // 
            txtModeratorID.Location = new Point(0, 117);
            txtModeratorID.Name = "txtModeratorID";
            txtModeratorID.Size = new Size(150, 31);
            txtModeratorID.TabIndex = 5;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtModeratorPhone);
            groupBox1.Controls.Add(txtModeratorID);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtModeratorName);
            groupBox1.Controls.Add(label3);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(252, 268);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "Moderator info";
            // 
            // cmpAssignedBus
            // 
            cmpAssignedBus.FormattingEnabled = true;
            cmpAssignedBus.Location = new Point(12, 300);
            cmpAssignedBus.Name = "cmpAssignedBus";
            cmpAssignedBus.Size = new Size(182, 33);
            cmpAssignedBus.TabIndex = 8;
            cmpAssignedBus.Text = "Assigned Bus";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(666, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(500, 400);
            dataGridView1.TabIndex = 9;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(0, 192, 0);
            btnAdd.Location = new Point(12, 698);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 34);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(128, 128, 255);
            btnUpdate.Location = new Point(130, 698);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(112, 34);
            btnUpdate.TabIndex = 11;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Yellow;
            btnClear.Location = new Point(936, 698);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 34);
            btnClear.TabIndex = 12;
            btnClear.Text = "clear";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Red;
            btnDelete.Location = new Point(1054, 698);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 34);
            btnDelete.TabIndex = 13;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnReturn
            // 
            btnReturn.Location = new Point(541, 698);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(112, 34);
            btnReturn.TabIndex = 14;
            btnReturn.Text = "Return Back";
            btnReturn.UseVisualStyleBackColor = true;
            // 
            // BusmodertorForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1178, 744);
            Controls.Add(btnReturn);
            Controls.Add(btnDelete);
            Controls.Add(btnClear);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(dataGridView1);
            Controls.Add(cmpAssignedBus);
            Controls.Add(groupBox1);
            Name = "BusmodertorForm";
            Text = "Bus Moderator";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtModeratorName;
        private TextBox txtModeratorPhone;
        private TextBox txtModeratorID;
        private GroupBox groupBox1;
        private ComboBox cmpAssignedBus;
        private DataGridView dataGridView1;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnClear;
        private Button btnDelete;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Button btnReturn;
    }
}