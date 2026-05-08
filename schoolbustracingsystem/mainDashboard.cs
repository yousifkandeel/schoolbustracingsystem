namespace schoolbustracingsystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Manage Students
            StudentForm studentWindow = new StudentForm();
            studentWindow.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            // Manage Bus and Operations
            BusoperationsForm busWindow = new BusoperationsForm();
            busWindow.Show();
        }

        private void button1btnDriver_Click(object sender, EventArgs e)
        {
            // Manage Drivers
            assignmentForm driverWindow = new assignmentForm();
            driverWindow.Show();
        }

        private void btnModerator_Click(object sender, EventArgs e)
        {
            // Manage Moderators
            BusmodertorForm moderatorWindow = new BusmodertorForm();
            moderatorWindow.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
