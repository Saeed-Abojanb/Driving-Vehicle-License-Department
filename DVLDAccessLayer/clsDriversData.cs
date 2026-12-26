using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace DVLDDataAccessLayer
{
	public class clsDriversData
	{
		public static bool GetDriverInfoByID(int DriverID, ref int PersonID, ref int CreatedByUserID
			, ref DateTime CreatedDate)
		{
			bool isFound = false;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Select * From Drivers Where DriverID=@DriverID";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@DriverID", DriverID);

			try
			{
				connection.Open();

				SqlDataReader reader = command.ExecuteReader();

				if (reader.Read())
				{
					isFound = true;
					PersonID = (int)reader["PersonID"];
					CreatedByUserID = (int)reader["CreatedByUserID"];
					CreatedDate = (DateTime)reader["CreatedDate"];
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

		public static bool GetDriverInfoByPersonID(int PersonID, ref int DriverID, ref int CreatedByUserID
		, ref DateTime CreatedDate)
		{
			bool isFound = false;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Select * From Drivers Where PersonID=@PersonID";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@PersonID", PersonID);

			try
			{
				connection.Open();

				SqlDataReader reader = command.ExecuteReader();

				if (reader.Read())
				{
					isFound = true;
					DriverID = (int)reader["DriverID"];
					CreatedByUserID = (int)reader["CreatedByUserID"];
					CreatedDate = (DateTime)reader["CreatedDate"];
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

		public static int AddNewDriver(int PersonID, int CreatedByUserID, DateTime CreatedDate)
		{
			int DriverID = -1;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Insert Into Drivers (PersonID,CreatedByUserID,CreatedDate)
				Values (@PersonID,@CreatedByUserID,@CreatedDate);
					select SCOPE_IDENTITY();";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@PersonID", PersonID);
			command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
			command.Parameters.AddWithValue("@CreatedDate", CreatedDate);

			try
			{
				connection.Open();

				object result = command.ExecuteScalar();

				if (result != null && int.TryParse(result.ToString(), out int insertedID))
					DriverID = insertedID;
			}
			catch (Exception)
			{
				throw;
			}
			finally
			{
				connection.Close();
			}

			return DriverID;
		}

		public static bool UpdateDriver(int DriverID, int PersonID, int CreatedByUserID, DateTime CreatedDate)
		{
			int rowsAffected = 0;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Update Drivers set PersonID=@PersonID,CreatedByUserID=@CreatedByUserID,
					CreatedDate=@CreatedDate Where DriverID=@DriverID";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@DriverID", DriverID);
			command.Parameters.AddWithValue("@PersonID", PersonID);
			command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
			command.Parameters.AddWithValue("@CreatedDate", CreatedDate);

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

		public static bool DeleteDriver(int DriverID)
		{
			int rowsAffected = 0;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Delete From Drivers Where DriverID=@DriverID";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@DriverID", DriverID);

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

		public static DataTable GetAllDrivers()
		{
			DataTable dt = new DataTable();

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Select * From Drivers";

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

		public static DataTable GetAllDriversData()
		{
			DataTable dt = new DataTable();

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Select * From Drivers_View";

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

		public static DataTable GetFilterDriversData(string ColumnName, string StartWith)
		{
			DataTable dt = new DataTable();

			var allowedColumns = new HashSet<string>
	{
		"DriverID",
		"PersonID",
		"FullName",
		"NationalNo",
	};

			if (!allowedColumns.Contains(ColumnName))
				throw new ArgumentException("Invalid column name.");

			string query = $@"SELECT * FROM Drivers_View WHERE {ColumnName} LIKE @StartWith + '%'";

			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			using (SqlCommand command = new SqlCommand(query, connection))
			{
				command.Parameters.AddWithValue("@StartWith", StartWith);

				try
				{
					connection.Open();
					using (SqlDataReader reader = command.ExecuteReader())
					{
						dt.Load(reader);
					}
				}
				catch (Exception ex)
				{
					throw new ApplicationException("Error filtering driver data.", ex);
				}
			}

			return dt;
		}

		public static bool IsDriverExist(int DriverID)
		{
			bool isFound = false;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Select 1 From Drivers Where DriverID=@DriverID";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@DriverID", DriverID);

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

		public static bool IsDriverExistByPersonID(int PersonID)
		{
			bool isFound = false;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Select 1 From Drivers Where PersonID=@PersonID";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@PersonID", PersonID);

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
	}
}