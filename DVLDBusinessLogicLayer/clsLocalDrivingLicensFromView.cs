using DVLDDataAccessLayer;
using System;
using System.Data;

namespace DVLDBusinessLogicLayer
{
	public class clsLocalDrivingLicenseFromView
	{
		public int LocalDrivingLicenseApplicationID { get; private set; }
		public string ClassName { get; private set; }
		public string NationalNo { get; private set; }
		public string FullName { get; private set; }
		public DateTime ApplicationDate { get; private set; }
		public int PassedTestCount { get; private set; }
		public string Status { get; private set; }

		private clsLocalDrivingLicenseFromView(int localDrivingLicenseApplicationID, string className,
												  string nationalNo, string fullName, DateTime applicationDate,
												  int passedTestCount, string status)
		{
			this.LocalDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
			this.ClassName = className;
			this.NationalNo = nationalNo;
			this.FullName = fullName;
			this.ApplicationDate = applicationDate;
			this.PassedTestCount = passedTestCount;
			this.Status = status;
		}

		public static clsLocalDrivingLicenseFromView Find(int LocalDrivingLicenseApplicationID)
		{
			string ClassName = "", NationalNo = "", FullName = "", Status = "";
			DateTime ApplicationDate = DateTime.Now;
			int PassedTestCount = 0;

			bool isFound = clsLocalDrivingLicenseData.GetLocalDrivingLicenseInfoByIDFromView(
				LocalDrivingLicenseApplicationID, ref ClassName, ref NationalNo, ref FullName,
				ref ApplicationDate, ref PassedTestCount, ref Status);

			if (isFound)
			{
				return new clsLocalDrivingLicenseFromView(LocalDrivingLicenseApplicationID, ClassName,
					NationalNo, FullName, ApplicationDate, PassedTestCount, Status);
			}
			else
			{
				return null;
			}
		}

		public static DataTable GetAllLocalDrivingLicenseApplications()
		{
			return clsLocalDrivingLicenseData.GetAllManageLocalDrivingLicenseApplication();
		}

		public static DataTable GetFilterLocalDrivingLicenseApplications(string ColumnName, string StartWith)
		{
			return clsLocalDrivingLicenseData.GetFilterManageLocalDrivingLicenseApplication(ColumnName, StartWith);
		}
	}
}