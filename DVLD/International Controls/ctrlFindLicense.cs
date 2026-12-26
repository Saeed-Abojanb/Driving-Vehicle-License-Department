using System;
using System.Windows.Forms;

namespace DVLD.International_Controls
{
	public partial class ctrlFindLicense : UserControl
	{
		public int _LicenseID { get; private set; }

		public ctrlFindLicense()
		{
			InitializeComponent();
		}

		public event Action<int> OnDataLoaded;

		protected virtual void DataLoaded(int LicenseID)
		{
			Action<int> handler = OnDataLoaded;
			if (handler != null)
			{
				handler(_LicenseID);
			}
		}

		private void btnFind_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtLicenseID.Text))
			{
				MessageBox.Show("Please enter a License ID.", "Missing Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtLicenseID.Focus();
				return;
			}

			if (!int.TryParse(txtLicenseID.Text.Trim(), out int licenseID))
			{
				MessageBox.Show("Invalid License ID. Please enter numbers only.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtLicenseID.Focus();
				return;
			}

			ctrlLicensDetails1.LoadLicenseInfoByLID(licenseID);

			if (ctrlLicensDetails1._DataLoaded)
			{
				_LicenseID = ctrlLicensDetails1._LicenseID;
				if (OnDataLoaded != null)
					OnDataLoaded(_LicenseID);
			}
		}
	}
}