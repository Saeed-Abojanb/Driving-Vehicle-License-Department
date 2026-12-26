using DVLDDataAccessLayer;
using System.Data;

namespace DVLDBusinessLogicLayer
{
	public class clsTestTypes
	{
		public int TestTypeID { get; set; }
		public string TestTypeTitle { get; set; }
		public string TestTypeDescription { get; set; }
		public decimal TestTypeFees { get; set; }

		private clsTestTypes(int testTypeID, string testTypeTitle, string testTypeDescription, decimal testTypeFees)
		{
			this.TestTypeID = testTypeID;
			this.TestTypeTitle = testTypeTitle;
			this.TestTypeDescription = testTypeDescription;
			this.TestTypeFees = testTypeFees;
		}

		public static clsTestTypes LoadTestTypeInfo(int TestTypeID)
		{
			string TestTypeTitle = "", TestTypeDescription = "";
			decimal TestTypeFees = 0;

			if (clsTestTypesData.GetTestTypeInfoByID(TestTypeID, ref TestTypeTitle, ref TestTypeDescription, ref TestTypeFees))
				return new clsTestTypes(TestTypeID, TestTypeTitle, TestTypeDescription, TestTypeFees);
			else
				return null;
		}

		public bool UpdateTestType()
		{
			return clsTestTypesData.UpdateTestType(this.TestTypeID, this.TestTypeTitle,
				this.TestTypeDescription, this.TestTypeFees);
		}

		public static DataTable GetTestTypes()
		{
			return clsTestTypesData.GetTestTypes();
		}
	}
}