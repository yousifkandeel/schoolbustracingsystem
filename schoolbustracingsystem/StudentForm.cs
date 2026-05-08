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
    public partial class StudentForm : Form
    {
        private string search_query = @"SELECT 
                                            s.Id AS Student_ID, s.F_name AS First_name, s.L_name AS Last_name, s.Date_Of_birth AS Date_of_birth,
                                            s.Building AS Building, s.street AS Street, s.city AS City, b.Bus_number AS Bus,
                                            m.fname + ' ' + m.Lname AS Moderator, r.Route_name AS Route,
                                            (SELECT STRING_AGG(Phone, ', ') FROM Students_phone sp WHERE sp.S_id = s.Id) AS Phone_number
                                        FROM Students s
                                        LEFT JOIN Bus_operations b ON s.Bus_id = b.Bus_id
                                        LEFT JOIN Moderators m ON s.Mod_id = m.Id
                                        LEFT JOIN Routee r ON s.Route_id = r.Route_id";

        public StudentForm()
        {
            InitializeComponent();
        }

        private void StudentForm_Load(object sender, EventArgs e)
        {
            operationType.SelectedIndex = 0; // Set "Add" as default
            UpdateUIForOperation();
        }

        private void searchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            foreach (Control ctl in groupBox1.Controls)
            {
                ctl.Visible = false;
                ctl.Enabled = false;
            }
            AssignedBus.Items.Clear();
            AssignedBus.Text = "Assigned Bus";
            AssignedModerator.Items.Clear();
            AssignedModerator.Text = "Moderator";
            Route.Items.Clear();
            Route.Text = "Route";

            string sel = searchBy.SelectedItem?.ToString() ?? string.Empty;
            switch (sel)
            {
                case "Student ID":
                    txtStudentID.Visible = true;
                    txtStudentID.Enabled = true;
                    label1.Visible = true;
                    label1.Enabled = true;
                    break;
                case "First name":
                    txtFirstName.Visible = true;
                    txtFirstName.Enabled = true;
                    label2.Visible = true;
                    label2.Enabled = true;
                    break;
                case "Last name":
                    txtLastName.Visible = true;
                    txtLastName.Enabled = true;
                    label3.Visible = true;
                    label3.Enabled = true;
                    break;
                case "Date of birth":
                    dtpDateOfBirth.Visible = true;
                    dtpDateOfBirth.Enabled = true;
                    label4.Visible = true;
                    label4.Enabled = true;
                    break;
                case "Building":
                    txtBuilding.Visible = true;
                    txtBuilding.Enabled = true;
                    label5.Visible = true;
                    label5.Enabled = true;
                    break;
                case "Street":
                    txtStreet.Visible = true;
                    txtStreet.Enabled = true;
                    label8.Visible = true;
                    label8.Enabled = true;
                    break;
                case "City":
                    txtCity.Visible = true;
                    txtCity.Enabled = true;
                    label6.Visible = true;
                    label6.Enabled = true;
                    break;
                case "Phone number":
                    txtPhone.Visible = true;
                    txtPhone.Enabled = true;
                    label7.Visible = true;
                    label7.Enabled = true;
                    break;
                case "Bus":
                    AssignedBus.Visible = true;
                    AssignedBus.Enabled = true;
                    fillBusAll();
                    break;
                case "Moderator":
                    AssignedModerator.Visible = true;
                    AssignedModerator.Enabled = true;
                    fillModAll();
                    break;
                case "Route":
                    Route.Visible = true;
                    Route.Enabled = true;
                    fillRouteAll();
                    break;
                default:
                    break;
            }
        }

        private void operationType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ClearFields();
            UpdateUIForOperation();
        }

        private void UpdateUIForOperation()
        {
            string operation = operationType.SelectedItem?.ToString() ?? "Add";

            foreach (Control ctl in groupBox1.Controls)
            {
                ctl.Visible = true;
                ctl.Enabled = true;
            }
            AssignedBus.Visible = true; AssignedBus.Enabled = true;
            AssignedModerator.Visible = true; AssignedModerator.Enabled = true;
            Route.Visible = true; Route.Enabled = true;

            searchLabel.Visible = false;
            searchBy.Visible = false;

            switch (operation)
            {
                case "Add":
                    btnOperation.Text = "Add";
                    btnOperation.BackColor = Color.Lime;
                    txtStudentID.Visible = false;
                    txtStudentID.Enabled = false;
                    label1.Visible = false;
                    label1.Enabled = false;

                    AssignedBus.Items.Clear();
                    AssignedBus.Text = "Assigned Bus";
                    AssignedModerator.Items.Clear();
                    AssignedModerator.Text = "Moderator";
                    Route.Items.Clear();
                    Route.Text = "Route";

                    fillBusAvailable();
                    fillModAvailable();
                    fillRouteAvailable();
                    break;

                case "Update":
                    btnOperation.Text = "Update";
                    btnOperation.BackColor = Color.Orange;
                    txtStudentID.Visible = true;
                    txtStudentID.Enabled = true;
                    label1.Visible = true;
                    label1.Enabled = true;

                    AssignedBus.Items.Clear();
                    AssignedBus.Text = "Assigned Bus";
                    AssignedModerator.Items.Clear();
                    AssignedModerator.Text = "Moderator";
                    Route.Items.Clear();
                    Route.Text = "Route";

                    fillBusAvailable();
                    fillModAvailable();
                    fillRouteAvailable();
                    break;

                case "Delete Student":
                    btnOperation.Text = "Delete";
                    btnOperation.BackColor = Color.Red;
                    foreach (Control ctl in groupBox1.Controls)
                    {
                        if (ctl == txtStudentID || ctl == label1)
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
                    AssignedBus.Items.Clear();
                    AssignedBus.Text = "Assigned Bus";
                    AssignedModerator.Items.Clear();
                    AssignedModerator.Text = "Moderator";
                    Route.Items.Clear();
                    Route.Text = "Route";
                    break;

                case "Delete Phone":
                    btnOperation.Text = "Delete Phone";
                    btnOperation.BackColor = Color.Red;
                    foreach (Control ctl in groupBox1.Controls)
                    {
                        if (ctl == txtPhone || ctl == label7 || ctl == txtStudentID || ctl == label1)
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
                    AssignedBus.Items.Clear();
                    AssignedBus.Text = "Assigned Bus";
                    AssignedModerator.Items.Clear();
                    AssignedModerator.Text = "Moderator";
                    Route.Items.Clear();
                    Route.Text = "Route";
                    break;

                case "Search":
                    btnOperation.Text = "Search";
                    btnOperation.BackColor = Color.SkyBlue;
                    searchLabel.Visible = true;
                    searchBy.Visible = true;
                    foreach (Control ctl in groupBox1.Controls)
                    {
                        ctl.Visible = false;
                        ctl.Enabled = false;
                    }
                    AssignedBus.Items.Clear();
                    AssignedBus.Text = "Assigned Bus";
                    AssignedModerator.Items.Clear();
                    AssignedModerator.Text = "Moderator";
                    Route.Items.Clear();
                    Route.Text = "Route";
                    break;
            }
        }

        private void ClearFields()
        {
            txtStudentID.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtBuilding.Clear();
            txtStreet.Clear();
            txtCity.Clear();
            txtPhone.Clear();
            dtpDateOfBirth.Value = DateTime.Now;
            AssignedBus.Items.Clear();
            AssignedBus.Text = "Assigned Bus";
            AssignedModerator.Items.Clear();
            AssignedModerator.Text = "Moderator";
            Route.Items.Clear();
            Route.Text = "Route";
            if(operationType.SelectedItem?.ToString() == "Update")
            {
                fillBusAvailable();
                fillModAvailable();
                fillRouteAvailable();
            }
            if (operationType.SelectedItem?.ToString() == "Add")
            {
                fillBusAvailable();
                fillModAvailable();
                fillRouteAvailable();
            }
            if (operationType.SelectedItem?.ToString() == "Search")
            {
                searchBy.SelectedIndex = -1;
                foreach (Control ctl in groupBox1.Controls)
                {
                    ctl.Visible = false;
                    ctl.Enabled = false;
                }
                searchLabel.Visible = true;
                searchBy.Visible = true;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
            dgvStudents.DataSource = null;
            dgvStudents.Rows.Clear();
        }
        private void fillBusAvailable() {
            AssignedBus.Items.Clear();
            AssignedBus.Items.Add("None");
            AssignedBus.Items.Add("Null");
            SqlConnection con = new SqlConnection("Data Source=.;Initial Catalog=SchoolBusTrackingSys;Integrated Security=True;");
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(@"SELECT b.Bus_number 
                         FROM Bus_operations b
                         LEFT JOIN Students s ON b.Bus_id = s.Bus_id
                         GROUP BY b.Bus_id, b.Bus_number, b.Capcity
                         HAVING COUNT(s.Id) < b.Capcity;", con);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    AssignedBus.Items.Add(reader["Bus_number"].ToString());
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
            AssignedBus.Items.Clear();
            AssignedBus.Items.Add("None");
            AssignedBus.Items.Add("Null");
            SqlConnection con = new SqlConnection("Data Source=.;Initial Catalog=SchoolBusTrackingSys;Integrated Security=True;");
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(@"SELECT Bus_number FROM Bus_operations;", con);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    AssignedBus.Items.Add(reader["Bus_number"].ToString());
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
        private void fillModAvailable()
        {
            AssignedModerator.Items.Clear();
            AssignedModerator.Items.Add("None");
            AssignedModerator.Items.Add("Null");
            SqlConnection con = new SqlConnection("Data Source=.;Initial Catalog=SchoolBusTrackingSys;Integrated Security=True;");
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(@"SELECT DISTINCT m.Id 
                                                    FROM Moderators m
                                                    INNER JOIN Manage mg ON m.Id = mg.Mod_id
                                                    INNER JOIN Bus_operations b ON mg.Bus_id = b.Bus_id
                                                    WHERE b.Bus_id IN (
                                                    SELECT b2.Bus_id 
                                                    FROM Bus_operations b2
                                                    LEFT JOIN Students s ON b2.Bus_id = s.Bus_id
                                                    GROUP BY b2.Bus_id, b2.Capcity
                                                    HAVING COUNT(s.Id) < b2.Capcity)", con);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    AssignedModerator.Items.Add(reader["Id"].ToString());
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

        private void fillModAll()
        {
            AssignedModerator.Items.Clear();
            AssignedModerator.Items.Add("None");
            AssignedModerator.Items.Add("Null");
            SqlConnection con = new SqlConnection("Data Source=.;Initial Catalog=SchoolBusTrackingSys;Integrated Security=True;");
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(@"SELECT Id FROM Moderators;", con);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    AssignedModerator.Items.Add(reader["Id"].ToString());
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
        private void fillRouteAvailable()
        {
            Route.Items.Clear();
            Route.Items.Add("None");
            Route.Items.Add("Null");
            SqlConnection con = new SqlConnection("Data Source=.;Initial Catalog=SchoolBusTrackingSys;Integrated Security=True;");
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(@"SELECT DISTINCT r.Route_name 
                                                    FROM Routee r
                                                    INNER JOIN Bus_operations b ON r.Route_id = b.Route_id
                                                    WHERE b.Bus_id IN (
                                                    SELECT b2.Bus_id 
                                                    FROM Bus_operations b2
                                                    LEFT JOIN Students s ON b2.Bus_id = s.Bus_id
                                                    GROUP BY b2.Bus_id, b2.Capcity
                                                    HAVING COUNT(s.Id) < b2.Capcity)", con);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Route.Items.Add(reader["Route_name"].ToString());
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

        private void fillRouteAll()
        {
            Route.Items.Clear();
            Route.Items.Add("None");
            Route.Items.Add("Null");
            SqlConnection con = new SqlConnection("Data Source=.;Initial Catalog=SchoolBusTrackingSys;Integrated Security=True;");
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(@"SELECT Route_name FROM Routee;", con);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Route.Items.Add(reader["Route_name"].ToString());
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
                        if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text))
                        {
                            MessageBox.Show("Please enter at least the First and Last name of the student.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        string insertStudent = @"INSERT INTO Students (F_name, L_name, Date_Of_birth, Building, street, city) 
                                                 VALUES (@FName, @LName, @DOB, @Bld, @Str, @City); 
                                                 SELECT SCOPE_IDENTITY();";
                        SqlCommand cmdAdd = new SqlCommand(insertStudent, con);
                        cmdAdd.Parameters.Add(new SqlParameter("@FName", txtFirstName.Text.Trim()));
                        cmdAdd.Parameters.Add(new SqlParameter("@LName", txtLastName.Text.Trim()));
                        cmdAdd.Parameters.Add(new SqlParameter("@DOB", dtpDateOfBirth.Value.Date));
                        cmdAdd.Parameters.Add(new SqlParameter("@Bld", txtBuilding.Text.Trim()));
                        cmdAdd.Parameters.Add(new SqlParameter("@Str", txtStreet.Text.Trim()));
                        cmdAdd.Parameters.Add(new SqlParameter("@City", txtCity.Text.Trim()));

                        int newStudentId = Convert.ToInt32(cmdAdd.ExecuteScalar());

                        if (!string.IsNullOrWhiteSpace(txtPhone.Text))
                        {
                            SqlCommand cmdPhone = new SqlCommand("INSERT INTO Students_phone (S_id, Phone) VALUES (@Id, @Phone)", con);
                            cmdPhone.Parameters.Add(new SqlParameter("@Id", newStudentId));
                            cmdPhone.Parameters.Add(new SqlParameter("@Phone", txtPhone.Text.Trim()));
                            cmdPhone.ExecuteNonQuery();
                        }

                        List<string> fkClauses = new List<string>();
                        SqlCommand fkCmd = new SqlCommand();
                        fkCmd.Connection = con;
                        fkCmd.Parameters.Add(new SqlParameter("@Id", newStudentId));

                        if (AssignedBus.SelectedIndex > -1 && AssignedBus.Text != "Assigned Bus" && AssignedBus.Text != "None" && AssignedBus.Text != "Null")
                        {
                            fkClauses.Add("Bus_id = (SELECT Bus_id FROM Bus_operations WHERE Bus_number = @BusNum)");
                            fkCmd.Parameters.Add(new SqlParameter("@BusNum", AssignedBus.SelectedItem.ToString()));
                        }
                        if (AssignedModerator.SelectedIndex > -1 && AssignedModerator.Text != "Moderator" && AssignedModerator.Text != "None" && AssignedModerator.Text != "Null")
                        {
                            fkClauses.Add("Mod_id = @ModId");
                            fkCmd.Parameters.Add(new SqlParameter("@ModId", AssignedModerator.SelectedItem.ToString()));
                        }
                        if (Route.SelectedIndex > -1 && Route.Text != "Route" && Route.Text != "None" && Route.Text != "Null")
                        {
                            fkClauses.Add("Route_id = (SELECT Route_id FROM Routee WHERE Route_name = @RName)");
                            fkCmd.Parameters.Add(new SqlParameter("@RName", Route.SelectedItem.ToString()));
                        }

                        if (fkClauses.Count > 0)
                        {
                            fkCmd.CommandText = "UPDATE Students SET " + string.Join(", ", fkClauses) + " WHERE Id = @Id";
                            fkCmd.ExecuteNonQuery();
                        }

                        MessageBox.Show("Student added successfully! New ID: " + newStudentId);
                        ClearFields();
                        break;

                    case "Update":
                        string studentId = txtStudentID.Text.Trim();
                        if (string.IsNullOrWhiteSpace(studentId))
                        {
                            MessageBox.Show("Please enter an ID to update.");
                            return;
                        }

                        SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Students WHERE Id = @Id", con);
                        checkCmd.Parameters.Add(new SqlParameter("@Id", studentId));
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
                        updateCmd.Parameters.Add(new SqlParameter("@Id", studentId));

                        if (!string.IsNullOrWhiteSpace(txtFirstName.Text))
                        {
                            setClauses.Add("F_name = @FName");
                            updateCmd.Parameters.Add(new SqlParameter("@FName", txtFirstName.Text.Trim()));
                        }
                        if (!string.IsNullOrWhiteSpace(txtLastName.Text))
                        {
                            setClauses.Add("L_name = @LName");
                            updateCmd.Parameters.Add(new SqlParameter("@LName", txtLastName.Text.Trim()));
                        }
                        if (dtpDateOfBirth.Value.Date != DateTime.Now.Date)
                        {
                            setClauses.Add("Date_Of_birth = @DOB");
                            updateCmd.Parameters.Add(new SqlParameter("@DOB", dtpDateOfBirth.Value.Date));
                        }
                        if (!string.IsNullOrWhiteSpace(txtBuilding.Text))
                        {
                            setClauses.Add("Building = @Bld");
                            updateCmd.Parameters.Add(new SqlParameter("@Bld", txtBuilding.Text.Trim()));
                        }
                        if (!string.IsNullOrWhiteSpace(txtStreet.Text))
                        {
                            setClauses.Add("street = @Str");
                            updateCmd.Parameters.Add(new SqlParameter("@Str", txtStreet.Text.Trim()));
                        }
                        if (!string.IsNullOrWhiteSpace(txtCity.Text))
                        {
                            setClauses.Add("city = @City");
                            updateCmd.Parameters.Add(new SqlParameter("@City", txtCity.Text.Trim()));
                        }

                        // Foreign Key Updates - "None" is ignored, "Null" sets to NULL in DB
                        if (AssignedBus.SelectedIndex > -1 && AssignedBus.Text != "Assigned Bus" && AssignedBus.Text != "None")
                        {
                            if (AssignedBus.Text == "Null") setClauses.Add("Bus_id = NULL");
                            else
                            {
                                setClauses.Add("Bus_id = (SELECT Bus_id FROM Bus_operations WHERE Bus_number = @BusNum)");
                                updateCmd.Parameters.Add(new SqlParameter("@BusNum", AssignedBus.SelectedItem.ToString()));
                            }
                        }

                        if (AssignedModerator.SelectedIndex > -1 && AssignedModerator.Text != "Moderator" && AssignedModerator.Text != "None")
                        {
                            if (AssignedModerator.Text == "Null") setClauses.Add("Mod_id = NULL");
                            else
                            {
                                setClauses.Add("Mod_id = @ModId");
                                updateCmd.Parameters.Add(new SqlParameter("@ModId", AssignedModerator.SelectedItem.ToString()));
                            }
                        }

                        if (Route.SelectedIndex > -1 && Route.Text != "Route" && Route.Text != "None")
                        {
                            if (Route.Text == "Null") setClauses.Add("Route_id = NULL");
                            else
                            {
                                setClauses.Add("Route_id = (SELECT Route_id FROM Routee WHERE Route_name = @RName)");
                                updateCmd.Parameters.Add(new SqlParameter("@RName", Route.SelectedItem.ToString()));
                            }
                        }
                        if (setClauses.Count > 0)
                        {
                            updateCmd.CommandText = "UPDATE Students SET " + string.Join(", ", setClauses) + " WHERE Id = @Id";
                            updateCmd.ExecuteNonQuery();
                            updatedSomething = true;
                        }
                        if (!string.IsNullOrWhiteSpace(txtPhone.Text))
                        {
                            SqlCommand phoneCmd = new SqlCommand("INSERT INTO Students_phone (S_id, Phone) VALUES (@Id, @Phone)", con);
                            phoneCmd.Parameters.Add(new SqlParameter("@Id", studentId));
                            phoneCmd.Parameters.Add(new SqlParameter("@Phone", txtPhone.Text.Trim()));
                            try 
                            {
                                phoneCmd.ExecuteNonQuery();
                                updatedSomething= true;
                            }
                            catch (SqlException ex) { if (ex.Number == 2627) MessageBox.Show("Phone number already exists for this student."); else throw; }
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
                    case "Delete Student":
                        if (string.IsNullOrWhiteSpace(txtStudentID.Text))
                        {
                            MessageBox.Show("Please enter a Student ID to delete.");
                            return;
                        }
                        SqlCommand delCmd = new SqlCommand("DELETE FROM Students WHERE Id = @Id", con);
                        delCmd.Parameters.Add(new SqlParameter("@Id", txtStudentID.Text.Trim()));
                        delCmd.ExecuteNonQuery();
                        MessageBox.Show("Student deleted successfully!");
                        ClearFields();
                        break;

                    case "Delete Phone":
                        if (string.IsNullOrWhiteSpace(txtStudentID.Text) || string.IsNullOrWhiteSpace(txtPhone.Text))
                        {
                            MessageBox.Show("Please enter BOTH the Student ID and the Phone number to delete.");
                            return;
                        }
                        SqlCommand delPhoneCmd = new SqlCommand("DELETE FROM Students_phone WHERE S_id = @Id AND Phone = @Phone", con);
                        delPhoneCmd.Parameters.Add(new SqlParameter("@Id", txtStudentID.Text.Trim()));
                        delPhoneCmd.Parameters.Add(new SqlParameter("@Phone", txtPhone.Text.Trim()));

                        int rowsAffected = delPhoneCmd.ExecuteNonQuery();
                        if (rowsAffected > 0) MessageBox.Show("Phone number deleted successfully!");
                        else MessageBox.Show("Phone number not found for this student.");
                        ClearFields();
                        break;

                    case "Search":
                        dgvStudents.DataSource = null;
                        dgvStudents.Rows.Clear();
                        SqlCommand cmdSearch = new SqlCommand();
                        cmdSearch.Connection = con;
                        string sel = searchBy.SelectedItem?.ToString() ?? string.Empty;

                        switch (sel)
                        {
                            case "Student ID":
                                cmdSearch.CommandText = "SELECT * FROM (" + search_query + ") AS Results WHERE Student_ID = @val";
                                cmdSearch.Parameters.AddWithValue("@val", txtStudentID.Text.Trim());
                                break;
                            case "First name":
                                cmdSearch.CommandText = "SELECT * FROM (" + search_query + ") AS Results WHERE First_name LIKE '%' + @val + '%'";
                                cmdSearch.Parameters.AddWithValue("@val", txtFirstName.Text.Trim());
                                break;
                            case "Last name":
                                cmdSearch.CommandText = "SELECT * FROM (" + search_query + ") AS Results WHERE Last_name LIKE '%' + @val + '%'";
                                cmdSearch.Parameters.AddWithValue("@val", txtLastName.Text.Trim());
                                break;
                            case "Date of birth":
                                cmdSearch.CommandText = "SELECT * FROM (" + search_query + ") AS Results WHERE Date_of_birth = @val";
                                cmdSearch.Parameters.AddWithValue("@val", dtpDateOfBirth.Value.Date);
                                break;
                            case "Building":
                                cmdSearch.CommandText = "SELECT * FROM (" + search_query + ") AS Results WHERE Building LIKE '%' + @val + '%'";
                                cmdSearch.Parameters.AddWithValue("@val", txtBuilding.Text.Trim());
                                break;
                            case "Street":
                                cmdSearch.CommandText = "SELECT * FROM (" + search_query + ") AS Results WHERE Street LIKE '%' + @val + '%'";
                                cmdSearch.Parameters.AddWithValue("@val", txtStreet.Text.Trim());
                                break;
                            case "City":
                                cmdSearch.CommandText = "SELECT * FROM (" + search_query + ") AS Results WHERE City LIKE '%' + @val + '%'";
                                cmdSearch.Parameters.AddWithValue("@val", txtCity.Text.Trim());
                                break;
                            case "Phone number":
                                cmdSearch.CommandText = "SELECT * FROM (" + search_query + ") AS Results WHERE Phone_number LIKE '%' + @val + '%'";
                                cmdSearch.Parameters.AddWithValue("@val", txtPhone.Text.Trim());
                                break;
                            case "Bus":
                                cmdSearch.CommandText = "SELECT * FROM (" + search_query + ") AS Results WHERE Bus = @val";
                                cmdSearch.Parameters.AddWithValue("@val", AssignedBus.SelectedItem?.ToString() ?? string.Empty);
                                break;
                            case "Moderator":
                                cmdSearch.CommandText = "SELECT * FROM (" + search_query + ") AS Results WHERE Moderator = (SELECT fname + ' ' + Lname FROM Moderators WHERE Id = @val)";
                                cmdSearch.Parameters.AddWithValue("@val", AssignedModerator.SelectedItem?.ToString() ?? string.Empty);
                                break;
                            case "Route":
                                cmdSearch.CommandText = "SELECT * FROM (" + search_query + ") AS Results WHERE Route = @val";
                                cmdSearch.Parameters.AddWithValue("@val", Route.SelectedItem?.ToString() ?? string.Empty);
                                break;
                        }

                        SqlDataReader reader = cmdSearch.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Columns.Add("ID"); dt.Columns.Add("First Name"); dt.Columns.Add("Last Name"); dt.Columns.Add("DOB");
                        dt.Columns.Add("Building"); dt.Columns.Add("Street"); dt.Columns.Add("City");
                        dt.Columns.Add("Bus"); dt.Columns.Add("Moderator"); dt.Columns.Add("Route"); dt.Columns.Add("Phones");

                        while (reader.Read())
                        {
                            DataRow row = dt.NewRow();
                            row["ID"] = reader["Student_ID"].ToString();
                            row["First Name"] = reader["First_name"].ToString();
                            row["Last Name"] = reader["Last_name"].ToString();
                            row["DOB"] = reader["Date_of_birth"] != DBNull.Value ? Convert.ToDateTime(reader["Date_of_birth"]).ToString("yyyy-MM-dd") : "";
                            row["Building"] = reader["Building"].ToString();
                            row["Street"] = reader["Street"].ToString();
                            row["City"] = reader["City"].ToString();
                            row["Bus"] = reader["Bus"].ToString();
                            row["Moderator"] = reader["Moderator"].ToString();
                            row["Route"] = reader["Route"].ToString();
                            row["Phones"] = reader["Phone_number"].ToString();
                            dt.Rows.Add(row);
                        }
                        reader.Close();
                        dgvStudents.DataSource = dt;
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

        private void btnDisplayAll_Click_1(object sender, EventArgs e)
        {
            dgvStudents.DataSource = null;
            dgvStudents.Rows.Clear();
            SqlConnection con = new SqlConnection("Data Source=.;Initial Catalog=SchoolBusTrackingSys;Integrated Security=True;");
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(search_query, con);
                SqlDataReader reader = cmd.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Columns.Add("ID"); dt.Columns.Add("First Name"); dt.Columns.Add("Last Name"); dt.Columns.Add("DOB");
                dt.Columns.Add("Building"); dt.Columns.Add("Street"); dt.Columns.Add("City");
                dt.Columns.Add("Bus"); dt.Columns.Add("Moderator"); dt.Columns.Add("Route"); dt.Columns.Add("Phones");

                while (reader.Read())
                {
                    DataRow row = dt.NewRow();
                    row["ID"] = reader["Student_ID"].ToString();
                    row["First Name"] = reader["First_name"].ToString();
                    row["Last Name"] = reader["Last_name"].ToString();
                    row["DOB"] = reader["Date_of_birth"] != DBNull.Value ? Convert.ToDateTime(reader["Date_of_birth"]).ToString("yyyy-MM-dd") : "";
                    row["Building"] = reader["Building"].ToString();
                    row["Street"] = reader["Street"].ToString();
                    row["City"] = reader["City"].ToString();
                    row["Bus"] = reader["Bus"].ToString();
                    row["Moderator"] = reader["Moderator"].ToString();
                    row["Route"] = reader["Route"].ToString();
                    row["Phones"] = reader["Phone_number"].ToString();
                    dt.Rows.Add(row);
                }
                reader.Close();
                dgvStudents.DataSource = dt;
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

        // Empty events to prevent designer errors
        private void label1_Click(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void txtLastName_TextChanged(object sender, EventArgs e) { }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { searchBy_SelectedIndexChanged(sender, e); }
    }
}