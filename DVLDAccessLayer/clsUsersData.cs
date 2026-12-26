using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLDDataAccessLayer
{
	public class clsUsersData
	{
		public static bool GetUserInfoByID(int UserID, ref int PersonID, ref string UserName,
			ref string Password, ref bool IsActive)
		{
			bool isFound = false;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Select * From Users Where UserID=@UserID";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@UserID", UserID);

			try
			{
				connection.Open();
				SqlDataReader reader = command.ExecuteReader();
				if (reader.Read())
				{
					isFound = true;
					PersonID = (int)reader["PersonID"];
					UserName = (string)reader["UserName"];
					Password = (string)reader["Password"];
					IsActive = (bool)reader["IsActive"];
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

		public static bool GetUserInfoByUserName(string UserName, ref int UserID, ref int PersonID,
		   ref string Password, ref bool IsActive)
		{
			bool isFound = false;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Select * From Users Where UserName=@UserName";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@UserName", UserName);

			try
			{
				connection.Open();
				SqlDataReader reader = command.ExecuteReader();
				if (reader.Read())
				{
					isFound = true;
					UserID = (int)reader["UserID"];
					PersonID = (int)reader["PersonID"];
					Password = (string)reader["Password"];
					IsActive = (bool)reader["IsActive"];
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

		public static bool CheckLoginUser(string UserName, string Password, ref int UserID, ref int PersonID,
			ref bool IsActive)
		{
			bool isFound = false;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Select * From Users Where UserName=@UserName and Password=@Password";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@UserName", UserName);
			command.Parameters.AddWithValue("@Password", Password);

			try
			{
				connection.Open();
				SqlDataReader reader = command.ExecuteReader();
				if (reader.Read())
				{
					isFound = true;
					UserID = (int)reader["UserID"];
					PersonID = (int)reader["PersonID"];
					IsActive = (bool)reader["IsActive"];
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

			return (isFound && IsActive);
		}

		public static int AddNewUser(int PersonID, string UserName, string Password, bool IsActive)
		{
			int UserID = -1;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Insert Into Users (PersonID,UserName,Password,IsActive)
                             Values (@PersonID,@UserName,@Password,@IsActive);
                                        Select SCOPE_IDENTITY();";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@PersonID", PersonID);
			command.Parameters.AddWithValue("@UserName", UserName);
			command.Parameters.AddWithValue("@Password", Password);
			command.Parameters.AddWithValue("@IsActive", IsActive);

			try
			{
				connection.Open();
				object result = command.ExecuteScalar();
				if (result != null && int.TryParse(result.ToString(), out int insertedId))
				{
					UserID = insertedId;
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

			return UserID;
		}

		public static bool UpdateUser(int UserID, int PersonID, string UserName, string Password, bool IsActive)
		{
			int rowsAffected = 0;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Update Users Set PersonID=@PersonID,UserName=@UserName,Password=@Password,
                    IsActive=@IsActive Where UserID=@UserID";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@UserID", UserID);
			command.Parameters.AddWithValue("@PersonID", PersonID);
			command.Parameters.AddWithValue("@UserName", UserName);
			command.Parameters.AddWithValue("@Password", Password);
			command.Parameters.AddWithValue("@IsActive", IsActive);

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

		public static bool UpdatePassword(int UserID, string NewPassword)
		{
			int rowsAffected = 0;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Update Users set Password=@Password Where UserID=@UserID";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@UserID", UserID);
			command.Parameters.AddWithValue("@Password", NewPassword);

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

		public static bool DeleteUser(int UserID)
		{
			int rowsAffected = 0;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Delete From Users Where UserID=@UserID";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@UserID", UserID);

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

		public static bool IsUserExist(int UserID)
		{
			bool isFound = false;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Select 1 From Users Where UserID=@UserID";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@UserID", UserID);

			try
			{
				connection.Open();
				object result = command.ExecuteScalar();
				if (result != null)
				{
					isFound = true;
				}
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

		public static bool IsUserExist(string UserName)
		{
			bool isFound = false;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Select 1 From Users Where UserName=@UserName";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@UserName", UserName);

			try
			{
				connection.Open();
				object result = command.ExecuteScalar();
				if (result != null)
				{
					isFound = true;
				}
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

		public static bool IsPasswordCorrect(int UserID, string Password)
		{
			bool isFound = false;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Select 1 From Users Where UserID=@UserID And Password=@Password";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@UserID", UserID);
			command.Parameters.AddWithValue("@Password", Password);

			try
			{
				connection.Open();
				object result = command.ExecuteScalar();
				if (result != null)
				{
					isFound = true;
				}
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

		public static DataTable GetAllUsers()
		{
			DataTable dt = new DataTable();

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Select * From Users";

			SqlCommand command = new SqlCommand(query, connection);

			try
			{
				connection.Open();
				SqlDataReader reader = command.ExecuteReader();
				if (reader.HasRows)
				{
					dt.Load(reader);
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

			return dt;
		}

		public static DataTable GetFilterUsers(string CoulmnName, string StartWith)
		{
			DataTable dt = new DataTable();

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = $@"Select * From Users Where {CoulmnName} Like @StartWith + '%'";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@StartWith", StartWith);

			try
			{
				connection.Open();
				SqlDataReader reader = command.ExecuteReader();
				if (reader.HasRows)
				{
					dt.Load(reader);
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

			return dt;
		}

		public static DataTable GetAllUsersToShow()
		{
			DataTable dt = new DataTable();

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"SELECT        Users.UserID,Users.PersonID, People.FirstName+' '+ People.SecondName+' '+  ISNULL(People.ThirdName + ' ', '') +
    People.LastName AS FullName, Users.UserName, Users.IsActive
                            FROM            Users INNER JOIN
                         People ON Users.PersonID = People.PersonID";

			SqlCommand command = new SqlCommand(query, connection);

			try
			{
				connection.Open();
				SqlDataReader reader = command.ExecuteReader();
				if (reader.HasRows)
				{
					dt.Load(reader);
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

			return dt;
		}

		public static DataTable GetFilterUsersToShow(string columnName, string startWith)
		{
			DataTable dt = new DataTable();

			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = $@"
            SELECT
                Users.UserID,
                Users.PersonID,
                People.FirstName + ' ' + People.SecondName + ' ' +
                ISNULL(People.ThirdName + ' ', '') +
                People.LastName AS FullName,
                Users.UserName,
                Users.IsActive
            FROM
                Users
            INNER JOIN
                People ON Users.PersonID = People.PersonID
            WHERE ";

				if (columnName == "FullName")
				{
					query += @"
                (People.FirstName + ' ' + People.SecondName + ' ' +
                ISNULL(People.ThirdName + ' ', '') +
                People.LastName) LIKE @StartWith + '%'";
				}
				else
				{
					query += $"{columnName} LIKE @StartWith + '%'";
				}

				using (SqlCommand command = new SqlCommand(query, connection))
				{
					command.Parameters.AddWithValue("@StartWith", startWith);

					try
					{
						connection.Open();
						using (SqlDataReader reader = command.ExecuteReader())
						{
							if (reader.HasRows)
								dt.Load(reader);
						}
					}
					catch (Exception)
					{
						throw;
					}
				}
			}

			return dt;
		}
	}
}