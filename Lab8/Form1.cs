using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Lab8
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string password = txtPassword.Text;

            bool isLengthValid = password.Length >= 8;
            bool hasNumber = Regex.IsMatch(password, @"\d");
            bool hasUpper = Regex.IsMatch(password, @"[A-Z && А-Я]");

            if (isLengthValid && hasNumber && hasUpper)
            {
               
                errorProvider1.SetError(txtPassword, "");
                MessageBox.Show("Пароль правильний.");
                BackColor = Color.LightGreen;
            }
            else
            {
             
                errorProvider1.SetError(txtPassword, "");
                MessageBox.Show("Пароль не правильний.");
                BackColor = Color.LightCoral;
            }
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
