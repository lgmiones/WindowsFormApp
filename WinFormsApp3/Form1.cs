namespace WinFormsApp3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text;
            string ageInput = textBox2.Text;

            if (int.TryParse(ageInput, out int age))
            {
                MessageBox.Show($"Hi {name}, your age next year is {++age}");
            }
            else
            {
                MessageBox.Show("Please enter a valid number for age.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
