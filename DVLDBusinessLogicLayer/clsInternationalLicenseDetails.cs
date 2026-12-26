using DVLDDataAccessLayer;
using System;

namespace DVLDBusinessLogicLayer
{
	public class clsInternationalLicenseDetails
	{
		public int InternationalLicenseID { get; private set; }
		public int ApplicationID { get; private set; }
		public int DriverID { get; private set; }
		public DateTime IssueDate { get; private set; }
		public DateTime ExpirationDate { get; private set; }
		public bool IsActive { get; private set; }
		public string NationalNo { get; private set; }
		public string FullName { get; private set; }
		public DateTime DateOfBirth { get; private set; }
		public short Gendor { get; private set; }
		public string ImagePath { get; private set; }

		private clsInternationalLicenseDetails(
			int internationalLicenseID, int applicationID, int driverID,
			DateTime issueDate, DateTime expirationDate, bool isActive,
			string nationalNo, string fullName, DateTime dateOfBirth, short gendor, string imagePath)
		{
			this.InternationalLicenseID = internationalLicenseID;
			this.ApplicationID = applicationID;
			this.DriverID = driverID;
			this.IssueDate = issueDate;
			this.ExpirationDate = expirationDate;
			this.IsActive = isActive;
			this.NationalNo = nationalNo;
			this.FullName = fullName;
			this.DateOfBirth = dateOfBirth;
			this.Gendor = gendor;
			this.ImagePath = imagePath;
		}

		public static clsInternationalLicenseDetails FindByLocalLicenseID(int LocalLicenseID)
		{
			int InternationalLicenseID = -1, ApplicationID = -1, DriverID = -1;
			short Gendor = 0;
			DateTime IssueDate = DateTime.MinValue, ExpirationDate = DateTime.MinValue, DateOfBirth = DateTime.MinValue;
			bool IsActive = false;
			string NationalNo = "", FullName = "", ImagePath = "";

			bool isFound = clsInternationalLicensesData.GetInternationalLicenseInfoByLocalLicenseID(
				LocalLicenseID, ref InternationalLicenseID, ref ApplicationID, ref DriverID,
				ref IssueDate, ref ExpirationDate, ref IsActive,
				ref NationalNo, ref FullName, ref DateOfBirth, ref Gendor, ref ImagePath);

			if (isFound)
			{
				return new clsInternationalLicenseDetails(
					InternationalLicenseID, ApplicationID, DriverID,
					IssueDate, ExpirationDate, IsActive,
					NationalNo, FullName, DateOfBirth, Gendor, ImagePath);
			}
			else
			{
				return null;
			}
		}
	}
}