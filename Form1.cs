using System.Windows.Forms;

namespace array2
{
    public partial class Form1 : Form
    {
        string name, pas;
        public Form1()
        {
            InitializeComponent();
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Equals(name)&& textBox2.Text.Equals(pas))
            {
                MessageBox.Show("login success");
                errorProvider1.Clear();
                errorProvider2.Clear();
            }
            else
            {
                if (!textBox1.Text.Equals(name))
                {
                    errorProvider1.SetError(textBox1, "username is not correct");
                }
                else
                    errorProvider1.Clear();
               
                if (!textBox2.Text.Equals(pas))
                {
                    errorProvider1.SetError(textBox2, "username is not correct");
                }
                else
                    errorProvider2.Clear();
            }
        }
    }
}
