using DVLD.People;
using System;
using System.Windows.Forms;

namespace DVLD.People_Controls
{
	public partial class ctrlPersonDetailsWithFind : UserControl
	{
		public int _PersonID { get; private set; }
		public string _NationalNo { get; private set; }

		public ctrlPersonDetailsWithFind()
		{
			InitializeComponent();
		}

		private void pbAddNew_Click(object sender, EventArgs e)
		{
			frmPeopleAddEdit frmAddEdit = new frmPeopleAddEdit();
			frmAddEdit.DataBack += FillDataBack;
			frmAddEdit.ShowDialog();
		}

		public void LoadInfo(int PersonID)
		{
			ctrlPersonDetails1.LoadPersonDetails(PersonID);
		}

		public void FillDataBack(int PersonID)
		{
			ctrlPersonDetails1.LoadPersonDetails(PersonID);
			cmbFindBy.SelectedIndex = 1;
		}

		private void pbSearch_Click(object sender, EventArgs e)
		{
			switch (cmbFindBy.Text)
			{
				case "NationalNo":
					ctrlPersonDetails1.LoadPersonDetails(txtSearch.Text);
					break;

				case "PersonID":
					ctrlPersonDetails1.LoadPersonDetails(Convert.ToInt32(txtSearch.Text));
					break;
			}
			_PersonID = ctrlPersonDetails1._PersonID;
			_NationalNo = ctrlPersonDetails1._NationalNo;
		}

		private void ctrlPersonDetailsWithFind_Load(object sender, EventArgs e)
		{
			cmbFindBy.SelectedIndex = 0;
		}

		private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (cmbFindBy.Text == "PersonID")
			{
				// منع أي شيء غير الأرقام
				if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
				{
					e.Handled = true;
				}
			}
		}

		private void txtSearch_KeyDown(object sender, KeyEventArgs e)
		{
			if (cmbFindBy.Text == "PersonID")
			{
				// إلغاء اللصق (Ctrl+V)
				if (e.Control && e.KeyCode == Keys.V)
				{
					e.SuppressKeyPress = true;
				}
			}
		}
	}
}