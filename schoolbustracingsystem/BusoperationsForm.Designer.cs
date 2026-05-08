namespace schoolbustracingsystem
{
    partial class BusoperationsForm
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
            groupBox1 = new GroupBox();
            txtBusNumber = new TextBox();
            bn = new Label();
            NumCapacity = new NumericUpDown();
            txtBusID = new TextBox();
            label3 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            txtRouteID = new TextBox();
            txtStartLocation = new TextBox();
            txtRouteName = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label2 = new Label();
            btnClear = new Button();
            btnOperation = new Button();
            dgvBusInfo = new DataGridView();
            operationType = new ComboBox();
            btnDisplayAll = new Button();
            searchLabel = new Label();
            SearchBy = new ComboBox();
            lblUpdateInfo = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)NumCapacity).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBusInfo).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtBusNumber);
            groupBox1.Controls.Add(bn);
            groupBox1.Controls.Add(NumCapacity);
            groupBox1.Controls.Add(txtBusID);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(10, 132);
            groupBox1.Margin = new Padding(2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(2);
            groupBox1.Size = new Size(320, 198);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Vehicle info";
            // 
            // txtBusNumber
            // 
            txtBusNumber.Location = new Point(15, 154);
            txtBusNumber.Margin = new Padding(2);
            txtBusNumber.Name = "txtBusNumber";
            txtBusNumber.Size = new Size(121, 27);
            txtBusNumber.TabIndex = 7;
            txtBusNumber.TextChanged += textBox1_TextChanged;
            // 
            // bn
            // 
            bn.AutoSize = true;
            bn.Location = new Point(15, 132);
            bn.Margin = new Padding(2, 0, 2, 0);
            bn.Name = "bn";
            bn.Size = new Size(90, 20);
            bn.TabIndex = 6;
            bn.Text = "Bus Number";
            // 
            // NumCapacity
            // 
            NumCapacity.Location = new Point(15, 105);
            NumCapacity.Margin = new Padding(2);
            NumCapacity.Name = "NumCapacity";
            NumCapacity.Size = new Size(144, 27);
            NumCapacity.TabIndex = 5;
            // 
            // txtBusID
            // 
            txtBusID.Location = new Point(15, 55);
            txtBusID.Margin = new Padding(2);
            txtBusID.Name = "txtBusID";
            txtBusID.Size = new Size(121, 27);
            txtBusID.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 82);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(66, 20);
            label3.TabIndex = 2;
            label3.Text = "Capacity";
            label3.Click += label3_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 33);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(51, 20);
            label1.TabIndex = 0;
            label1.Text = "Bus ID";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txtRouteID);
            groupBox2.Controls.Add(txtStartLocation);
            groupBox2.Controls.Add(txtRouteName);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label2);
            groupBox2.Location = new Point(10, 335);
            groupBox2.Margin = new Padding(2);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(2);
            groupBox2.Size = new Size(320, 202);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Route Info";
            groupBox2.Enter += groupBox2_Enter;
            // 
            // txtRouteID
            // 
            txtRouteID.Location = new Point(14, 55);
            txtRouteID.Margin = new Padding(2);
            txtRouteID.Name = "txtRouteID";
            txtRouteID.Size = new Size(121, 27);
            txtRouteID.TabIndex = 9;
            txtRouteID.TextChanged += txtRouteID_TextChanged;
            // 
            // txtStartLocation
            // 
            txtStartLocation.Location = new Point(15, 154);
            txtStartLocation.Margin = new Padding(2);
            txtStartLocation.Name = "txtStartLocation";
            txtStartLocation.Size = new Size(121, 27);
            txtStartLocation.TabIndex = 8;
            // 
            // txtRouteName
            // 
            txtRouteName.Location = new Point(15, 105);
            txtRouteName.Margin = new Padding(2);
            txtRouteName.Name = "txtRouteName";
            txtRouteName.Size = new Size(121, 27);
            txtRouteName.TabIndex = 7;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(15, 82);
            label7.Margin = new Padding(2, 0, 2, 0);
            label7.Name = "label7";
            label7.Size = new Size(89, 20);
            label7.TabIndex = 4;
            label7.Text = "Route name";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(14, 132);
            label6.Margin = new Padding(2, 0, 2, 0);
            label6.Name = "label6";
            label6.Size = new Size(101, 20);
            label6.TabIndex = 3;
            label6.Text = "Start Location";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 34);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(67, 20);
            label2.TabIndex = 0;
            label2.Text = "Route ID";
            label2.Click += label2_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Yellow;
            btnClear.Location = new Point(104, 557);
            btnClear.Margin = new Padding(2);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(90, 27);
            btnClear.TabIndex = 4;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnOperation
            // 
            btnOperation.BackColor = Color.FromArgb(0, 192, 0);
            btnOperation.Location = new Point(10, 558);
            btnOperation.Margin = new Padding(2);
            btnOperation.Name = "btnOperation";
            btnOperation.Size = new Size(90, 27);
            btnOperation.TabIndex = 5;
            btnOperation.Text = "Add";
            btnOperation.UseVisualStyleBackColor = false;
            btnOperation.Click += button4_Click;
            // 
            // dgvBusInfo
            // 
            dgvBusInfo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBusInfo.Location = new Point(533, 10);
            dgvBusInfo.Margin = new Padding(2);
            dgvBusInfo.Name = "dgvBusInfo";
            dgvBusInfo.RowHeadersWidth = 62;
            dgvBusInfo.Size = new Size(400, 320);
            dgvBusInfo.TabIndex = 7;
            // 
            // operationType
            // 
            operationType.FormattingEnabled = true;
            operationType.Items.AddRange(new object[] { "Add", "Update Bus", "Update Route", "Delete", "Search" });
            operationType.Location = new Point(10, 12);
            operationType.Name = "operationType";
            operationType.Size = new Size(151, 28);
            operationType.TabIndex = 9;
            operationType.SelectedIndexChanged += operationType_SelectedIndexChanged;
            // 
            // btnDisplayAll
            // 
            btnDisplayAll.Location = new Point(686, 413);
            btnDisplayAll.Name = "btnDisplayAll";
            btnDisplayAll.Size = new Size(94, 29);
            btnDisplayAll.TabIndex = 10;
            btnDisplayAll.Text = "Display All";
            btnDisplayAll.UseVisualStyleBackColor = true;
            btnDisplayAll.Click += btnDisplayAll_Click;
            // 
            // searchLabel
            // 
            searchLabel.AutoSize = true;
            searchLabel.Location = new Point(10, 58);
            searchLabel.Name = "searchLabel";
            searchLabel.Size = new Size(73, 20);
            searchLabel.TabIndex = 13;
            searchLabel.Text = "Search by";
            // 
            // SearchBy
            // 
            SearchBy.FormattingEnabled = true;
            SearchBy.Items.AddRange(new object[] { "Bus ID", "Capacity", "Bus Number", "Route ID", "Route name", "Start Location" });
            SearchBy.Location = new Point(10, 81);
            SearchBy.Name = "SearchBy";
            SearchBy.Size = new Size(151, 28);
            SearchBy.TabIndex = 12;
            SearchBy.SelectedIndexChanged += SearchBy_SelectedIndexChanged;
            // 
            // lblUpdateInfo
            // 
            lblUpdateInfo.AutoSize = true;
            lblUpdateInfo.Location = new Point(180, 16);
            lblUpdateInfo.Name = "lblUpdateInfo";
            lblUpdateInfo.Size = new Size(0, 20);
            lblUpdateInfo.TabIndex = 14;
            // 
            // BusoperationsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(942, 595);
            Controls.Add(searchLabel);
            Controls.Add(SearchBy);
            Controls.Add(lblUpdateInfo);
            Controls.Add(btnDisplayAll);
            Controls.Add(operationType);
            Controls.Add(dgvBusInfo);
            Controls.Add(btnOperation);
            Controls.Add(btnClear);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Margin = new Padding(2);
            Name = "BusoperationsForm";
            Text = "Bus&Rouate Manegment system";
            Load += BusoperationsForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)NumCapacity).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBusInfo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private NumericUpDown NumCapacity;
        private TextBox txtBusID;
        private Label label3;
        private Label label1;
        private TextBox txtRouteID;
        private TextBox txtStartLocation;
        private TextBox txtRouteName;
        private Label label7;
        private Label label6;
        private Label label2;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnClear;
        private Button btnOperation;
        private Button button5;
        private DataGridView dgvBusInfo;
        private TextBox txtBusNumber;
        private Label bn;
        private ComboBox operationType;
        private Button btnDisplayAll;
        private Label searchLabel;
        private ComboBox SearchBy;
        private Label lblUpdateInfo;
    }
}