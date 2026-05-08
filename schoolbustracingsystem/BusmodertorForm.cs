using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace schoolbustracingsystem
{
    public partial class BusmodertorForm : Form
    {
        private string search_query = @"SELECT m.Id, m.fname, m.Lname, b.Bus_number,
                                        (SELECT STRING_AGG(Phone, ', ') FROM Moderator_phone mp WHERE mp.id = m.Id) AS Phone_Numbers
                                        FROM Moderators m 
                                        LEFT JOIN Manage mg ON m.Id = mg.Mod_id 
                                        LEFT JOIN Bus_operations b ON mg.Bus_id = b.Bus_id";
        public BusmodertorForm()
        {
            InitializeComponent();
        }

        private void btnOperation_Click(object sender, EventArgs e)
        {
            string operation = operationType.SelectedItem?.ToString() ?? "Add";
            SqlConnection con = new SqlConnection("Data Source=.;Initial Catalog=SchoolBusTrackingSys;Integrated Security=True;");

            try
            {
                con.Open();

                switch (operation)
                {
                    case "Add":
                        if (string.IsNullOrWhiteSpace(txtModeratorName.Text) || string.IsNullOrWhiteSpace(txtFname.Text))
                        {
                            MessageBox.Show("Please enter both the First and Last name for the Moderator.");
                            return;
                        }

                        string insertMod = @"INSERT INTO Moderators (fname, Lname) VALUES (@FName, @LName); SELECT SCOPE_IDENTITY();";
                        SqlCommand cmdAdd = new SqlCommand(insertMod, con);

                        cmdAdd.Parameters.Add(new SqlParameter("@FName", txtFname.Text.Trim()));
                        cmdAdd.Parameters.Add(new SqlParameter("@LName", txtModeratorName.Text.Trim()));

                        int newModId = Convert.ToInt32(cmdAdd.ExecuteScalar());

                        if (!string.IsNullOrWhiteSpace(txtModeratorPhone.Text))
                        {
                            SqlCommand cmdPhone = new SqlCommand("INSERT INTO Moderator_phone (id, Phone) VALUES (@Id, @Phone)", con);
                            cmdPhone.Parameters.Add(new SqlParameter("@Id", newModId));
                            cmdPhone.Parameters.Add(new SqlParameter("@Phone", txtModeratorPhone.Text.Trim()));
                            cmdPhone.ExecuteNonQuery();
                        }

                        if (cmpAssignedBus.SelectedIndex > -1 && cmpAssignedBus.Text != "Assigned Bus" && cmpAssignedBus.Text != "None")
                        {
                            string insertManage = @"INSERT INTO Manage (Mod_id, Bus_id) 
                                SELECT @ModId, Bus_id FROM Bus_operations WHERE Bus_number = @BusNum";
                            SqlCommand cmdBus = new SqlCommand(insertManage, con);
                            cmdBus.Parameters.Add(new SqlParameter("@ModId", newModId));
                            cmdBus.Parameters.Add(new SqlParameter("@BusNum", cmpAssignedBus.SelectedItem.ToString()));
                            cmdBus.ExecuteNonQuery();
                        }

                        MessageBox.Show("Moderator added successfully! New ID: " + newModId);
                        ClearFields();
                        break;

                    case "Update":
                        bool updatedSomething = false;
                        string modId = txtModeratorID.Text.Trim();
                        if (string.IsNullOrWhiteSpace(modId))
                        {
                            MessageBox.Show("Please enter an ID to update.");
                            return;
                        }

                        SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Moderators WHERE Id = @Id", con);
                        checkCmd.Parameters.Add(new SqlParameter("@Id", modId));
                        if ((int)checkCmd.ExecuteScalar() == 0)
                        {
                            MessageBox.Show("The ID is unavailable in the database.");
                            return;
                        }

                        if (!string.IsNullOrWhiteSpace(txtFname.Text))
                        {
                            SqlCommand updateFNameCmd = new SqlCommand("UPDATE Moderators SET fname = @FName WHERE Id = @Id", con);
                            updateFNameCmd.Parameters.Add(new SqlParameter("@Id", modId));
                            updateFNameCmd.Parameters.Add(new SqlParameter("@FName", txtFname.Text.Trim()));
                            updateFNameCmd.ExecuteNonQuery();
                            updatedSomething= true;
                        }
                        if (!string.IsNullOrWhiteSpace(txtModeratorName.Text))
                        {
                            SqlCommand updateLNameCmd = new SqlCommand("UPDATE Moderators SET Lname = @LName WHERE Id = @Id", con);
                            updateLNameCmd.Parameters.Add(new SqlParameter("@Id", modId));
                            updateLNameCmd.Parameters.Add(new SqlParameter("@LName", txtModeratorName.Text.Trim()));
                            updateLNameCmd.ExecuteNonQuery();
                            updatedSomething= true;
                        }

                        if (!string.IsNullOrWhiteSpace(txtModeratorPhone.Text))
                        {
                            SqlCommand phoneCmd = new SqlCommand("INSERT INTO Moderator_phone (id, Phone) VALUES (@Id, @Phone)", con);
                            phoneCmd.Parameters.Add(new SqlParameter("@Id", modId));
                            phoneCmd.Parameters.Add(new SqlParameter("@Phone", txtModeratorPhone.Text.Trim()));
                            try 
                            { 
                                phoneCmd.ExecuteNonQuery();
                                updatedSomething = true;
                            }
                            catch (SqlException ex) { if (ex.Number == 2627) MessageBox.Show("Phone number already exists for this moderator."); else throw; }
                        }

                        if (cmpAssignedBus.SelectedIndex > -1 && cmpAssignedBus.Text != "Assigned Bus")
                        {
                            SqlCommand delManage = new SqlCommand("DELETE FROM Manage WHERE Mod_id = @Id", con);
                            delManage.Parameters.Add(new SqlParameter("@Id", modId));
                            delManage.ExecuteNonQuery();

                            if (cmpAssignedBus.Text != "None")
                            {
                                string insertManage = @"INSERT INTO Manage (Mod_id, Bus_id) 
                                                        SELECT @ModId, Bus_id FROM Bus_operations WHERE Bus_number = @BusNum";
                                SqlCommand addManage = new SqlCommand(insertManage, con);
                                addManage.Parameters.Add(new SqlParameter("@ModId", modId));
                                addManage.Parameters.Add(new SqlParameter("@BusNum", cmpAssignedBus.SelectedItem.ToString()));
                                addManage.ExecuteNonQuery();
                                updatedSomething = true;
                            }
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

                    case "Delete Moderator":
                        if (string.IsNullOrWhiteSpace(txtModeratorID.Text))
                        {
                            MessageBox.Show("Please enter a Moderator ID to delete.");
                            return;
                        }

                        SqlCommand delCmd = new SqlCommand("DELETE FROM Moderators WHERE Id = @Id", con);
                        delCmd.Parameters.Add(new SqlParameter("@Id", txtModeratorID.Text.Trim()));
                        delCmd.ExecuteNonQuery();
                        MessageBox.Show("Moderator deleted successfully!");
                        ClearFields();
                        break;

                    case "Delete Phone":
                        if (string.IsNullOrWhiteSpace(txtModeratorID.Text) || string.IsNullOrWhiteSpace(txtModeratorPhone.Text))
                        {
                            MessageBox.Show("Please enter BOTH the Moderator ID and the Phone number to delete.");
                            return;
                        }

                        SqlCommand delPhoneCmd = new SqlCommand("DELETE FROM Moderator_phone WHERE id = @Id AND Phone = @Phone", con);
                        delPhoneCmd.Parameters.Add(new SqlParameter("@Id", txtModeratorID.Text.Trim()));
                        delPhoneCmd.Parameters.Add(new SqlParameter("@Phone", txtModeratorPhone.Text.Trim()));

                        if (delPhoneCmd.ExecuteNonQuery() > 0)
                            MessageBox.Show("Phone number deleted successfully!");
                        else
                            MessageBox.Show("Phone number not found for this moderator.");

                        ClearFields();
                        break;

                    case "Search":
                        dataGridView1.DataSource = null; 
                        dataGridView1.Rows.Clear();

                        SqlCommand cmdSearch = new SqlCommand();
                        cmdSearch.Connection = con;
                        string sel = SearchBy.SelectedItem?.ToString() ?? string.Empty;

                        switch (sel)
                        {
                            case "Name":
                                cmdSearch.CommandText = "SELECT * FROM (" + search_query + ") AS Results WHERE fname LIKE @val OR Lname LIKE @val";
                                cmdSearch.Parameters.Add(new SqlParameter("@val", "%" + txtModeratorName.Text.Trim() + "%"));
                                break;
                            case "ID":
                                cmdSearch.CommandText = "SELECT * FROM (" + search_query + ") AS Results WHERE Id = @val";
                                cmdSearch.Parameters.Add(new SqlParameter("@val", txtModeratorID.Text.Trim()));
                                break;
                            case "Phone":
                                cmdSearch.CommandText = "SELECT * FROM (" + search_query + ") AS Results WHERE Phone_Numbers LIKE @val";
                                cmdSearch.Parameters.Add(new SqlParameter("@val", "%" + txtModeratorPhone.Text.Trim() + "%"));
                                break;
                            case "Bus":
                                cmdSearch.CommandText = "SELECT * FROM (" + search_query + ") AS Results WHERE Bus_number = @val";
                                cmdSearch.Parameters.Add(new SqlParameter("@val", cmpAssignedBus.SelectedItem?.ToString() ?? string.Empty));
                                break;
                        }

                        SqlDataReader reader = cmdSearch.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Columns.Add("Moderator ID");
                        dt.Columns.Add("First Name");
                        dt.Columns.Add("Last Name");
                        dt.Columns.Add("Assigned Bus");
                        dt.Columns.Add("Phone Numbers");

                        while (reader.Read())
                        {
                            DataRow row = dt.NewRow();
                            row["Moderator ID"] = reader["Id"].ToString();
                            row["First Name"] = reader["fname"].ToString();
                            row["Last Name"] = reader["Lname"].ToString();
                            row["Assigned Bus"] = reader["Bus_number"].ToString();
                            row["Phone Numbers"] = reader["Phone_Numbers"].ToString();
                            dt.Rows.Add(row);
                        }
                        reader.Close();
                        dataGridView1.DataSource = dt;
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void BusmodertorForm_Load(object sender, EventArgs e)
        {
            operationType.SelectedIndex = 0; // Set "Add" as default
            UpdateUIForOperation();
        }

        private void txtModeratorName_TextChanged(object sender, EventArgs e)
        {

        }

        private void operationType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ClearFields();
            UpdateUIForOperation();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            SearchBy_SelectedIndexChanged(sender, e);
        }

        private void SearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            foreach (Control ctl in groupBox1.Controls)
            {
                ctl.Visible = false;
                ctl.Enabled = false;
            }
            cmpAssignedBus.Items.Clear();
            cmpAssignedBus.Text = "Assigned Bus";
            string sel = SearchBy.SelectedItem?.ToString() ?? string.Empty;
            switch (sel)
            {
                case "First Name":
                    txtFname.Visible = true;
                    txtFname.Enabled = true;
                    label4.Visible = true;
                    label4.Enabled = true;
                    break;
                case "Last Name":
                    txtModeratorName.Visible = true;
                    txtModeratorName.Enabled = true;
                    label1.Visible = true;
                    label1.Enabled = true;
                    break;
                case "ID":
                    txtModeratorID.Visible = true;
                    txtModeratorID.Enabled = true;
                    label3.Visible = true;
                    label3.Enabled = true;
                    break;
                case "Phone":
                    txtModeratorPhone.Visible = true;
                    txtModeratorPhone.Enabled = true;
                    label2.Visible = true;
                    label2.Enabled = true;
                    break;
                case "Bus":
                    cmpAssignedBus.Items.Clear();
                    cmpAssignedBus.Text = "Assigned Bus";
                    fillBusAll();
                    break;
                default:
                    break;
            }
        }

        private void UpdateUIForOperation()
        {
            string operation = operationType.SelectedItem?.ToString() ?? "Add";
            btnOperation.Text = string.IsNullOrEmpty(operation) ? "Operation" : operation;
            foreach (Control ctl in groupBox1.Controls)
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
                    btnOperation.BackColor = Color.FromArgb(0, 192, 0);
                    txtModeratorID.Visible = false;
                    txtModeratorID.Enabled = false;
                    label3.Visible = false;
                    label3.Enabled = false;
                    cmpAssignedBus.Items.Clear();
                    cmpAssignedBus.Text = "Assigned Bus";
                    fillBusAvailable();
                    break;
                case "Update":
                    btnOperation.Text = "Update";
                    btnOperation.BackColor = Color.Orange;
                    txtModeratorID.Visible = true;
                    txtModeratorID.Enabled = true;
                    label3.Visible = true;
                    label3.Enabled = true;
                    cmpAssignedBus.Items.Clear();
                    cmpAssignedBus.Text = "Assigned Bus";
                    fillBusAvailable();
                    break;
                case "Delete Moderator":
                    btnOperation.Text = "Delete";
                    btnOperation.BackColor = Color.Red;
                    foreach (Control ctl in groupBox1.Controls)
                    {
                        if (ctl != txtModeratorID && ctl != label3)
                        {
                            ctl.Visible = false;
                            ctl.Enabled = false;
                        }
                    }
                    cmpAssignedBus.Items.Clear();
                    cmpAssignedBus.Text = "Assigned Bus";
                    break;
                case "Delete Phone":
                    btnOperation.Text = "Delete";
                    btnOperation.BackColor = Color.Red;
                    foreach (Control ctl in groupBox1.Controls)
                    {
                        if (ctl != txtModeratorPhone && ctl != label2 && ctl != txtModeratorID && ctl != label3)
                        {
                            ctl.Visible = false;
                            ctl.Enabled = false;
                        }
                    }
                    cmpAssignedBus.Items.Clear();
                    cmpAssignedBus.Text = "Assigned Bus";
                    break;
                case "Search":
                    btnOperation.Text = "Search";
                    btnOperation.BackColor = Color.SkyBlue;
                    searchLabel.Visible = true;
                    SearchBy.Visible = true;
                    foreach(Control ctl in groupBox1.Controls)
                    {
                        ctl.Visible = false;
                        ctl.Enabled = false;

                    }
                    cmpAssignedBus.Items.Clear();
                    cmpAssignedBus.Text = "Assigned Bus";
                    break;
            }
        }

        private void ClearFields()
        {
            txtFname.Clear();
            txtModeratorName.Clear();
            txtModeratorID.Clear();
            txtModeratorPhone.Clear();
            cmpAssignedBus.Items.Clear();
            cmpAssignedBus.Text = "Assigned Bus";
            if(operationType.SelectedItem?.ToString() == "Add") fillBusAvailable();
            if(operationType.SelectedItem?.ToString() == "Update") fillBusAvailable();
            if(operationType.SelectedItem?.ToString() == "Search")
            {
                SearchBy.SelectedIndex = -1;
                foreach (Control ctl in groupBox1.Controls)
                {
                    ctl.Visible = true;
                    ctl.Enabled = true;
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
            dataGridView1.DataSource = null;
            dataGridView1.Rows.Clear();
        }
        private void fillBusAvailable()
        {
            cmpAssignedBus.Items.Clear();
            SqlConnection con = new SqlConnection("Data Source=.;Initial Catalog=SchoolBusTrackingSys;Integrated Security=True;");
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(@"SELECT Bus_number FROM Bus_operations WHERE Bus_id NOT IN (SELECT Bus_id FROM Manage);", con); // don't know
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    cmpAssignedBus.Items.Add(reader["Bus_number"].ToString());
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
            cmpAssignedBus.Items.Clear();
            SqlConnection con = new SqlConnection("Data Source=.;Initial Catalog=SchoolBusTrackingSys;Integrated Security=True;");
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(@"SELECT Bus_number FROM Bus_operations;", con);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    cmpAssignedBus.Items.Add(reader["Bus_number"].ToString());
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

        private void btnDisplayAll_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            dataGridView1.Rows.Clear();
            SqlConnection con = new SqlConnection("Data Source=.;Initial Catalog=SchoolBusTrackingSys;Integrated Security=True;");
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(search_query, con);
                SqlDataReader reader = cmd.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Columns.Add("Moderator ID");
                dt.Columns.Add("First Name");
                dt.Columns.Add("Last Name");
                dt.Columns.Add("Assigned Bus");
                dt.Columns.Add("Phone Numbers");

                while (reader.Read())
                {
                    DataRow row = dt.NewRow();
                    row["Moderator ID"] = reader["Id"].ToString();
                    row["First Name"] = reader["fname"].ToString();
                    row["Last Name"] = reader["Lname"].ToString();
                    row["Assigned Bus"] = reader["Bus_number"].ToString();
                    row["Phone Numbers"] = reader["Phone_Numbers"].ToString();
                    dt.Rows.Add(row);
                }
                reader.Close();
                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }
    }
}
