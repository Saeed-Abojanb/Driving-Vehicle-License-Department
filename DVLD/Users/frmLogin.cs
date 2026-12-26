using DVLDBusinessLogicLayer;
using System;
using System.Windows.Forms;

namespace DVLD.Users
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            string storedUsername;
            string storedPassword;

            if (clsStoredCredentials.GetCredentials(out storedUsername, out storedPassword))
            {
                txtUserName.Text = storedUsername;
                txtPassword.Text = storedPassword;
                chbRememberMe.Checked = true;
            }
            else
            {
                chbRememberMe.Checked = false;
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUserName.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter both username and password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            clsUser User = clsUser.CheckLoginUser(txtUserName.Text.Trim(), txtPassword.Text.Trim());

            if (User != null)
            {
                clsCurrentUser.CurrentUser = User;
                if (chbRememberMe.Checked)
                {
                    clsStoredCredentials.SaveCredentials(txtUserName.Text.Trim(), txtPassword.Text.Trim());
                    //string user = txtUserName.Text.Trim();
                    //string pass = txtPassword.Text.Trim();
                    //File.WriteAllText(_loginInfoPath, $"{user}#//#{pass}");
                }
                else
                    clsStoredCredentials.DeleteCredentials();
                Form frmMainScreen = new frmMainScreen();
                this.Hide();
                frmMainScreen.ShowDialog();
                this.Show();
            }
            else
                MessageBox.Show("Invalid User Name or Password", "Login Faild", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}