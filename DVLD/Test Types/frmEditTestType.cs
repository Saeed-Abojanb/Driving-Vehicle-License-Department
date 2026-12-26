using DVLDBusinessLogicLayer;
using System;
using System.Windows.Forms;

namespace DVLD.Test_Types
{
	public partial class frmEditTestType : Form
	{
		private clsTestTypes testTypes;

		public frmEditTestType()
		{
			InitializeComponent();
		}

		public frmEditTestType(int TestTypeID)
		{
			InitializeComponent();
			LoadTestTypeData(TestTypeID);
		}

		private void LoadTestTypeData(int TestTypeID)
		{
			testTypes = clsTestTypes.LoadTestTypeInfo(TestTypeID);

			if (testTypes != null)
			{
				labelID.Text = testTypes.TestTypeID.ToString();
				txtTitle.Text = testTypes.TestTypeTitle;
				txtDescription.Text = testTypes.TestTypeDescription;
				txtFees.Text = testTypes.TestTypeFees.ToString();
			}
		}

		private void btnClose_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		private void btnSave_Click(object sender, EventArgs e)
		{
			if (MessageBox.Show("Are you suer?", "Conferm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
			{
				testTypes.TestTypeTitle = txtTitle.Text.Trim();
				testTypes.TestTypeDescription = txtDescription.Text.Trim();
				testTypes.TestTypeFees = Convert.ToDecimal(txtFees.Text);
				if (testTypes.UpdateTestType())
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