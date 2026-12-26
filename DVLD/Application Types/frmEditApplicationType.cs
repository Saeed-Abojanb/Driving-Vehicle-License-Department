using DVLDBusinessLogicLayer;
using System;
using System.Windows.Forms;

namespace DVLD.Application_Types
{
	public partial class frmEditApplicationType : Form
	{
		private clsApplicationType applicationType;

		public frmEditApplicationType()
		{
			InitializeComponent();
		}

		private void _LoadApplicationTypeInfo(int ApplicationTypeID)
		{
			applicationType = clsApplicationType.LoadApplicationTypeInfo(ApplicationTypeID);
			if (applicationType != null)
			{
				labelID.Text = applicationType.ApplicationTypeID.ToString();
				txtTitle.Text = applicationType.ApplicationTypeTitle;
				txtFees.Text = applicationType.ApplicationFees.ToString();
			}
		}

		public frmEditApplicationType(int ApplicationTypeID)
		{
			InitializeComponent();
			_LoadApplicationTypeInfo(ApplicationTypeID);
		}

		private void btnClose_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		private void btnSave_Click(object sender, EventArgs e)
		{
			if (MessageBox.Show("Are you suer?", "Conferm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
			{
				applicationType.ApplicationTypeTitle = txtTitle.Text.Trim();
				applicationType.ApplicationFees = Convert.ToDecimal(txtFees.Text);
				if (applicationType.UpdateApplicationType())
					MessageBox.Show("Data Updated Successfuly", "Done", MessageBoxButtons.OK);
				else
					MessageBox.Show("Data Updated Faild", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void txtFees_KeyDown(object sender, KeyEventArgs e)
		{
			if (txtFees.Text == "PersonID")
			{
				// إلغاء اللصق (Ctrl+V)
				if (e.Control && e.KeyCode == Keys.V)
				{
					e.SuppressKeyPress = true;
				}
			}
		}

		private void txtFees_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (txtFees.Text == "PersonID")
			{
				// منع أي شيء غير الأرقام
				if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
				{
					e.Handled = true;
				}
			}
		}
	}
}