using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLDDataAccessLayer
{
	public class clsTestTypesData
	{
		public static bool GetTestTypeInfoByID(int TestTypeID, ref string TestTypeTitle,
			ref string TestTypeDescription, ref decimal TestTypeFees)
		{
			bool isFound = false;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Select * From TestTypes Where TestTypeID=@TestTypeID";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

			try
			{
				connection.Open();
				SqlDataReader reader = command.ExecuteReader();
				if (reader.Read())
				{
					isFound = true;
					TestTypeTitle = (string)reader["TestTypeTitle"];
					TestTypeDescription = (string)reader["TestTypeDescription"];
					TestTypeFees = (decimal)reader["TestTypeFees"];
				}
				reader.Close();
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

		public static bool UpdateTestType(int TestTypeID, string TestTypeTitle,
			string TestTypeDescription, decimal TestTypeFees)
		{
			int rowsAffected = 0;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Update TestTypes set TestTypeTitle=@TestTypeTitle,
                       TestTypeDescription=@TestTypeDescription,TestTypeFees=@TestTypeFees
                            Where TestTypeID=@TestTypeID";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
			command.Parameters.AddWithValue("@TestTypeTitle", TestTypeTitle);
			command.Parameters.AddWithValue("@TestTypeDescription", TestTypeDescription);
			command.Parameters.AddWithValue("@TestTypeFees", TestTypeFees);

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

		public static DataTable GetTestTypes()
		{
			DataTable dt = new DataTable();

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"SELECT TestTypeID AS ID, TestTypeTitle AS Title, TestTypeDescription AS Description
                , TestTypeFees AS Fees
                        FROM TestTypes";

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
	}
}