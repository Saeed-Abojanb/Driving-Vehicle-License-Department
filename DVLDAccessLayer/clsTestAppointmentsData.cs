using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLDDataAccessLayer
{
	public class clsTestAppointmentsData
	{
		public static bool GetTestAppointmentInfoByID(int TestAppointmentID, ref int TestTypeID,
			ref int LocalDrivingLicenseApplicationID, ref DateTime AppointmentDate, ref decimal PaidFees,
			ref int CreatedByUserID, ref bool isLocked)
		{
			bool isFound = false;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Select * From TestAppointments Where TestAppointmentID=@TestAppointmentID";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);

			try
			{
				connection.Open();

				SqlDataReader reader = command.ExecuteReader();

				if (reader.Read())
				{
					isFound = true;
					TestTypeID = (int)reader["TestTypeID"];
					LocalDrivingLicenseApplicationID = (int)reader["LocalDrivingLicenseApplicationID"];
					AppointmentDate = (DateTime)reader["AppointmentDate"];
					PaidFees = (decimal)reader["PaidFees"];
					CreatedByUserID = (int)reader["CreatedByUserID"];
					isLocked = (bool)reader["isLocked"];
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

		public static int AddNewTestAppointment(int TestTypeID,
			 int LocalDrivingLicenseApplicationID, DateTime AppointmentDate, decimal PaidFees,
			 int CreatedByUserID, bool isLocked)
		{
			int TestAppointmentID = -1;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Insert Into TestAppointments (TestTypeID,LocalDrivingLicenseApplicationID,
							AppointmentDate,PaidFees,CreatedByUserID,isLocked)
						Values (@TestTypeID,@LocalDrivingLicenseApplicationID,@AppointmentDate,@PaidFees,
						@CreatedByUserID,@isLocked);
						SELECT SCOPE_IDENTITY();";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
			command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
			command.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
			command.Parameters.AddWithValue("@PaidFees", PaidFees);
			command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
			command.Parameters.AddWithValue("@isLocked", isLocked);

			try
			{
				connection.Open();

				object result = command.ExecuteScalar();

				if (result != null && int.TryParse(result.ToString(), out int insertedID))
					TestAppointmentID = insertedID;
			}
			catch (Exception)
			{
				throw;
			}
			finally
			{
				connection.Close();
			}

			return TestAppointmentID;
		}

		public static bool UpdateTestAppointment(int TestAppointmentID, int TestTypeID,
			 int LocalDrivingLicenseApplicationID, DateTime AppointmentDate, decimal PaidFees,
			 int CreatedByUserID, bool isLocked)
		{
			int rowsAffected = 0;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Update TestAppointments SET TestTypeID=@TestTypeID,LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID,
			AppointmentDate=@AppointmentDate,PaidFees=@PaidFees,CreatedByUserID=@CreatedByUserID,isLocked=@isLocked
							Where TestAppointmentID=@TestAppointmentID";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
			command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
			command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
			command.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
			command.Parameters.AddWithValue("@PaidFees", PaidFees);
			command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
			command.Parameters.AddWithValue("@isLocked", isLocked);

			try
			{
				connection.Open();

				rowsAffected = command.ExecuteNonQuery();
			}
			catch (Exception)
			{
				throw;
			}
			finally
			{
				connection.Close();
			}

			return (rowsAffected > 0);
		}

		public static bool UpdateTestAppointmentLock(int TestAppointmentID, bool isLocked)
		{
			int rowsAffected = 0;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Update TestAppointments SET isLocked=@isLocked
							Where TestAppointmentID=@TestAppointmentID";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
			command.Parameters.AddWithValue("@isLocked", isLocked);

			try
			{
				connection.Open();

				rowsAffected = command.ExecuteNonQuery();
			}
			catch (Exception)
			{
				throw;
			}
			finally
			{
				connection.Close();
			}

			return (rowsAffected > 0);
		}

		public static bool DeleteTestAppointment(int TestAppointmentID)
		{
			int rowsAffected = 0;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Delete From TestAppointments Where TestAppointmentID=@TestAppointmentID";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);

			try
			{
				connection.Open();

				rowsAffected = command.ExecuteNonQuery();
			}
			catch (Exception)
			{
				throw;
			}
			finally
			{
				connection.Close();
			}

			return (rowsAffected > 0);
		}

		public static DataTable GetTestAppointmentData()
		{
			DataTable dt = new DataTable();

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Select * From TestAppointments";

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

		public static bool CanNotAddNewTestAppointment(int TestTypeID, int LocalDrivingLicenseApplicationID, bool isLocked)
		{
			bool isFound = false;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Select 1 From TestAppointments Where TestTypeID=@TestTypeID AND
			LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID AND isLocked=@isLocked";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
			command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
			command.Parameters.AddWithValue("@isLocked", isLocked);

			try
			{
				connection.Open();

				object result = command.ExecuteScalar();

				if (result != null)
					isFound = true;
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

		public static int GetTestAppointmentCount(int TestTypeID, int LocalDrivingLicenseApplicationID)
		{
			int Count = 0;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"select COUNT(*) From TestAppointments
					Where TestTypeID=@TestTypeID AND LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID;";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
			command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

			try
			{
				connection.Open();
				object result = command.ExecuteScalar();

				if (result != null && int.TryParse(result.ToString(), out int C))
					Count = C;
			}
			catch (Exception ex)
			{
				throw new Exception("Error While Get Count", ex);
			}
			finally
			{
				connection.Close();
			}

			return Count;
		}

		public static DataTable GetTestAppointmentDataBytype(int TestTypeID, int LocalDrivingLicenseApplicationID)
		{
			DataTable dt = new DataTable();

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"select * From TestAppointments
					Where TestTypeID=@TestTypeID AND LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID;";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
			command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

			try
			{
				connection.Open();

				SqlDataReader reader = command.ExecuteReader();

				if (reader.HasRows)
					dt.Load(reader);

				reader.Close();
			}
			catch (Exception ex)
			{
				throw new Exception("Error While Get Data", ex);
			}
			finally
			{
				connection.Close();
			}

			return dt;
		}
	}
}