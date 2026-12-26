using DVLDDataAccessLayer;
using System.Data;

namespace DVLDBusinessLogicLayer
{
	public class clsTest
	{
		private enum enMode
		{ AddNew = 0, Update = 1 }

		private enMode Mode = enMode.AddNew;

		public int TestID { get; set; }
		public int TestAppointmentID { get; set; }
		public bool TestResult { get; set; }
		public string Notes { get; set; }
		public int CreatedByUsreID { get; set; }

		public clsTest()
		{
			this.TestID = -1;
			this.TestAppointmentID = -1;
			this.TestResult = false;
			this.Notes = "";
			this.CreatedByUsreID = -1;
			Mode = enMode.AddNew;
		}

		private clsTest(int testID, int testAppointmentID, bool testResult, string notes, int createdByUsreID)
		{
			this.TestID = testID;
			this.TestAppointmentID = testAppointmentID;
			this.TestResult = testResult;
			this.Notes = notes;
			this.CreatedByUsreID = createdByUsreID;
			Mode = enMode.Update;
		}

		public static clsTest Find(int TestID)
		{
			int TestAppointment = -1, CreatedByUserID = -1;
			bool TestResult = false;
			string Notes = "";

			if (clsTestsData.GetTestInfoByID(TestID, ref TestAppointment, ref TestResult, ref Notes, ref CreatedByUserID))
				return new clsTest(TestID, TestAppointment, TestResult, Notes, CreatedByUserID);
			else
				return null;
		}

		public static clsTest FindByTestAppointment(int TestAppointment)
		{
			int TestID = -1, CreatedByUserID = -1;
			bool TestResult = false;
			string Notes = "";

			if (clsTestsData.GetTestInfoByAppointmentID(TestAppointment, ref TestID, ref TestResult, ref Notes, ref CreatedByUserID))
				return new clsTest(TestID, TestAppointment, TestResult, Notes, CreatedByUserID);
			else
				return null;
		}

		private bool _AddNewTest()
		{
			this.TestID = clsTestsData.AddNewTest(this.TestAppointmentID, this.TestResult, this.Notes, this.CreatedByUsreID);

			return (this.TestID != -1);
		}

		private bool _UpdateTest()
		{
			return clsTestsData.UpdateTest(this.TestID, this.TestAppointmentID, this.TestResult, this.Notes, this.CreatedByUsreID);
		}

		public bool UpdateTestResult()
		{
			return clsTestsData.UpdateTestResult(this.TestID, this.TestResult, this.Notes);
		}

		public bool Save()
		{
			switch (Mode)
			{
				case enMode.AddNew:
					if (_AddNewTest())
					{
						Mode = enMode.Update;
						return true;
					}
					else
						return false;

				case enMode.Update:
					return _UpdateTest();
			}

			return false;
		}

		public static bool DeleteTest(int TestID)
		{
			return clsTestsData.DeleteTest(TestID);
		}

		public static DataTable GetTestData()
		{
			return clsTestsData.GetTestData();
		}
	}
}