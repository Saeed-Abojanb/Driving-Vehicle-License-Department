using DVLDDataAccessLayer;
using System;

namespace DVLDBusinessLogicLayer
{
	public class clsLicenseInfo
	{
		public int PersonID { get; private set; }
		public string NationalNo { get; private set; }
		public string FullName { get; private set; }
		public string ImagePath { get; private set; }
		public DateTime DateOfBirth { get; private set; }
		public int Gender { get; private set; }

		public int DriverID { get; private set; }
		public int LicenseID { get; private set; }
		public DateTime IssueDate { get; private set; }
		public DateTime ExpirationDate { get; private set; }
		public bool IsActive { get; private set; }
		public decimal PaidFees { get; private set; }
		public string Notes { get; private set; }
		public string LicenseClassName { get; private set; }

		public short IssueReason { get; private set; }

		private clsLicenseInfo(
			int personID, string nationalNo, string fullName, string imagePath, DateTime dateOfBirth, int gender,
			int driverID, int licenseID, DateTime issueDate, DateTime expirationDate, bool isActive, decimal paidFees,
			string licenseClassName, short issueReason, string notes)
		{
			this.PersonID = personID;
			this.NationalNo = nationalNo;
			this.FullName = fullName;
			this.ImagePath = imagePath;
			this.DateOfBirth = dateOfBirth;
			this.Gender = gender;
			this.DriverID = driverID;
			this.LicenseID = licenseID;
			this.IssueDate = issueDate;
			this.ExpirationDate = expirationDate;
			this.IsActive = isActive;
			this.PaidFees = paidFees;
			this.LicenseClassName = licenseClassName;
			this.IssueReason = issueReason;
			this.Notes = notes;
		}

		public static clsLicenseInfo FindByLocalApplicationID(int LocalDrivingLicenseApplicationID)
		{
			int PersonID = -1, DriverID = -1, LicenseID = -1, Gender = 0;
			short IssueReason = 0;
			string NationalNo = "", FullName = "", ImagePath = "", LicenseClassName = "", Notes = "";
			DateTime DateOfBirth = DateTime.MinValue, IssueDate = DateTime.MinValue, ExpirationDate = DateTime.MinValue;
			bool IsActive = false;
			decimal PaidFees = 0;

			bool isFound = clsLicensesData.GetFullLicenseInfoByLocalAppID(
				LocalDrivingLicenseApplicationID,
				out PersonID, out NationalNo, out FullName, out ImagePath, out DateOfBirth, out Gender,
				out DriverID, out LicenseID, out IssueDate, out ExpirationDate, out IsActive, out PaidFees,
				out LicenseClassName, out IssueReason, out Notes);

			if (isFound)
			{
				return new clsLicenseInfo(
					PersonID, NationalNo, FullName, ImagePath, DateOfBirth, Gender,
					DriverID, LicenseID, IssueDate, ExpirationDate, IsActive, PaidFees,
					LicenseClassName, IssueReason, Notes);
			}
			else
			{
				return null;
			}
		}

		public static clsLicenseInfo FindByLicenseID(int LicenseID)
		{
			int PersonID = -1, DriverID = -1, LocalDrivingLicenseApplicationID = -1, Gender = 0;
			short IssueReason = 0;
			string NationalNo = "", FullName = "", ImagePath = "", LicenseClassName = "", Notes = "";
			DateTime DateOfBirth = DateTime.MinValue, IssueDate = DateTime.MinValue, ExpirationDate = DateTime.MinValue;
			bool IsActive = false;
			decimal PaidFees = 0;

			bool isFound = clsLicensesData.GetFullLicenseInfoByLocalLicenseID(
				LicenseID,
				out PersonID, out NationalNo, out FullName, out ImagePath, out DateOfBirth, out Gender,
				out DriverID, out LocalDrivingLicenseApplicationID, out IssueDate, out ExpirationDate, out IsActive, out PaidFees,
				out LicenseClassName, out IssueReason, out Notes);

			if (isFound)
			{
				return new clsLicenseInfo(
					PersonID, NationalNo, FullName, ImagePath, DateOfBirth, Gender,
					DriverID, LicenseID, IssueDate, ExpirationDate, IsActive, PaidFees,
					LicenseClassName, IssueReason, Notes);
			}
			else
			{
				return null;
			}
		}
	}
}