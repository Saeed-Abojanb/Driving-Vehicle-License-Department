using DVLDDataAccessLayer;

namespace DVLDBusinessLogicLayer
{
	public class clsLocalDrivingLicense
	{
		public int LocaleDrivingLicenseApplicationID { get; set; }
		public int ApplicationID { get; set; }
		public int LicenseClassID { get; set; }

		public clsLocalDrivingLicense()
		{
			this.LocaleDrivingLicenseApplicationID = -1;
			this.ApplicationID = -1;
			this.LicenseClassID = -1;
		}

		private clsLocalDrivingLicense(int localeDrivingLicenseApplicationID, int applicationID, int licenseClassID)
		{
			this.LocaleDrivingLicenseApplicationID = localeDrivingLicenseApplicationID;
			this.ApplicationID = applicationID;
			this.LicenseClassID = licenseClassID;
		}

		public static clsLocalDrivingLicense GetLocalDrivingLicenseApplication(int LocaleDrivingLicenseApplicationID)
		{
			int ApplicationID = -1, LicenseClassID = -1;

			if (clsLocalDrivingLicenseData.GetLocalDrivingLicenseDataByID(LocaleDrivingLicenseApplicationID,
				ref ApplicationID, ref LicenseClassID))
				return new clsLocalDrivingLicense(LocaleDrivingLicenseApplicationID, ApplicationID, LicenseClassID);
			else
				return null;
		}

		public bool AddNewLocalDrivingLicenseApplication()
		{
			this.LocaleDrivingLicenseApplicationID = clsLocalDrivingLicenseData.AddNewLocalDrivingLicenseApplication(
				this.ApplicationID, this.LicenseClassID);

			return (this.LocaleDrivingLicenseApplicationID != -1);
		}

		public static bool DeleteLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID)
		{
			return clsLocalDrivingLicenseData.DeleteLocalDrivingLicenseApplication(LocalDrivingLicenseApplicationID);
		}

		public static bool IsApplicationExist(string NationalNo, string ClassName)
		{
			return clsLocalDrivingLicenseData.IsLocalDrivingLicenseApplicationExist(NationalNo, ClassName);
		}
	}
}