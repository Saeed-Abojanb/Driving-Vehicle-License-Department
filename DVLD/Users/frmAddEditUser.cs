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
    public partial class frmAddEditUser : Form
    {
        clsUser _User;
        enum enMode { AddNew=0 , Update=1 };
        enMode Mode = enMode.AddNew;
        public frmAddEditUser()
        {
            InitializeComponent();
            LoadUserInfo();
        }

        public frmAddEditUser(int UserID)
        {
            InitializeComponent();
            LoadUserInfo(UserID);
        }

        private void LoadUserInfo()
        {
            if (Mode == enMode.AddNew)
            {
                _User = new clsUser();
                lbTitel.Text = "Add New User";
            }
        }

        private void LoadUserInfo(int UserID)
        {
            _User=clsUser.LoadUserInfo(UserID);

            if (_User != null)
            {
                Mode = enMode.Update;
                lbTitel.Text = "Update User";
                ctrlPersonDetailsWithFind1.FillDataBack(_User.PersonID);
                txtUserName.Text = _User.UserName;
                txtPassword.Text = _User.Password;
                txtConfirmPassword.Text = _User.Password;
                txtPassword.Enabled = false;          
                txtConfirmPassword.Enabled = false;
                chkIsActive.Checked = _User.IsActive;
                lbUserID.Text = _User.UserID.ToString();
            }
            else
                MessageBox.Show("User Not Found", "Invalid ID", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void frmAddEditUser_Load(object sender, EventArgs e)
        {
           
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            tapcontrol.SelectedTab = tpLoginInfo;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool _CheckUserInfo()
        {
            if (string.IsNullOrWhiteSpace(txtUserName.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
                return false;

            if (txtPassword.Text.Trim() != txtConfirmPassword.Text.Trim())
                return false;

            if (Mode == enMode.AddNew && clsUser.IsUserExist(txtUserName.Text.Trim()))
                return false;

            if (Mode == enMode.Update)
            {
                clsUser existingUser = clsUser.GetUserByUserName(txtUserName.Text.Trim());
                if (existingUser != null && existingUser.UserID != _User.UserID)
                    return false;
            }

            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure", "Add user", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK) 
            {
                if (_CheckUserInfo())
                {
                    _User.PersonID = ctrlPersonDetailsWithFind1._PersonID;
                    _User.UserName = txtUserName.Text.Trim();
                    if (Mode == enMode.AddNew)
                        _User.Password = txtPassword.Text.Trim(); _User.IsActive = chkIsActive.Checked;
                    if (_User.Save())
                    {
                        MessageBox.Show("User added successfuly", "Complete", MessageBoxButtons.OK);
                        lbUserID.Text = _User.UserID.ToString();
                        Mode = enMode.Update;
                        txtPassword.Enabled = false;
                        txtConfirmPassword.Enabled = false;
                        lbTitel.Text = "Update User";
                    }
                    else
                        MessageBox.Show("User added faild", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                    MessageBox.Show("Invalid Input", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtUserName_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {
            if (clsUser.IsUserExist(txtUserName.Text.Trim()))
                errorProvider1.SetError(txtUserName, "This User Name Alrady Exist");
            else
                errorProvider1.SetError(txtUserName, "");
        }

        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (txtPassword.Text.Trim().Replace("'", "") != txtConfirmPassword.Text.Trim().Replace("'", ""))
                errorProvider1.SetError(txtConfirmPassword, "Password dose not match");
            else
                errorProvider1.SetError(txtConfirmPassword, "");
        }
    }
}
