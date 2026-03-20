using System.DirectoryServices.ActiveDirectory;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace PracticeExersiseApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void lblPassword_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (txtUserName.Text.Length < 5)
            {
                txtUserName.BackColor = Color.OrangeRed;
            }

            else
            {
                txtUserName.BackColor = Color.LightGreen;
            }
        }

                private void btnLogin_Click(object sender, EventArgs e)
                {
                    string username = txtUserName.Text;
                    string password = txtPassword.Text;

                    if (username == "")
                    {
                        MessageBox.Show("Please Enter Your Username", "Required Field", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtUserName.Focus();
                    }

                    else if (password == "")
                    {
                        MessageBox.Show("Please Enter Your Password", "Required Field", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtPassword.Focus();
                    }

                    else if (password.Length < 8)
                    {
                        MessageBox.Show("Password Must be atleast 8 characters", "Password Lenght", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtPassword.Focus();
                    }


                    else
                    {
                        if ((username == "admin") && (password == "admin123"))
                        {
                            MessageBox.Show("Welcome Administrator", "Welcome Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            MDIMain mdiMain = new MDIMain();
                            mdiMain.Show();
                            this.Hide();
                    }

                        else
                        {
                            MessageBox.Show("Password is Incorrect", "Incorrect Passord", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtPassword.Focus();
                        }
                        //MessageBox.Show("Welcome " + username, "Welcome", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        // MessageBox.Show("This is working", "Caption");
                        // MessageBox.Show("This is working too", "Caption", MessageBoxButtons.AbortRetryIgnore);
                    }

                }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUserName.Clear();
            txtPassword.Clear();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Exit ?", "EXITING.....", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnShowPassword_MouseHover(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = false;
        }

        private void btnShowPassword_MouseLeave(object sender, EventArgs e)
        {

            txtPassword.UseSystemPasswordChar = true;
        }
    }
}
