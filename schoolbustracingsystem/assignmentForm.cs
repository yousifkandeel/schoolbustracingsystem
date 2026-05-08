using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace schoolbustracingsystem
{
    public partial class assignmentForm : Form
    {
        private string search_query = @"SELECT d.Driver_id, d.Driver_ssn, d.Driver_fname, d.D_Lname, d.Driver_Liscence,
                b.Bus_number,
                (SELECT STRING_AGG(Phone, ', ')
                FROM Driver_phone dp
                WHERE dp.id = d.Driver_id) AS Phone_Numbers
                FROM Driver d LEFT JOIN Bus_operations b ON d.Driver_id = b.Driver_id";
        public assignmentForm()
        {
            InitializeComponent();

        }

        private void SearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            foreach (Control ctl in grpAssignment.Controls)
            {
                ctl.Visible = false;
                ctl.Enabled = false;
            }
            cmbAssignedBus.Items.Clear();
            cmbAssignedBus.Text = "Assigned Bus";
            string sel = SearchBy.SelectedItem?.ToString() ?? string.Empty;
            switch (sel)
            {
                case "Driver ID":
                    txtID.Visible = true;
                    txtID.Enabled = true;
                    IDLabel.Visible = true;
                    IDLabel.Enabled = true;
                    break;
                case "Driver SSN":
                    txtSSN.Visible = true;
                    txtSSN.Enabled = true;
                    label2.Visible = true;
                    label2.Enabled = true;
                    break;
                case "Licence":
                    txtLicence.Visible = true;
                    txtLicence.Enabled = true;
                    label3.Visible = true;
                    label3.Enabled = true;
                    break;
                case "Phone":
                    txtPhone.Visible = true;
                    txtPhone.Enabled = true;
                    label4.Visible = true;
                    label4.Enabled = true;
                    break;
                case "First Name":
                    txtName.Visible = true;
                    txtName.Enabled = true;
                    label1.Visible = true;
                    label1.Enabled = true;
                    break;
                case "Last Name":
                    txtName.Visible = true;
                    txtName.Enabled = true;
                    label1.Visible = true;
                    label1.Enabled = true;
                    break;
                case "Bus":
                    fillBusAll();
                    break;
            }
        }

        private void assignmentForm_Load(object sender, EventArgs e)
        {
            operationType.SelectedIndex = 0; // Set "Add" as default
            UpdateUIForOperation();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void cmbBus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void operationType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ClearFields();
            UpdateUIForOperation();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            dataGridView1.Rows.Clear();
            SqlConnection con = new SqlConnection("Data Source=.;Initial Catalog=SchoolBusTrackingSys;Integrated Security=True;");
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + search_query + ") AS Driver;", con);
                SqlDataReader reader = cmd.ExecuteReader();
                DataTable tb_driver = new DataTable();
                tb_driver.Columns.Add("Driver Id");
                tb_driver.Columns.Add("First name");
                tb_driver.Columns.Add("Last name");
                tb_driver.Columns.Add("SSN");
                tb_driver.Columns.Add("Driver's License");
                tb_driver.Columns.Add("Assigned Bus");
                tb_driver.Columns.Add("All phone numbers");
                DataRow row;
                while (reader.Read())
                {
                    row = tb_driver.NewRow();
                    row["Driver Id"] = reader["Driver_id"].ToString();
                    row["First name"] = reader["Driver_fname"].ToString();
                    row["Last name"] = reader["D_Lname"].ToString();
                    row["SSN"] = reader["Driver_ssn"].ToString();
                    row["Driver's License"] = reader["Driver_Liscence"].ToString();
                    row["Assigned Bus"] = reader["Bus_number"].ToString();
                    row["All phone numbers"] = reader["Phone_Numbers"].ToString();
                    tb_driver.Rows.Add(row);
                }
                reader.Close();
                dataGridView1.DataSource = tb_driver;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading routes: " + ex.Message);
            }
            finally
            {
                con.Close();
            }

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string operation = operationType.SelectedItem?.ToString() ?? "Add";
            SqlConnection con = new SqlConnection("Data Source=.;Initial Catalog=SchoolBusTrackingSys;Integrated Security=True;");
            try
            {
                con.Open();
                switch (operation)
                {
                    case "Add":
                        if (string.IsNullOrWhiteSpace(txtSSN.Text) ||
                            string.IsNullOrWhiteSpace(txtName.Text) ||
                            string.IsNullOrWhiteSpace(txtLName.Text) ||
                            string.IsNullOrWhiteSpace(txtLicence.Text))
                        {
                            MessageBox.Show("Please fill out all required fields (SSN, First Name, Last Name, and Licence) before adding a driver.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        SqlCommand cmdAdd = new SqlCommand(@"INSERT INTO Driver (Driver_ssn, Driver_fname, D_Lname, Driver_Liscence) 
                                        VALUES (@SSN, @FName, @LName, @Licence);
                                        SELECT SCOPE_IDENTITY();", con);
                        cmdAdd.Parameters.Add(new SqlParameter("@SSN", txtSSN.Text.Trim()));
                        cmdAdd.Parameters.Add(new SqlParameter("@FName", txtName.Text.Trim()));
                        cmdAdd.Parameters.Add(new SqlParameter("@LName", txtLName.Text.Trim()));
                        cmdAdd.Parameters.Add(new SqlParameter("@Licence", txtLicence.Text.Trim()));
                        int newDriverId = Convert.ToInt32(cmdAdd.ExecuteScalar());
                        if (!string.IsNullOrWhiteSpace(txtPhone.Text))
                        {
                            SqlCommand cmdPhone = new SqlCommand(@"INSERT INTO Driver_phone (id, Phone) VALUES (@Id, @Phone)", con);
                            cmdPhone.Parameters.Add(new SqlParameter("@Id", newDriverId));
                            cmdPhone.Parameters.Add(new SqlParameter("@Phone", txtPhone.Text.Trim()));
                            cmdPhone.ExecuteNonQuery();
                        }
                        if (cmbAssignedBus.SelectedIndex > -1 && cmbAssignedBus.Text != "Assigned Bus" && cmbAssignedBus.Text != "None")
                        {
                            string updateBus = @"UPDATE Bus_operations SET Driver_id = @Id WHERE Bus_number = @BusNum";
                            SqlCommand cmdBus = new SqlCommand(updateBus, con);
                            cmdBus.Parameters.Add(new SqlParameter("@Id", newDriverId));
                            cmdBus.Parameters.Add(new SqlParameter("@BusNum", cmbAssignedBus.SelectedItem.ToString()));
                            cmdBus.ExecuteNonQuery();
                        }

                        MessageBox.Show("Driver added successfully! New ID: " + newDriverId);
                        ClearFields();
                        break;
                    case "Update":
                        string driverId = txtID.Text.Trim();
                        if (string.IsNullOrWhiteSpace(driverId))
                        {
                            MessageBox.Show("Please enter an ID to update.");
                            return;
                        }
                        SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Driver WHERE Driver_id = @Id", con);
                        checkCmd.Parameters.Add(new SqlParameter("@Id", driverId));
                        int count = (int)checkCmd.ExecuteScalar();
                        if (count == 0)
                        {
                            MessageBox.Show("The ID is unavailable in the database.");
                            return;
                        }
                        bool updatedSomething = false;
                        List<string> setClauses = new List<string>();
                        SqlCommand updateCmd = new SqlCommand();
                        updateCmd.Connection = con;
                        updateCmd.Parameters.Add(new SqlParameter("@Id", driverId));

                        if (!string.IsNullOrWhiteSpace(txtSSN.Text))
                        {
                            setClauses.Add("Driver_ssn = @SSN");
                            updateCmd.Parameters.Add(new SqlParameter("@SSN", txtSSN.Text.Trim()));
                        }
                        if (!string.IsNullOrWhiteSpace(txtName.Text))
                        {
                            setClauses.Add("Driver_fname = @FName");
                            updateCmd.Parameters.Add(new SqlParameter("@FName", txtName.Text.Trim()));
                        }
                        if (!string.IsNullOrWhiteSpace(txtLName.Text))
                        {
                            setClauses.Add("D_Lname = @LName");
                            updateCmd.Parameters.Add(new SqlParameter("@LName", txtLName.Text.Trim()));
                        }
                        if (!string.IsNullOrWhiteSpace(txtLicence.Text))
                        {
                            setClauses.Add("Driver_Liscence = @Licence");
                            updateCmd.Parameters.Add(new SqlParameter("@Licence", txtLicence.Text.Trim()));
                        }

                        if (setClauses.Count > 0 )
                        {
                            updateCmd.CommandText = "UPDATE Driver SET " + string.Join(", ", setClauses) + " WHERE Driver_id = @Id";
                            updateCmd.ExecuteNonQuery();
                            updatedSomething = true;
                        }
                        if (!string.IsNullOrWhiteSpace(txtPhone.Text))
                        {
                            SqlCommand phoneCmd = new SqlCommand("INSERT INTO Driver_phone (id, Phone) VALUES (@Id, @Phone)", con);
                            phoneCmd.Parameters.Add(new SqlParameter("@Id", driverId));
                            phoneCmd.Parameters.Add(new SqlParameter("@Phone", txtPhone.Text.Trim()));
                            try { 
                                phoneCmd.ExecuteNonQuery();
                                updatedSomething = true;
                            }
                            catch (SqlException ex) { if (ex.Number == 2627) MessageBox.Show("Phone number already exists for this driver."); else throw; }
                        }

                        if (cmbAssignedBus.SelectedIndex > -1 && cmbAssignedBus.Text != "Assigned Bus" && cmbAssignedBus.Text != "None")
                        {
                            SqlCommand cmdBus = new SqlCommand("UPDATE Bus_operations SET Driver_id = @Id WHERE Bus_number = @BusNum", con);
                            cmdBus.Parameters.Add(new SqlParameter("@Id", driverId));
                            cmdBus.Parameters.Add(new SqlParameter("@BusNum", cmbAssignedBus.SelectedItem.ToString()));
                            cmdBus.ExecuteNonQuery();
                            updatedSomething = true;
                        }
                        if (updatedSomething)
                        {
                            MessageBox.Show("Update successful");
                            ClearFields();
                        }
                        else
                        {
                            MessageBox.Show("Please enter at least one field to update.");
                        }
                        break;
                    case "Delete Driver":
                        if (string.IsNullOrWhiteSpace(txtID.Text))
                        {
                            MessageBox.Show("Please enter a Driver ID to delete.");
                            return;
                        }

                        SqlCommand delCmd = new SqlCommand(@"DELETE FROM Driver WHERE Driver_id = @Id",con);
                        delCmd.Parameters.Add(new SqlParameter("@Id", txtID.Text.Trim()));
                        delCmd.ExecuteNonQuery();
                        MessageBox.Show("Driver deleted successfully!");
                        ClearFields();
                        break;
                    case "Delete Phone":
                        if (string.IsNullOrWhiteSpace(txtID.Text) || string.IsNullOrWhiteSpace(txtPhone.Text))
                        {
                            MessageBox.Show("Please enter BOTH the Driver ID and the Phone number to delete.");
                            return;
                        }

                        SqlCommand delPhoneCmd = new SqlCommand(@"DELETE FROM Driver_phone WHERE id = @Id AND Phone = @Phone",con);
                        delPhoneCmd.Parameters.Add(new SqlParameter("@Id", txtID.Text.Trim()));
                        delPhoneCmd.Parameters.Add(new SqlParameter("@Phone", txtPhone.Text.Trim()));

                        int rowsAffected = delPhoneCmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                            MessageBox.Show("Phone number deleted successfully!");
                        else
                            MessageBox.Show("Phone number not found for this driver.");

                        ClearFields();
                        break;
                    case "Search":
                        dataGridView1.DataSource = null;
                        dataGridView1.Rows.Clear();
                        SqlCommand cmd = new SqlCommand();
                        cmd.Connection = con;
                        string sel = SearchBy.SelectedItem?.ToString() ?? string.Empty;
                        switch (sel)
                        {
                            case "Driver ID":
                                cmd.CommandText = @"SELECT * FROM (" + search_query + ") AS Driver WHERE Driver_id = @value;";
                                cmd.Parameters.AddWithValue("@value", txtID.Text.Trim());
                                break;
                            case "Driver SSN":
                                cmd.CommandText = @"SELECT * FROM (" + search_query + ") AS Driver WHERE Driver_ssn = @value;";
                                cmd.Parameters.AddWithValue("@value", txtSSN.Text.Trim());
                                break;
                            case "Licence":
                                cmd.CommandText = @"SELECT * FROM (" + search_query + ") AS Driver WHERE Driver_Liscence = @value;";
                                cmd.Parameters.AddWithValue("@value", txtLicence.Text.Trim());
                                break;
                            case "Phone":
                                cmd.CommandText = @"SELECT * FROM (" + search_query + ") AS Driver WHERE Phone_Numbers LIKE '%' + @value + '%';";
                                cmd.Parameters.AddWithValue("@value", txtPhone.Text.Trim());
                                break;
                            case "First Name":
                                cmd.CommandText = @"SELECT * FROM (" + search_query + ") AS Driver WHERE Driver_fname = @value;";
                                cmd.Parameters.AddWithValue("@value", txtName.Text.Trim());
                                break;
                            case "Last Name":
                                cmd.CommandText = @"SELECT * FROM (" + search_query + ") AS Driver WHERE D_Lname = @value;";
                                cmd.Parameters.AddWithValue("@value", txtName.Text.Trim());
                                break;
                            case "Bus":
                                cmd.CommandText = @"SELECT * FROM (" + search_query + ") AS Driver WHERE Bus_number = @value;";
                                cmd.Parameters.AddWithValue("@value", cmbAssignedBus.SelectedItem?.ToString() ?? string.Empty);
                                break;
                        }
                        SqlDataReader reader = cmd.ExecuteReader();
                        DataTable tb_driver = new DataTable();
                        tb_driver.Columns.Add("Driver Id");
                        tb_driver.Columns.Add("First name");
                        tb_driver.Columns.Add("Last name");
                        tb_driver.Columns.Add("SSN");
                        tb_driver.Columns.Add("Driver's License");
                        tb_driver.Columns.Add("Assigned Bus");
                        tb_driver.Columns.Add("All phone numbers");
                        DataRow row;
                        while (reader.Read())
                        {
                            row = tb_driver.NewRow();
                            row["Driver Id"] = reader["Driver_id"].ToString();
                            row["First name"] = reader["Driver_fname"].ToString();
                            row["Last name"] = reader["D_Lname"].ToString();
                            row["SSN"] = reader["Driver_ssn"].ToString();
                            row["Driver's License"] = reader["Driver_Liscence"].ToString();
                            row["Assigned Bus"] = reader["Bus_number"].ToString();
                            row["All phone numbers"] = reader["Phone_Numbers"].ToString();
                            tb_driver.Rows.Add(row);
                        }
                        reader.Close();
                        dataGridView1.DataSource = tb_driver;
                        break;
                }   
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading routes: " + ex.Message);
            }
            finally
            {
                con.Close();
            }

        }

        private void UpdateUIForOperation()
        {
            string operation = operationType.SelectedItem?.ToString() ?? "Add";
            foreach (Control ctl in grpAssignment.Controls)
            {
                ctl.Visible = true;
                ctl.Enabled = true;
            }
            searchLabel.Visible = false;
            SearchBy.Visible = false;

            switch (operation)
            {
                case "Add":
                    btnOperation.Text = "Add";
                    btnOperation.BackColor = Color.Lime;
                    txtID.Visible = false;
                    txtID.Enabled = false;
                    IDLabel.Visible = false;
                    IDLabel.Enabled = false;
                    cmbAssignedBus.Items.Clear();
                    fillBusAvailable();
                    break;
                case "Update":
                    btnOperation.Text = "Update";
                    btnOperation.BackColor = Color.Orange;
                    txtID.Visible = true;
                    txtID.Enabled = true;
                    IDLabel.Visible = true;
                    IDLabel.Enabled = true;
                    cmbAssignedBus.Items.Clear();
                    cmbAssignedBus.Text = "Assigned Bus";
                    fillBusAvailable();
                    break;
                case "Delete Driver":
                    btnOperation.Text = operation;
                    btnOperation.BackColor = Color.Red;
                    // show only ID
                    foreach (Control ctl in grpAssignment.Controls)
                    {
                        if (ctl == txtID || ctl == IDLabel)
                        {
                            ctl.Visible = true;
                            ctl.Enabled = true;
                        }
                        else
                        {
                            ctl.Visible = false;
                            ctl.Enabled = false;
                        }
                    }
                    cmbAssignedBus.Items.Clear();
                    cmbAssignedBus.Text = "Assigned Bus";
                    break;
                case "Delete Phone":
                    btnOperation.Text = "Delete Phone";
                    btnOperation.BackColor = Color.Red;
                    // show ID and phone only
                    foreach (Control ctl in grpAssignment.Controls)
                    {
                        if (ctl == txtID || ctl == IDLabel || ctl == txtPhone || ctl == label4)
                        {
                            ctl.Visible = true;
                            ctl.Enabled = true;
                        }
                        else
                        {
                            ctl.Visible = false;
                            ctl.Enabled = false;
                        }
                    }
                    cmbAssignedBus.Items.Clear();
                    cmbAssignedBus.Text = "Assigned Bus";
                    break;
                case "Search":
                    btnOperation.Text = "Search";
                    btnOperation.BackColor = Color.SkyBlue;
                    searchLabel.Visible = true;
                    SearchBy.Visible = true;
                    foreach (Control ctl in grpAssignment.Controls)
                    {
                        ctl.Visible = false;
                        ctl.Enabled = false;
                    }
                    cmbAssignedBus.Items.Clear();
                    cmbAssignedBus.Text = "Assigned Bus";
                    break;
            }
        }

        private void ClearFields()
        {
            txtName.Clear();
            txtSSN.Clear();
            txtLicence.Clear();
            txtPhone.Clear();
            cmbAssignedBus.Items.Clear();
            cmbAssignedBus.Text = "Assigned Bus";
            if (operationType.SelectedItem?.ToString() == "Search")
            {
                SearchBy.SelectedIndex = -1;
                foreach (Control ctl in grpAssignment.Controls)
                {
                    ctl.Visible = false;
                    ctl.Enabled = false;
                }
                searchLabel.Visible = true;
                SearchBy.Visible = true;
            }
            if (operationType.SelectedItem?.ToString() == "Update") fillBusAvailable();
            if (operationType.SelectedItem?.ToString() == "Add") fillBusAvailable();
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            ClearFields();
            dataGridView1.DataSource = null;
            dataGridView1.Rows.Clear();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
        private void fillBusAvailable()
        {
            cmbAssignedBus.Items.Clear();
            SqlConnection con = new SqlConnection("Data Source=.;Initial Catalog=SchoolBusTrackingSys;Integrated Security=True;");
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(@"SELECT Bus_number FROM Bus_operations 
                WHERE Driver_id IS NULL;", con);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    cmbAssignedBus.Items.Add(reader["Bus_number"].ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading routes: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }
        private void fillBusAll()
        {
            cmbAssignedBus.Items.Clear();
            SqlConnection con = new SqlConnection("Data Source=.;Initial Catalog=SchoolBusTrackingSys;Integrated Security=True;");
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(@"SELECT Bus_number FROM Bus_operations;", con);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    cmbAssignedBus.Items.Add(reader["Bus_number"].ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading routes: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void label5_Click_1(object sender, EventArgs e)
        {

        }
    }
}
