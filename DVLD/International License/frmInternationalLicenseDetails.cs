using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.International_License
{
	public partial class frmInternationalLicenseDetails : Form
	{
		int _LicenseID;

		public frmInternationalLicenseDetails()
		{
			InitializeComponent();
		}

		public frmInternationalLicenseDetails(int LicenseID)
		{
			InitializeComponent();
			_LicenseID = LicenseID;
		}

		private void btnClose_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		private void frmInternationalLicenseDetails_Load(object sender, EventArgs e)
		{
			ctrlInternationalLicenseDetails1.LoadInternationalLicenseInfo(_LicenseID);
		}
	}
}
