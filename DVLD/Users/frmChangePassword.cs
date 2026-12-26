using DVLDBusinessLogicLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Users
{
    public partial class frmChangePassword : Form
    {
        int _UserID;
        public frmChangePassword()
        {
            InitializeComponent();
        }

        public frmChangePassword(int UserID)
        {
            InitializeComponent();
            ctrlUserInfo1.LoadUserInfo(UserID);
            ctrlPersonDetails1.LoadPersonDetails(ctrlUserInfo1._PersonID);
            _UserID = UserID;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure?", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK) 
            {
                if (clsUser.UpdatePassword(_UserID, txtNewPassword.Text.Trim()))
                    MessageBox.Show("Password Changed", "Done", MessageBoxButtons.OK);
                else
                    MessageBox.Show("Password dose not changed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtCurrentPassword_Validating(object sender, CancelEventArgs e)
        {
            if (!clsUser.IsPasswordCorrect(_UserID, txtCurrentPassword.Text.Trim())) 
            {
                errorProvider1.SetError(txtCurrentPassword, "Password Incorrect");
            }
            else
            {
                errorProvider1.SetError(txtCurrentPassword, "");
            }
        }

        private void txtConfirmPassword_TextChanged(object sender, EventArgs e)
        {
            if (txtConfirmPassword.Text.Trim() != txtNewPassword.Text.Trim())
            {
                errorProvider1.SetError(txtConfirmPassword, "Password dose not match");
            }
            else
            {
                errorProvider1.SetError(txtConfirmPassword, "");
            }
        }
    }
}
