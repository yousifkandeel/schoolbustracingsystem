using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace schoolbustracingsystem
{
    public partial class BusoperationsForm : Form
    {
        private string search_query = @"SELECT b.Bus_id, b.Capcity, b.Bus_number, 
                                               r.Route_id, r.Route_name, r.StartLocation 
                                        FROM Bus_operations b 
                                        LEFT JOIN Routee r ON b.Route_id = r.Route_id";
        public BusoperationsForm()
        {
            InitializeComponent();
        }

        private void groupBox2_Enter(object sender, EventArgs e) { }

        private void label3_Click(object sender, EventArgs e) { }

        private void button3_Click(object sender, EventArgs e) { }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
            dgvBusInfo.DataSource = null;
            dgvBusInfo.Rows.Clear();
        }

        private void ClearFields()
        {
            txtBusID.Clear();
            NumCapacity.Value = NumCapacity.Minimum;
            txtBusNumber.Clear();
            txtRouteID.Clear();
            txtRouteName.Clear();
            txtStartLocation.Clear();
            if(operationType.SelectedItem?.ToString() == "Search")
            {
                SearchBy.SelectedIndex = -1;
                foreach(Control ctl in groupBox1.Controls)
                {
                    ctl.Visible = false; 
                    ctl.Enabled = false;
                }
            }

        }

        private void BusoperationsForm_Load(object sender, EventArgs e)
        {
            operationType.SelectedIndex = 0; // Set "Add" as default
            UpdateUIForOperation();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
        private void button4_Click(object sender, EventArgs e)
        {
            string operation = operationType.SelectedItem?.ToString() ?? "Add";
            SqlConnection con = new SqlConnection("Data Source=.;Initial Catalog=SchoolBusTrackingSys;Integrated Security=True;");
            try
            {
                con.Open();
                switch (operation)
                {
                    case "Add":
                        int? newRouteId = null;
                        if (!string.IsNullOrWhiteSpace(txtRouteName.Text) || !string.IsNullOrWhiteSpace(txtStartLocation.Text))
                        {
                            SqlCommand cmdRoute = new SqlCommand(@"INSERT INTO Routee (StartLocation, Route_name) 
                                                                VALUES (@StartLoc, @RouteName); 
                                                                SELECT SCOPE_IDENTITY();", con);
                            cmdRoute.Parameters.Add(new SqlParameter("@StartLoc", txtStartLocation.Text.Trim()));
                            cmdRoute.Parameters.Add(new SqlParameter("@RouteName", txtRouteName.Text.Trim()));

                            newRouteId = Convert.ToInt32(cmdRoute.ExecuteScalar());
                        }

                        // 2. Add Bus if bus fields are filled
                        if (!string.IsNullOrWhiteSpace(txtBusNumber.Text))
                        {
                            SqlCommand cmdBus = new SqlCommand("INSERT INTO Bus_operations (Capcity, Bus_number, Route_id) VALUES (@Cap, @BusNum, @RouteId)", con);
                            cmdBus.Parameters.Add(new SqlParameter("@Cap", NumCapacity.Value));
                            cmdBus.Parameters.Add(new SqlParameter("@BusNum", txtBusNumber.Text.Trim()));

                            if (newRouteId.HasValue)
                                cmdBus.Parameters.Add(new SqlParameter("@RouteId", newRouteId.Value));
                            else
                                cmdBus.Parameters.Add(new SqlParameter("@RouteId", DBNull.Value));

                            cmdBus.ExecuteNonQuery();
                        }

                        MessageBox.Show("Record(s) added successfully!");
                        ClearFields();
                        break;
                    case "Update Bus":
                        string busId = txtBusID.Text.Trim();
                        if(string.IsNullOrWhiteSpace(busId))
                        {
                            MessageBox.Show("Please enter Bus ID to update.");
                            return;
                        }
                        SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Bus_operations WHERE Bus_id = @Id", con);
                        checkCmd.Parameters.Add(new SqlParameter("@Id", busId));
                        int count = (int)checkCmd.ExecuteScalar();
                        if (count == 0)
                        {
                            MessageBox.Show("The ID is unavailable in the database.");
                            return;
                        }
                        List<string> setClauses = new List<string>();
                        SqlCommand updateCmd = new SqlCommand();
                        updateCmd.Connection = con;
                        updateCmd.Parameters.Add(new SqlParameter("@Id", busId));
                        if(!string.IsNullOrWhiteSpace(txtBusNumber.Text))
                        {
                            setClauses.Add("Bus_number = @BusNum");
                            updateCmd.Parameters.Add(new SqlParameter("@BusNum", txtBusNumber.Text.Trim()));
                        }
                        if(NumCapacity.Value > 0)
                        {
                            setClauses.Add("Capcity = @Cap");
                            updateCmd.Parameters.Add(new SqlParameter("@Cap", NumCapacity.Value));
                        }
                        if(!string.IsNullOrWhiteSpace(txtRouteID.Text))
                        {
                            SqlCommand checkRouteExist = new SqlCommand("SELECT COUNT(*) FROM Routee WHERE Route_id = @RouteId", con);
                            checkRouteExist.Parameters.Add(new SqlParameter("@RouteId", txtRouteID.Text.Trim()));

                            if ((int)checkRouteExist.ExecuteScalar() == 0)
                            {
                                MessageBox.Show("Cannot assign bus: Route ID '" + txtRouteID.Text + "' does not exist in the database. Please create the route first.", "Invalid Route", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                            setClauses.Add("Route_id = @RouteId");
                            updateCmd.Parameters.Add(new SqlParameter("@RouteId", txtRouteID.Text.Trim()));
                        }
                        if(setClauses.Count > 0)
                        {
                            updateCmd.CommandText = "UPDATE Bus_operations SET " + string.Join(", ", setClauses) + " WHERE Bus_id = @Id";
                            updateCmd.ExecuteNonQuery();
                        }
                        else
                        {
                            MessageBox.Show("Please enter at least one field to update.");
                            return;
                        }
                        MessageBox.Show("Update successful");
                        ClearFields();
                        break;
                    case "Update Route":
                        string routeId = txtRouteID.Text.Trim();
                        if (string.IsNullOrWhiteSpace(routeId))
                        {
                            MessageBox.Show("Please enter Route ID to update.");
                            return;
                        }
                        SqlCommand checkRouteCmd = new SqlCommand("SELECT COUNT(*) FROM Routee WHERE Route_id = @Id", con);
                        checkRouteCmd.Parameters.Add(new SqlParameter("@Id", routeId));
                        int routeCount = (int)checkRouteCmd.ExecuteScalar();
                        if (routeCount == 0)
                        {
                            MessageBox.Show("The ID is unavailable in the database.");
                            return;
                        }
                        List<string> routeSetClauses = new List<string>();
                        SqlCommand updateRouteCmd = new SqlCommand();
                        updateRouteCmd.Connection = con;
                        updateRouteCmd.Parameters.Add(new SqlParameter("@Id", routeId));
                        if (!string.IsNullOrWhiteSpace(txtRouteName.Text))
                        {
                            routeSetClauses.Add("Route_name = @RouteName");
                            updateRouteCmd.Parameters.Add(new SqlParameter("@RouteName", txtRouteName.Text.Trim()));
                        }
                        if (!string.IsNullOrWhiteSpace(txtStartLocation.Text))
                        {
                            routeSetClauses.Add("StartLocation = @StartLoc");
                            updateRouteCmd.Parameters.Add(new SqlParameter("@StartLoc", txtStartLocation.Text.Trim()));
                        }
                        if (routeSetClauses.Count > 0)
                        {
                            updateRouteCmd.CommandText = "UPDATE Routee SET " + string.Join(", ", routeSetClauses) + " WHERE Route_id = @Id";
                            updateRouteCmd.ExecuteNonQuery();
                        }
                        else
                        {
                            MessageBox.Show("Please enter at least one field to update.");
                            return;
                        }
                        MessageBox.Show("Update successful");
                        ClearFields();
                        break;
                    case "Delete":
                        if(string.IsNullOrWhiteSpace(txtBusID.Text) && string.IsNullOrWhiteSpace(txtRouteID.Text))
                        {
                            MessageBox.Show("Please enter Bus ID or Route ID to delete.");
                            return;
                        }
                        if(!string.IsNullOrWhiteSpace(txtBusID.Text))
                        {
                            SqlCommand delBusCmd = new SqlCommand("DELETE FROM Bus_operations WHERE Bus_id = @Id", con);
                            delBusCmd.Parameters.Add(new SqlParameter("@Id", txtBusID.Text.Trim()));
                            delBusCmd.ExecuteNonQuery();
                            MessageBox.Show("Bus record deleted successfully.");
                        }
                        if(!string.IsNullOrWhiteSpace(txtRouteID.Text))
                        {
                            SqlCommand delRouteCmd = new SqlCommand("DELETE FROM Routee WHERE Route_id = @Id", con);
                            delRouteCmd.Parameters.Add(new SqlParameter("@Id", txtRouteID.Text.Trim()));
                            delRouteCmd.ExecuteNonQuery();
                            MessageBox.Show("Route record deleted successfully.");
                        }
                        ClearFields();
                        break;
                    case "Search":
                        dgvBusInfo.DataSource = null;
                        dgvBusInfo.Rows.Clear();
                        SqlCommand cmd = new SqlCommand();
                        cmd.Connection = con;
                        string sel = SearchBy.SelectedItem?.ToString() ?? string.Empty;
                        switch (sel)
                        {
                            case "Bus ID":
                                cmd.CommandText = search_query + " WHERE b.Bus_id = @Val";
                                cmd.Parameters.Add(new SqlParameter("@Val", txtBusID.Text.Trim()));
                                break;
                            case "Capacity":
                                cmd.CommandText = search_query + " WHERE b.Capcity = @Val";
                                cmd.Parameters.Add(new SqlParameter("@Val", NumCapacity.Value));
                                break;
                            case "Bus Number":
                                cmd.CommandText = search_query + " WHERE b.Bus_number = @Val";
                                cmd.Parameters.Add(new SqlParameter("@Val", txtBusNumber.Text.Trim()));
                                break;
                            case "Route ID":
                                cmd.CommandText = search_query + " WHERE r.Route_id = @Val";
                                cmd.Parameters.Add(new SqlParameter("@Val", txtRouteID.Text.Trim()));
                                break;
                            case "Route name":
                                cmd.CommandText = search_query + " WHERE r.Route_name Like @Val";
                                cmd.Parameters.Add(new SqlParameter("@Val", "%" + txtRouteName.Text.Trim() + "%"));
                                break;
                            case "Start Location":
                                cmd.CommandText = search_query + " WHERE r.StartLocation LIKE @Val";
                                cmd.Parameters.Add(new SqlParameter("@Val", "%" + txtStartLocation.Text.Trim() + "%"));
                                break;
                        }
                        SqlDataReader reader = cmd.ExecuteReader();

                        DataTable dt = new DataTable();
                        dt.Columns.Add("Bus ID");
                        dt.Columns.Add("Capacity");
                        dt.Columns.Add("Bus Number");
                        dt.Columns.Add("Route ID");
                        dt.Columns.Add("Route Name");
                        dt.Columns.Add("Start Location");

                        while (reader.Read())
                        {
                            DataRow row = dt.NewRow();
                            row["Bus ID"] = reader["Bus_id"].ToString();
                            row["Capacity"] = reader["Capcity"].ToString();
                            row["Bus Number"] = reader["Bus_Number"].ToString();
                            row["Route ID"] = reader["Route_id"].ToString();
                            row["Route Name"] = reader["Route_name"].ToString();
                            row["Start Location"] = reader["StartLocation"].ToString();
                            dt.Rows.Add(row);
                        }
                        reader.Close();
                        dgvBusInfo.DataSource = dt;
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


        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void txtDriverLicense_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtRouteID_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        // Added: handle selection changes in the operationType ComboBox
        private void operationType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ClearFields();
            UpdateUIForOperation();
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
            foreach (Control ctl in groupBox2.Controls)
            {
                ctl.Visible = true;
                ctl.Enabled = true;

            }

            searchLabel.Visible = false;
            SearchBy.Visible = false;
            lblUpdateInfo.Visible = false;

            switch (operation)
            {
                case "Add":
                    btnOperation.BackColor = Color.Lime;
                    txtBusID.Visible = false;
                    txtBusID.Enabled = false;
                    label1.Visible = false;
                    label1.Enabled = false;
                    txtRouteID.Visible = false;
                    txtRouteID.Enabled = false;
                    label2.Visible = false;
                    label2.Enabled = false;
                    break;
                case "Update Bus":
                    btnOperation.BackColor = Color.Orange;
                    txtBusID.Visible = true;
                    txtBusID.Enabled = true;
                    label1.Visible = true;
                    label1.Enabled = true;
                    foreach (Control ctl in groupBox2.Controls)
                    {
                        if (ctl == txtRouteID || ctl == label2)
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
                    break;
                case "Update Route":
                    foreach (Control ctl in groupBox1.Controls)
                    {
                         ctl.Visible = false;
                         ctl.Enabled = false;
                    }
                    foreach (Control ctl in groupBox2.Controls)
                    {
                        ctl.Visible = true;
                        ctl.Enabled = true;
                    }
                    break;
                case "Delete":
                    btnOperation.BackColor = Color.Red;
                    foreach (Control ctl in groupBox1.Controls)
                    {
                        if (ctl == txtBusID || ctl == label1)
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
                    foreach (Control ctl in groupBox2.Controls)
                    {
                        if (ctl == txtRouteID || ctl == label2)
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
                    break;
                case "Search":
                    btnOperation.BackColor = Color.SkyBlue;
                    searchLabel.Visible = true;
                    SearchBy.Visible = true;
                    foreach (Control ctl in groupBox1.Controls)
                    {
                        ctl.Visible = false;
                        ctl.Enabled = false;
                    }
                    foreach (Control ctl in groupBox2.Controls)
                    {
                        ctl.Visible = false;
                        ctl.Enabled = false;
                    }
                    break;
                default:
                    break;
            }
        }

        private void SearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Enable only corresponding field(s) for search
            foreach (Control ctl in groupBox1.Controls)
            {
                ctl.Visible = false; ctl.Enabled = false;
            }
            foreach (Control ctl in groupBox2.Controls)
            {
                ctl.Visible = false; ctl.Enabled = false;
            }

            string sel = SearchBy.SelectedItem?.ToString() ?? string.Empty;
            switch (sel)
            {
                case "Bus ID":
                    txtBusID.Visible = true;
                    txtBusID.Enabled = true;
                    label1.Visible = true;
                    label1.Enabled = true;
                    break;
                case "Capacity":
                    NumCapacity.Visible = true;
                    NumCapacity.Enabled = true;
                    label3.Visible = true;
                    label3.Enabled = true;
                    break;
                case "Bus Number":
                    txtBusNumber.Visible = true;
                    txtBusNumber.Enabled = true;
                    bn.Visible = true;
                    bn.Enabled = true;
                    break;
                case "Route ID":
                    txtRouteID.Visible = true;
                    txtRouteID.Enabled = true;
                    label2.Visible = true;
                    label2.Enabled = true;
                    break;
                case "Route name":
                    txtRouteName.Visible = true;
                    txtRouteName.Enabled = true;
                    label7.Visible = true;
                    label7.Enabled = true;
                    break;
                case "Start Location":
                    txtStartLocation.Visible = true;
                    txtStartLocation.Enabled = true;
                    label6.Visible = true;
                    label6.Enabled = true;
                    break;
                default:
                    break;
            }
        }

        private void btnDisplayAll_Click(object sender, EventArgs e)
        {
            dgvBusInfo.DataSource = null;
            dgvBusInfo.Rows.Clear();
            SqlConnection con = new SqlConnection("Data Source=.;Initial Catalog=SchoolBusTrackingSys;Integrated Security=True;");
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(search_query, con);
                SqlDataReader reader = cmd.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Columns.Add("Bus ID");
                dt.Columns.Add("Capacity");
                dt.Columns.Add("Bus Number");
                dt.Columns.Add("Route ID");
                dt.Columns.Add("Route Name");
                dt.Columns.Add("Start Location");

                while (reader.Read())
                {
                    DataRow row = dt.NewRow();
                    row["Bus ID"] = reader["Bus_id"].ToString();
                    row["Capacity"] = reader["Capcity"].ToString();
                    row["Bus Number"] = reader["Bus_Number"].ToString();
                    row["Route ID"] = reader["Route_id"].ToString();
                    row["Route Name"] = reader["Route_name"].ToString();
                    row["Start Location"] = reader["StartLocation"].ToString();
                    dt.Rows.Add(row);
                }
                reader.Close();
                dgvBusInfo.DataSource = dt;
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
