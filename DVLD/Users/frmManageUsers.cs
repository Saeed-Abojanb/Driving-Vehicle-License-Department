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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DVLD.Users
{
    public partial class frmManageUsers : Form
    {
        DataTable _dt = new DataTable();

        public frmManageUsers()
        {
            InitializeComponent();
        }

        private void _initDataTable()
        {
            _dt.Columns.Add("UserID", typeof(int));
            _dt.Columns.Add("PersonID", typeof(int));
            _dt.Columns.Add("Full Name", typeof(string));
            _dt.Columns.Add("User Name", typeof(string));
            _dt.Columns.Add("Is Active", typeof(bool));
        }

        private void _RefreshUsers()
        {
            _dt.Clear();
            lbRecordCount.Text = "Record(s) #";
            DataTable dt = clsUser.GetAllUsersToShow();

            foreach(DataRow row in dt.Rows)
            {
                _dt.Rows.Add(row["UserID"], row["PersonID"], row["FullName"], row["UserName"], row["IsActive"]);
            }
            dgvUsers.DataSource = _dt;
            lbRecordCount.Text = $"Record(s) #:{_dt.Rows.Count}";
        }

        private void AdjustDataGridViewHeight()
        {
            int rowHeight = dgvUsers.RowTemplate.Height;
            int totalHeight = dgvUsers.ColumnHeadersHeight + (dgvUsers.Rows.Count * rowHeight);
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.ScrollBars = ScrollBars.Vertical;
            dgvUsers.RowHeadersVisible = false;
        }

        private void frmManageUsers_Load(object sender, EventArgs e)
        {
            AdjustDataGridViewHeight();
            _initDataTable();
            _RefreshUsers();
            cmbFilter.SelectedIndex = 0;
        }

        private void btnAddNewUser_Click(object sender, EventArgs e)
        {
            frmAddEditUser frmAddEdit = new frmAddEditUser();
            frmAddEdit.ShowDialog();
            _RefreshUsers();
        }

        private void showUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUserDetails frmDetails = new frmUserDetails(Convert.ToInt32(dgvUsers.CurrentRow.Cells[0].Value), Convert.ToInt32(dgvUsers.CurrentRow.Cells[1].Value));
            frmDetails.ShowDialog();
            _RefreshUsers();
        }

        private void addNewUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditUser frmAddEdit = new frmAddEditUser();
            frmAddEdit.ShowDialog();
            _RefreshUsers();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditUser frmAddEdit = new frmAddEditUser(Convert.ToInt32(dgvUsers.CurrentRow.Cells[0].Value));
            frmAddEdit.ShowDialog();
            _RefreshUsers();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure to delete this user", "Convirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (clsUser.DeleteUesr(Convert.ToInt32(dgvUsers.CurrentRow.Cells[0].Value)))
                {
                    MessageBox.Show("User Deleted Successfuly", "Delete", MessageBoxButtons.OK);
                    _RefreshUsers();
                }
                else
                    MessageBox.Show("You cant delete this user", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChangePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangePassword frmChangePassword = new frmChangePassword(Convert.ToInt32(dgvUsers.CurrentRow.Cells[0].Value));
            frmChangePassword.ShowDialog();
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            string filterText = txtFilter.Text.Trim().Replace("'", "");

            if (string.IsNullOrEmpty(filterText))
            {
                _RefreshUsers();
                return;
            }

            if (cmbFilter.SelectedItem == null)
                return;

            string selectedDisplayColumn = cmbFilter.Text;
            string dbColumnName = clsUser.GetColumnName(cmbFilter.Text);

            try
            {
                DataTable filterdData = clsUser.GetFilterUsersToShow(dbColumnName, filterText);

                _dt.Clear();
                foreach (DataRow row in filterdData.Rows)
                {
                    _dt.Rows.Add(row["UserID"], row["PersonID"], row["FullName"], row["UserName"], row["IsActive"]);
                }
                dgvUsers.DataSource = _dt;
                lbRecordCount.Text = $"Record(s) #:{_dt.Rows.Count}";

            }
            catch (Exception ex)
            {

                MessageBox.Show("An error occurred during filtering:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
