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
            label4 = new Label();
            txtFname = new TextBox();
            cmpAssignedBus = new ComboBox();
            dataGridView1 = new DataGridView();
            btnOperation = new Button();
            btnClear = new Button();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            operationType = new ComboBox();
            btnDisplayAll = new Button();
            searchLabel = new Label();
            SearchBy = new ComboBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(1, 84);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(79, 20);
            label1.TabIndex = 0;
            label1.Text = "Last Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(1, 186);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 1;
            label2.Text = "Phone";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(1, 135);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(24, 20);
            label3.TabIndex = 2;
            label3.Text = "ID";
            // 
            // txtModeratorName
            // 
            txtModeratorName.Location = new Point(0, 106);
            txtModeratorName.Margin = new Padding(2);
            txtModeratorName.Name = "txtModeratorName";
            txtModeratorName.Size = new Size(121, 27);
            txtModeratorName.TabIndex = 3;
            txtModeratorName.TextChanged += txtModeratorName_TextChanged;
            // 
            // txtModeratorPhone
            // 
            txtModeratorPhone.Location = new Point(0, 212);
            txtModeratorPhone.Margin = new Padding(2);
            txtModeratorPhone.Name = "txtModeratorPhone";
            txtModeratorPhone.Size = new Size(121, 27);
            txtModeratorPhone.TabIndex = 4;
            // 
            // txtModeratorID
            // 
            txtModeratorID.Location = new Point(0, 157);
            txtModeratorID.Margin = new Padding(2);
            txtModeratorID.Name = "txtModeratorID";
            txtModeratorID.Size = new Size(121, 27);
            txtModeratorID.TabIndex = 5;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtFname);
            groupBox1.Controls.Add(txtModeratorPhone);
            groupBox1.Controls.Add(txtModeratorID);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtModeratorName);
            groupBox1.Controls.Add(label3);
            groupBox1.Location = new Point(10, 124);
            groupBox1.Margin = new Padding(2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(2);
            groupBox1.Size = new Size(202, 259);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "Moderator info";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(0, 33);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(80, 20);
            label4.TabIndex = 19;
            label4.Text = "First Name";
            // 
            // txtFname
            // 
            txtFname.Location = new Point(1, 55);
            txtFname.Margin = new Padding(2);
            txtFname.Name = "txtFname";
            txtFname.Size = new Size(121, 27);
            txtFname.TabIndex = 20;
            // 
            // cmpAssignedBus
            // 
            cmpAssignedBus.FormattingEnabled = true;
            cmpAssignedBus.Location = new Point(10, 387);
            cmpAssignedBus.Margin = new Padding(2);
            cmpAssignedBus.Name = "cmpAssignedBus";
            cmpAssignedBus.Size = new Size(146, 28);
            cmpAssignedBus.TabIndex = 8;
            cmpAssignedBus.Text = "Assigned Bus";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(399, 10);
            dataGridView1.Margin = new Padding(2);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(534, 320);
            dataGridView1.TabIndex = 9;
            // 
            // btnOperation
            // 
            btnOperation.BackColor = Color.FromArgb(0, 192, 0);
            btnOperation.Location = new Point(10, 558);
            btnOperation.Margin = new Padding(2);
            btnOperation.Name = "btnOperation";
            btnOperation.Size = new Size(90, 27);
            btnOperation.TabIndex = 10;
            btnOperation.Text = "Add";
            btnOperation.UseVisualStyleBackColor = false;
            btnOperation.Click += btnOperation_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Yellow;
            btnClear.Location = new Point(104, 558);
            btnClear.Margin = new Padding(2);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(90, 27);
            btnClear.TabIndex = 12;
            btnClear.Text = "clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // operationType
            // 
            operationType.FormattingEnabled = true;
            operationType.Items.AddRange(new object[] { "Add", "Update", "Delete Moderator", "Delete Phone", "Search" });
            operationType.Location = new Point(15, 12);
            operationType.Name = "operationType";
            operationType.Size = new Size(151, 28);
            operationType.TabIndex = 15;
            operationType.SelectedIndexChanged += operationType_SelectedIndexChanged;
            // 
            // btnDisplayAll
            // 
            btnDisplayAll.Location = new Point(608, 416);
            btnDisplayAll.Name = "btnDisplayAll";
            btnDisplayAll.Size = new Size(94, 29);
            btnDisplayAll.TabIndex = 16;
            btnDisplayAll.Text = "Display All";
            btnDisplayAll.UseVisualStyleBackColor = true;
            btnDisplayAll.Click += btnDisplayAll_Click;
            // 
            // searchLabel
            // 
            searchLabel.AutoSize = true;
            searchLabel.Location = new Point(15, 68);
            searchLabel.Name = "searchLabel";
            searchLabel.Size = new Size(73, 20);
            searchLabel.TabIndex = 18;
            searchLabel.Text = "Search by";
            // 
            // SearchBy
            // 
            SearchBy.FormattingEnabled = true;
            SearchBy.Items.AddRange(new object[] { "First Name", "Last Name", "ID", "Phone", "Bus" });
            SearchBy.Location = new Point(15, 91);
            SearchBy.Name = "SearchBy";
            SearchBy.Size = new Size(151, 28);
            SearchBy.TabIndex = 17;
            SearchBy.SelectedIndexChanged += SearchBy_SelectedIndexChanged;
            // 
            // BusmodertorForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(942, 595);
            Controls.Add(searchLabel);
            Controls.Add(SearchBy);
            Controls.Add(btnDisplayAll);
            Controls.Add(operationType);
            Controls.Add(btnClear);
            Controls.Add(btnOperation);
            Controls.Add(dataGridView1);
            Controls.Add(cmpAssignedBus);
            Controls.Add(groupBox1);
            Margin = new Padding(2);
            Name = "BusmodertorForm";
            Text = "Bus Moderator";
            Load += BusmodertorForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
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
        private Button btnOperation;
        private Button btnClear;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private ComboBox operationType;
        private Button btnDisplayAll;
        private Label searchLabel;
        private ComboBox SearchBy;
        private Label label4;
        private TextBox txtFname;
    }
}