using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.License
{
	public partial class frmLicenseDetails : Form
	{
		public frmLicenseDetails()
		{
			InitializeComponent();
		}

		public frmLicenseDetails(int localDrivingLicenseApplicationID)
		{
			InitializeComponent();
			ctrlLicensDetails1.LoadLicenseInfo(localDrivingLicenseApplicationID);
		}

		public static frmLicenseDetails CreateWithLocalApplicationID(int localDrivingLicenseApplicationID)
		{
			frmLicenseDetails form = new frmLicenseDetails();
			form.ctrlLicensDetails1.LoadLicenseInfo(localDrivingLicenseApplicationID);
			return form;
		}

		public static frmLicenseDetails CreateWithLicenseID(int licenseID)
		{
			frmLicenseDetails form = new frmLicenseDetails();
			form.ctrlLicensDetails1.LoadLicenseInfoByLID(licenseID);
			return form;
		}

		private void btnClose_Click(object sender, EventArgs e)
		{
			this.Close();
		}
	}
}
