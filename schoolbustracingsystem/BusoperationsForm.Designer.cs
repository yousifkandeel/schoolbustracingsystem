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
            btnDelete = new Button();
            btnUpdate = new Button();
            btnClear = new Button();
            btnAdd = new Button();
            button5 = new Button();
            dgvBusInfo = new DataGridView();
            btnReturn = new Button();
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
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(400, 248);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Vichle info";
            // 
            // txtBusNumber
            // 
            txtBusNumber.Location = new Point(19, 193);
            txtBusNumber.Name = "txtBusNumber";
            txtBusNumber.Size = new Size(150, 31);
            txtBusNumber.TabIndex = 7;
            txtBusNumber.TextChanged += textBox1_TextChanged;
            // 
            // bn
            // 
            bn.AutoSize = true;
            bn.Location = new Point(19, 165);
            bn.Name = "bn";
            bn.Size = new Size(110, 25);
            bn.TabIndex = 6;
            bn.Text = "Bus Number";
            // 
            // NumCapacity
            // 
            NumCapacity.Location = new Point(19, 131);
            NumCapacity.Name = "NumCapacity";
            NumCapacity.Size = new Size(180, 31);
            NumCapacity.TabIndex = 5;
            // 
            // txtBusID
            // 
            txtBusID.Location = new Point(19, 69);
            txtBusID.Name = "txtBusID";
            txtBusID.Size = new Size(150, 31);
            txtBusID.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(19, 103);
            label3.Name = "label3";
            label3.Size = new Size(79, 25);
            label3.TabIndex = 2;
            label3.Text = "Capacity";
            label3.Click += label3_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(19, 41);
            label1.Name = "label1";
            label1.Size = new Size(63, 25);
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
            groupBox2.Location = new Point(12, 266);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(400, 253);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Route Info";
            groupBox2.Enter += groupBox2_Enter;
            // 
            // txtRouteID
            // 
            txtRouteID.Location = new Point(18, 69);
            txtRouteID.Name = "txtRouteID";
            txtRouteID.Size = new Size(150, 31);
            txtRouteID.TabIndex = 9;
            txtRouteID.TextChanged += txtRouteID_TextChanged;
            // 
            // txtStartLocation
            // 
            txtStartLocation.Location = new Point(19, 193);
            txtStartLocation.Name = "txtStartLocation";
            txtStartLocation.Size = new Size(150, 31);
            txtStartLocation.TabIndex = 8;
            // 
            // txtRouteName
            // 
            txtRouteName.Location = new Point(19, 131);
            txtRouteName.Name = "txtRouteName";
            txtRouteName.Size = new Size(150, 31);
            txtRouteName.TabIndex = 7;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(19, 103);
            label7.Name = "label7";
            label7.Size = new Size(107, 25);
            label7.TabIndex = 4;
            label7.Text = "Route name";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(18, 165);
            label6.Name = "label6";
            label6.Size = new Size(120, 25);
            label6.TabIndex = 3;
            label6.Text = "Start Location";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(19, 42);
            label2.Name = "label2";
            label2.Size = new Size(81, 25);
            label2.TabIndex = 0;
            label2.Text = "Route ID";
            label2.Click += label2_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Red;
            btnDelete.Location = new Point(1054, 698);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 34);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(128, 128, 255);
            btnUpdate.Location = new Point(130, 698);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(112, 34);
            btnUpdate.TabIndex = 3;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Yellow;
            btnClear.Location = new Point(936, 698);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 34);
            btnClear.TabIndex = 4;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += button3_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(0, 192, 0);
            btnAdd.Location = new Point(12, 698);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 34);
            btnAdd.TabIndex = 5;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += button4_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.Black;
            button5.ForeColor = Color.White;
            button5.Location = new Point(666, 418);
            button5.Name = "button5";
            button5.Size = new Size(112, 34);
            button5.TabIndex = 6;
            button5.Text = "Search";
            button5.UseVisualStyleBackColor = false;
            // 
            // dgvBusInfo
            // 
            dgvBusInfo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBusInfo.Location = new Point(666, 12);
            dgvBusInfo.Name = "dgvBusInfo";
            dgvBusInfo.RowHeadersWidth = 62;
            dgvBusInfo.Size = new Size(500, 400);
            dgvBusInfo.TabIndex = 7;
            // 
            // btnReturn
            // 
            btnReturn.Location = new Point(540, 698);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(112, 34);
            btnReturn.TabIndex = 8;
            btnReturn.Text = "Return Back";
            btnReturn.UseVisualStyleBackColor = true;
            // 
            // BusoperationsForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1178, 744);
            Controls.Add(btnReturn);
            Controls.Add(dgvBusInfo);
            Controls.Add(button5);
            Controls.Add(btnAdd);
            Controls.Add(btnClear);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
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
        private Button btnAdd;
        private Button button5;
        private DataGridView dgvBusInfo;
        private TextBox txtBusNumber;
        private Label bn;
        private Button btnReturn;
    }
}