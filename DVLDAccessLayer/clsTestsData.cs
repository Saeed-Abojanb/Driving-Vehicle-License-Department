using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLDDataAccessLayer
{
	public class clsTestsData
	{
		public static bool GetTestInfoByID(int TestID, ref int TestAppointmentID, ref bool TestResult,
			ref string Notes, ref int CreatedByUserID)
		{
			bool isFound = false;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"SElect * From Tests Where TestID=@TestID";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@TestID", TestID);

			try
			{
				connection.Open();

				SqlDataReader reader = command.ExecuteReader();

				if (reader.Read())
				{
					isFound = true;
					TestAppointmentID = (int)reader["TestAppointmentID"];
					TestResult = (bool)reader["TestResult"];
					if (reader["Notes"] != DBNull.Value)
						Notes = (string)reader["Notes"];
					else
						Notes = string.Empty;
					CreatedByUserID = (int)reader["CreatedByUserID"];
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

			return isFound;
		}

		public static bool GetTestInfoByAppointmentID(int TestAppointmentID, ref int TestID, ref bool TestResult,
			ref string Notes, ref int CreatedByUserID)
		{
			bool isFound = false;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"SElect * From Tests Where TestAppointmentID=@TestAppointmentID";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);

			try
			{
				connection.Open();

				SqlDataReader reader = command.ExecuteReader();

				if (reader.Read())
				{
					isFound = true;
					TestID = (int)reader["TestID"];
					TestResult = (bool)reader["TestResult"];
					if (reader["Notes"] != DBNull.Value)
						Notes = (string)reader["Notes"];
					else
						Notes = string.Empty;
					CreatedByUserID = (int)reader["CreatedByUserID"];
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

			return isFound;
		}

		public static int AddNewTest(int TestAppointmentID, bool TestResult, string Notes, int CreatedByUserID)
		{
			int TestID = -1;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Insert Into Tests (TestAppointmentID,TestResult,Notes,CreatedByUserID)
							Values (@TestAppointmentID,@TestResult,@Notes,@CreatedByUserID);
							SELECT	SCOPE_IDENTITY();";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
			command.Parameters.AddWithValue("@TestResult", TestResult);
			if (!string.IsNullOrEmpty(Notes))
				command.Parameters.AddWithValue("@Notes", Notes);
			else
				command.Parameters.AddWithValue("@Notes", DBNull.Value);
			command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

			try
			{
				connection.Open();

				object result = command.ExecuteScalar();

				if (result != null && int.TryParse(result.ToString(), out int insertedID))
					TestID = insertedID;
			}
			catch (Exception ex)
			{
				throw new Exception("Error While Add Test", ex);
			}
			finally
			{
				connection.Close();
			}

			return TestID;
		}

		public static bool UpdateTest(int TestID, int TestAppointmentID, bool TestResult, string Notes, int CreatedByUserID)
		{
			int rowsAffected = 0;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Update Tests SET TestAppointmentID=@TestAppointmentID,TestResult=@TestResult,Notes=@Notes,
				CreatedByUserID=@CreatedByUserID Where TestID=@TestID";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@TestID", TestID);
			command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
			command.Parameters.AddWithValue("@TestResult", TestResult);
			if (!string.IsNullOrEmpty(Notes))
				command.Parameters.AddWithValue("@Notes", Notes);
			else
				command.Parameters.AddWithValue("@Notes", DBNull.Value);
			command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

			try
			{
				connection.Open();

				rowsAffected = command.ExecuteNonQuery();
			}
			catch (Exception ex)
			{
				throw new Exception("Error While Update Test", ex);
			}
			finally
			{
				connection.Close();
			}

			return (rowsAffected > 0);
		}

		public static bool UpdateTestResult(int TestID, bool TestResult, string Notes)
		{
			int rowsAffected = 0;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Update Tests SET TestResult=@TestResult,Notes=@Notes Where TestID=@TestID";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@TestID", TestID);
			command.Parameters.AddWithValue("@TestResult", TestResult);
			if (!string.IsNullOrEmpty(Notes))
				command.Parameters.AddWithValue("@Notes", Notes);
			else
				command.Parameters.AddWithValue("@Notes", DBNull.Value);

			try
			{
				connection.Open();

				rowsAffected = command.ExecuteNonQuery();
			}
			catch (Exception ex)
			{
				throw new Exception("Error While Update Result Test", ex);
			}
			finally
			{
				connection.Close();
			}

			return (rowsAffected > 0);
		}

		public static bool DeleteTest(int TestID)
		{
			int rowsAffected = 0;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Delete From Tests Where TestID=@TestID";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@TestID", TestID);

			try
			{
				connection.Open();

				rowsAffected = command.ExecuteNonQuery();
			}
			catch (Exception ex)
			{
				throw new Exception("Error While Delet Test", ex);
			}
			finally
			{
				connection.Close();
			}

			return (rowsAffected > 0);
		}

		public static DataTable GetTestData()
		{
			DataTable dt = new DataTable();

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Select * From Tests";

			SqlCommand command = new SqlCommand(query, connection);

			try
			{
				connection.Open();

				SqlDataReader reader = command.ExecuteReader();

				if (reader.HasRows)
					dt.Load(reader);
			}
			catch (Exception ex)
			{
				throw new Exception("Error While GetTestData", ex);
			}
			finally
			{
				connection.Close();
			}

			return dt;
		}
	}
}