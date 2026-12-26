using DVLDDataAccessLayer;
using System;
using System.Data;

namespace DVLDBusinessLogicLayer
{
	public class clsTestAppointment
	{
		public enum enMode
		{ AddNew = 0, Update = 1 }

		public enMode Mode = enMode.AddNew;

		public int TestAppointmentID { get; set; }
		public int TestTypeID { get; set; }
		public int LocalDrivingLicenseApplicationID { get; set; }
		public DateTime AppointmentDate { get; set; }
		public decimal PaidFees { get; set; }
		public int CreatedByUserID { get; set; }
		public bool isLocked { get; set; }

		public clsTestAppointment()
		{
			this.TestAppointmentID = -1;
			this.TestTypeID = -1;
			this.LocalDrivingLicenseApplicationID = -1;
			this.AppointmentDate = DateTime.Now;
			this.PaidFees = 0;
			this.CreatedByUserID = -1;
			this.isLocked = false;
			Mode = enMode.AddNew;
		}

		private clsTestAppointment(int testAppointmentID, int testTypeID, int localDrivingLicenseApplicationID, DateTime appointmentDate, decimal paidFees, int createdByUserID, bool isLocked)
		{
			this.TestAppointmentID = testAppointmentID;
			this.TestTypeID = testTypeID;
			this.LocalDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
			this.AppointmentDate = appointmentDate;
			this.PaidFees = paidFees;
			this.CreatedByUserID = createdByUserID;
			this.isLocked = isLocked;
			Mode = enMode.Update;
		}

		public static clsTestAppointment Find(int TestAppointmentID)
		{
			int TestTypeID = -1, LocalDrivingLicenseApplicationID = -1, CreatedByUserID = -1;
			DateTime AppointmentDate = DateTime.Now;
			decimal PaidFees = 0;
			bool isLocked = false;

			if (clsTestAppointmentsData.GetTestAppointmentInfoByID(TestAppointmentID, ref TestTypeID,
				ref LocalDrivingLicenseApplicationID, ref AppointmentDate, ref PaidFees, ref CreatedByUserID, ref isLocked))
				return new clsTestAppointment(TestAppointmentID, TestTypeID, LocalDrivingLicenseApplicationID,
					AppointmentDate, PaidFees, CreatedByUserID, isLocked);
			else
				return null;
		}

		private bool _AddNewTestAppointment()
		{
			this.TestAppointmentID = clsTestAppointmentsData.AddNewTestAppointment(this.TestTypeID, this.LocalDrivingLicenseApplicationID,
				this.AppointmentDate, this.PaidFees, this.CreatedByUserID, this.isLocked);

			return (this.TestAppointmentID != -1);
		}

		private bool _UpdateTestAppointment()
		{
			return clsTestAppointmentsData.UpdateTestAppointment(this.TestAppointmentID, this.TestTypeID, this.LocalDrivingLicenseApplicationID,
				this.AppointmentDate, this.PaidFees, this.CreatedByUserID, this.isLocked);
		}

		public static bool UpdateTestAppointmentLock(int TestAppointmentID, bool isLocked)
		{
			return clsTestAppointmentsData.UpdateTestAppointmentLock(TestAppointmentID, isLocked);
		}

		public bool Save()
		{
			switch (Mode)
			{
				case enMode.AddNew:
					if (_AddNewTestAppointment())
					{
						Mode = enMode.Update;
						return true;
					}
					else
						return false;

				case enMode.Update:
					return _UpdateTestAppointment();
			}

			return false;
		}

		public static bool DeleteTestAppointment(int TestAppointmentID)
		{
			return clsTestAppointmentsData.DeleteTestAppointment(TestAppointmentID);
		}

		public static DataTable GetTestAppointmentData()
		{
			return clsTestAppointmentsData.GetTestAppointmentData();
		}

		public static bool CanNotAddNewTestAppointment(int TestTypeID, int LocalDrivingLicenseApplicationID, bool isLocked)
		{
			return clsTestAppointmentsData.CanNotAddNewTestAppointment(TestTypeID, LocalDrivingLicenseApplicationID, isLocked);
		}

		public static int GetTestAppointmentCount(int TestTypeID, int LocalDrivingLicenseApplicationID)
		{
			return clsTestAppointmentsData.GetTestAppointmentCount(TestTypeID, LocalDrivingLicenseApplicationID);
		}

		public static DataTable GetTestAppointmentDataBytype(int TestTypeID, int LocalDrivingLicenseApplicationID)
		{
			return clsTestAppointmentsData.GetTestAppointmentDataBytype(TestTypeID, LocalDrivingLicenseApplicationID);
		}
	}
}