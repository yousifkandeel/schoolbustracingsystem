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
            // 1. Create an instance of the Student form
            StudentForm studentWindow = new StudentForm();

            // 2. Show the new form
            studentWindow.Show();

            // 3. Optional: Hide the current dashboard so it's not messy
            // this.Hide();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }
    }
}
