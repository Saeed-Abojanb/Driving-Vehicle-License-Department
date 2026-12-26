using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLDDataAccessLayer
{
	public class clsLocalDrivingLicenseData
	{
		public static bool GetLocalDrivingLicenseDataByID(int LocalDrivingLicenseApplicationID,
			ref int ApplicationID, ref int LicenseClassID)
		{
			bool isfound = false;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Select * From LocalDrivingLicenseApplications
								Where LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

			try
			{
				connection.Open();

				SqlDataReader reader = command.ExecuteReader();

				if (reader.Read())
				{
					isfound = true;
					ApplicationID = (int)reader["ApplicationID"];
					LicenseClassID = (int)reader["LicenseClassID"];
				}

				reader.Close();
			}
			catch (Exception)
			{
				throw;
			}
			finally
			{
				connection.Close();
			}

			return isfound;
		}

		public static bool GetLocalDrivingLicenseInfoByIDFromView(int LocalDrivingLicenseApplicationID,
			ref string ClassName, ref string NationalNo, ref string FullName,
			ref DateTime ApplicationDate, ref int PassedTestCount, ref string Status)
		{
			bool isFound = false;

			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = "SELECT * FROM LocalDrivingLicenseApplications_View WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID";

				using (SqlCommand command = new SqlCommand(query, connection))
				{
					command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

					try
					{
						connection.Open();
						using (SqlDataReader reader = command.ExecuteReader())
						{
							if (reader.Read())
							{
								isFound = true;
								ClassName = (string)reader["ClassName"];
								NationalNo = (string)reader["NationalNo"];
								FullName = (string)reader["FullName"];
								ApplicationDate = (DateTime)reader["ApplicationDate"];
								PassedTestCount = (int)reader["PassedTestCount"];
								Status = (string)reader["Status"];
							}
						}
					}
					catch (Exception ex)
					{
						isFound = false;
					}
				}
			}
			return isFound;
		}

		public static int AddNewLocalDrivingLicenseApplication(int ApplicationID, int LicenseClassID)
		{
			int LocalDrigingLicenseApplicationID = -1;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Insert Into LocalDrivingLicenseApplications
					(ApplicationID,LicenseClassID) Values (@ApplicationID,@LicenseClassID);
						select SCOPE_IDENTITY();";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
			command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

			try
			{
				connection.Open();

				object result = command.ExecuteScalar();

				if (result != null && int.TryParse(result.ToString(), out int insertedID))
				{
					LocalDrigingLicenseApplicationID = insertedID;
				}
			}
			catch (Exception)
			{
				throw;
			}
			finally
			{
				connection.Close();
			}

			return LocalDrigingLicenseApplicationID;
		}

		public static bool DeleteLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID)
		{
			int rowsAffecte = 0;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Delete From LocalDrivingLicenseApplications
					Where LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

			try
			{
				connection.Open();
				rowsAffecte = command.ExecuteNonQuery();
			}
			catch (Exception)
			{
				throw;
			}
			finally
			{
				connection.Close();
			}

			return (rowsAffecte > 0);
		}

		public static DataTable GetAllManageLocalDrivingLicenseApplication()
		{
			DataTable dt = new DataTable();

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"SELECT LocalDrivingLicenseApplicationID, ClassName, NationalNo, FullName, ApplicationDate, PassedTestCount, Status
                            FROM LocalDrivingLicenseApplications_View";

			SqlCommand command = new SqlCommand(query, connection);

			try
			{
				connection.Open();

				SqlDataReader reader = command.ExecuteReader();

				if (reader.HasRows)
					dt.Load(reader);

				reader.Close();
			}
			catch (Exception)
			{
				throw;
			}
			finally
			{
				connection.Close();
			}

			return dt;
		}

		public static DataTable GetFilterManageLocalDrivingLicenseApplication(string ColumnName, string StartWith)
		{
			DataTable dt = new DataTable();

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = $@"SELECT LocalDrivingLicenseApplicationID, ClassName, NationalNo, FullName, ApplicationDate, PassedTestCount, Status
                            FROM LocalDrivingLicenseApplications_View
                             Where {ColumnName} LIKE @StartWith + '%'";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@StartWith", StartWith);

			try
			{
				connection.Open();

				SqlDataReader reader = command.ExecuteReader();

				if (reader.HasRows)
					dt.Load(reader);

				reader.Close();
			}
			catch (Exception)
			{
				throw;
			}
			finally
			{
				connection.Close();
			}

			return dt;
		}

		public static bool IsLocalDrivingLicenseApplicationExist(string NationalNo, string ClassName)
		{
			bool isFound = false;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"select 1 from LocalDrivingLicenseApplications_View Where
                    NationalNo=@NationalNo AND ClassName=@ClassName AND Status = @Status";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@NationalNo", NationalNo);
			command.Parameters.AddWithValue("@ClassName", ClassName);
			command.Parameters.AddWithValue("@Status", "New");

			try
			{
				connection.Open();

				object result = command.ExecuteScalar();

				if (result != null)
					isFound = true;
			}
			catch (Exception)
			{
				isFound = false;
				throw;
			}
			finally
			{
				connection.Close();
			}

			return isFound;
		}
	}
}