using System.Diagnostics.Eventing.Reader;

namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (username.Text != string.Empty && password.Text != string.Empty)
            {
                Form f2 = new Form();
                f2.Show();

            }
            else
            {
                MessageBox.Show("please enter the correct usernme and password");
            }
        }

        private void cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
