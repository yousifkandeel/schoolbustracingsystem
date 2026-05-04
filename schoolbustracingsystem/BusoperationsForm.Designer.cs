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
            groupBox2 = new GroupBox();
            label1 = new Label();
            label3 = new Label();
            txtBusID = new TextBox();
            NumCapacity = new NumericUpDown();
            label2 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            txtDriverSSN = new TextBox();
            txtDriverLicense = new TextBox();
            txtRouteName = new TextBox();
            txtStartLocation = new TextBox();
            txtDriverName = new TextBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            dgvBusInfo = new DataGridView();
            groupBox3 = new GroupBox();
            label8 = new Label();
            label9 = new Label();
            txtModeratorNumber = new Label();
            textBox1 = new TextBox();
            txtModratorName = new TextBox();
            txtModratorID = new TextBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)NumCapacity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvBusInfo).BeginInit();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(NumCapacity);
            groupBox1.Controls.Add(txtBusID);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(400, 212);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Vichle info";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txtDriverName);
            groupBox2.Controls.Add(txtStartLocation);
            groupBox2.Controls.Add(txtRouteName);
            groupBox2.Controls.Add(txtDriverLicense);
            groupBox2.Controls.Add(txtDriverSSN);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(label2);
            groupBox2.Location = new Point(12, 230);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(400, 254);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Driver/Route Info";
            groupBox2.Enter += groupBox2_Enter;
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
            // txtBusID
            // 
            txtBusID.Location = new Point(19, 69);
            txtBusID.Name = "txtBusID";
            txtBusID.Size = new Size(150, 31);
            txtBusID.TabIndex = 4;
            // 
            // NumCapacity
            // 
            NumCapacity.Location = new Point(19, 131);
            NumCapacity.Name = "NumCapacity";
            NumCapacity.Size = new Size(180, 31);
            NumCapacity.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(18, 41);
            label2.Name = "label2";
            label2.Size = new Size(105, 25);
            label2.TabIndex = 0;
            label2.Text = "Diver Name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(18, 103);
            label4.Name = "label4";
            label4.Size = new Size(92, 25);
            label4.TabIndex = 1;
            label4.Text = "DriverSSN";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(18, 164);
            label5.Name = "label5";
            label5.Size = new Size(68, 25);
            label5.TabIndex = 2;
            label5.Text = "License";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(213, 103);
            label6.Name = "label6";
            label6.Size = new Size(120, 25);
            label6.TabIndex = 3;
            label6.Text = "Start Location";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(213, 41);
            label7.Name = "label7";
            label7.Size = new Size(107, 25);
            label7.TabIndex = 4;
            label7.Text = "Route name";
            // 
            // txtDriverSSN
            // 
            txtDriverSSN.Location = new Point(18, 130);
            txtDriverSSN.Name = "txtDriverSSN";
            txtDriverSSN.Size = new Size(150, 31);
            txtDriverSSN.TabIndex = 5;
            // 
            // txtDriverLicense
            // 
            txtDriverLicense.Location = new Point(18, 192);
            txtDriverLicense.Name = "txtDriverLicense";
            txtDriverLicense.Size = new Size(150, 31);
            txtDriverLicense.TabIndex = 6;
            // 
            // txtRouteName
            // 
            txtRouteName.Location = new Point(213, 69);
            txtRouteName.Name = "txtRouteName";
            txtRouteName.Size = new Size(150, 31);
            txtRouteName.TabIndex = 7;
            // 
            // txtStartLocation
            // 
            txtStartLocation.Location = new Point(213, 130);
            txtStartLocation.Name = "txtStartLocation";
            txtStartLocation.Size = new Size(150, 31);
            txtStartLocation.TabIndex = 8;
            // 
            // txtDriverName
            // 
            txtDriverName.Location = new Point(18, 69);
            txtDriverName.Name = "txtDriverName";
            txtDriverName.Size = new Size(150, 31);
            txtDriverName.TabIndex = 9;
            // 
            // button1
            // 
            button1.BackColor = Color.Red;
            button1.Location = new Point(1054, 665);
            button1.Name = "button1";
            button1.Size = new Size(112, 34);
            button1.TabIndex = 2;
            button1.Text = "Delete";
            button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(128, 128, 255);
            button2.Location = new Point(570, 665);
            button2.Name = "button2";
            button2.Size = new Size(112, 34);
            button2.TabIndex = 3;
            button2.Text = "Update";
            button2.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            button3.BackColor = Color.Yellow;
            button3.Location = new Point(936, 665);
            button3.Name = "button3";
            button3.Size = new Size(112, 34);
            button3.TabIndex = 4;
            button3.Text = "Clear";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(0, 192, 0);
            button4.Location = new Point(452, 665);
            button4.Name = "button4";
            button4.Size = new Size(112, 34);
            button4.TabIndex = 5;
            button4.Text = "Add";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.Black;
            button5.ForeColor = Color.White;
            button5.Location = new Point(452, 385);
            button5.Name = "button5";
            button5.Size = new Size(112, 34);
            button5.TabIndex = 6;
            button5.Text = "Search";
            button5.UseVisualStyleBackColor = false;
            // 
            // dgvBusInfo
            // 
            dgvBusInfo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBusInfo.Location = new Point(452, 22);
            dgvBusInfo.Name = "dgvBusInfo";
            dgvBusInfo.RowHeadersWidth = 62;
            dgvBusInfo.Size = new Size(714, 357);
            dgvBusInfo.TabIndex = 7;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(txtModratorID);
            groupBox3.Controls.Add(txtModratorName);
            groupBox3.Controls.Add(textBox1);
            groupBox3.Controls.Add(txtModeratorNumber);
            groupBox3.Controls.Add(label9);
            groupBox3.Controls.Add(label8);
            groupBox3.Location = new Point(18, 490);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(400, 209);
            groupBox3.TabIndex = 8;
            groupBox3.TabStop = false;
            groupBox3.Text = "Moderator info ";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(18, 38);
            label8.Name = "label8";
            label8.Size = new Size(146, 25);
            label8.TabIndex = 0;
            label8.Text = "Moderator name";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(19, 100);
            label9.Name = "label9";
            label9.Size = new Size(120, 25);
            label9.TabIndex = 1;
            label9.Text = "Moderator ID";
            // 
            // txtModeratorNumber
            // 
            txtModeratorNumber.AutoSize = true;
            txtModeratorNumber.Location = new Point(213, 38);
            txtModeratorNumber.Name = "txtModeratorNumber";
            txtModeratorNumber.Size = new Size(129, 25);
            txtModeratorNumber.TabIndex = 2;
            txtModeratorNumber.Text = "Phone number";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(213, 66);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(150, 31);
            textBox1.TabIndex = 4;
            // 
            // txtModratorName
            // 
            txtModratorName.Location = new Point(19, 66);
            txtModratorName.Name = "txtModratorName";
            txtModratorName.Size = new Size(150, 31);
            txtModratorName.TabIndex = 5;
            txtModratorName.TextChanged += textBox2_TextChanged;
            // 
            // txtModratorID
            // 
            txtModratorID.Location = new Point(18, 128);
            txtModratorID.Name = "txtModratorID";
            txtModratorID.Size = new Size(150, 31);
            txtModratorID.TabIndex = 7;
            // 
            // BusoperationsForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1178, 744);
            Controls.Add(groupBox3);
            Controls.Add(dgvBusInfo);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "BusoperationsForm";
            Text = "Bus&Rouate Manegment system";
            Load += BusoperationsForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)NumCapacity).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvBusInfo).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private NumericUpDown NumCapacity;
        private TextBox txtBusID;
        private Label label3;
        private Label label1;
        private TextBox txtDriverName;
        private TextBox txtStartLocation;
        private TextBox txtRouteName;
        private TextBox txtDriverLicense;
        private TextBox txtDriverSSN;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label2;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private DataGridView dgvBusInfo;
        private GroupBox groupBox3;
        private TextBox txtModratorID;
        private TextBox txtModratorName;
        private TextBox textBox1;
        private Label txtModeratorNumber;
        private Label label9;
        private Label label8;
    }
}