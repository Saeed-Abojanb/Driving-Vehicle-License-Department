using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLDDataAccessLayer
{
	public class clsPeopleData
	{
		public static bool GetPersonInfoByPersonID(int PersonID, ref string NationalNo, ref string FirstName, ref string SecondName,
			ref string ThirdName, ref string LastName, ref DateTime DateOfBirth, ref short Gendor, ref string Address,
			ref string Phone, ref string Email, ref int NationalityCountryID, ref string ImagePath)
		{
			bool isFound = false;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Select * From People Where PersonID=@PersonID";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@PersonID", PersonID);

			try
			{
				connection.Open();
				SqlDataReader reader = command.ExecuteReader();
				if (reader.Read())
				{
					isFound = true;
					NationalNo = (string)reader["NationalNo"];
					FirstName = (string)reader["FirstName"];
					SecondName = (string)reader["SecondName"];
					if (reader["ThirdName"] != DBNull.Value)
						ThirdName = (string)reader["ThirdName"];
					else
						ThirdName = "";
					LastName = (string)reader["LastName"];
					DateOfBirth = (DateTime)reader["DateOfBirth"];
					Gendor = Convert.ToInt16(reader["Gendor"]);
					Address = (string)reader["Address"];
					Phone = (string)reader["Phone"];
					if (reader["Email"] != DBNull.Value)
						Email = (string)reader["Email"];
					else
						Email = "";
					NationalityCountryID = (int)reader["NationalityCountryID"];
					if (reader["ImagePath"] != DBNull.Value)
						ImagePath = (string)reader["ImagePath"];
				}
				reader.Close();
			}
			catch (Exception)
			{
				isFound = false;
			}
			finally
			{
				connection.Close();
			}

			return isFound;
		}

		public static bool GetPersonInfoByNationalNo(string NationalNo, ref int PersonID, ref string FirstName, ref string SecondName,
			ref string ThirdName, ref string LastName, ref DateTime DateOfBirth, ref short Gendor, ref string Address,
			ref string Phone, ref string Email, ref int NationalityCountryID, ref string ImagePath)
		{
			bool isFound = false;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Select * From People Where NationalNo=@NationalNo";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@NationalNo", NationalNo);

			try
			{
				connection.Open();
				SqlDataReader reader = command.ExecuteReader();
				if (reader.Read())
				{
					isFound = true;
					PersonID = (int)reader["PersonID"];
					FirstName = (string)reader["FirstName"];
					SecondName = (string)reader["SecondName"];
					if (reader["ThirdName"] != DBNull.Value)
						ThirdName = (string)reader["ThirdName"];
					else
						ThirdName = "";
					LastName = (string)reader["LastName"];
					DateOfBirth = (DateTime)reader["DateOfBirth"];
					Gendor = Convert.ToInt16(reader["Gendor"]);
					Address = (string)reader["Address"];
					Phone = (string)reader["Phone"];
					if (reader["Email"] != DBNull.Value)
						Email = (string)reader["Email"];
					else
						Email = "";
					NationalityCountryID = (int)reader["NationalityCountryID"];
					if (reader["ImagePath"] != DBNull.Value)
						ImagePath = (string)reader["ImagePath"];
				}
				reader.Close();
			}
			catch (Exception)
			{
				isFound = false;
			}
			finally
			{
				connection.Close();
			}

			return isFound;
		}

		public static int AddNewPerson(string NationalNo, string FirstName, string SecondName, string ThirdName, string LastName
			, DateTime DateOfBirth, short Gendor, string Address, string Phone, string Email,
			int NationalityCountryID, string ImagePath)
		{
			int PersonID = -1;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Insert Into People (NationalNo,FirstName,SecondName,ThirdName,LastName,DateOfBirth,
                            Gendor,Address,Phone,Email,NationalityCountryID,ImagePath)
                        Values(@NationalNo,@FirstName,@SecondName,@ThirdName,@LastName,@DateOfBirth,@Gendor,
                        @Address,@Phone,@Email,@NationalityCountryID,@ImagePath);
                                SELECT SCOPE_IDENTITY();";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@NationalNo", NationalNo);
			command.Parameters.AddWithValue("@FirstName", FirstName);
			command.Parameters.AddWithValue("@SecondName", SecondName);
			if (!string.IsNullOrEmpty(ThirdName))
				command.Parameters.AddWithValue("@ThirdName", ThirdName);
			else
				command.Parameters.AddWithValue("@ThirdName", DBNull.Value);
			command.Parameters.AddWithValue("@LastName", LastName);
			command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
			command.Parameters.AddWithValue("@Gendor", Gendor);
			command.Parameters.AddWithValue("@Address", Address);
			command.Parameters.AddWithValue("@Phone", Phone);
			if (!string.IsNullOrEmpty(Email))
				command.Parameters.AddWithValue("@Email", Email);
			else
				command.Parameters.AddWithValue("@Email", DBNull.Value);
			command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);
			if (!string.IsNullOrEmpty(ImagePath))
				command.Parameters.AddWithValue("@ImagePath", ImagePath);
			else
				command.Parameters.AddWithValue("@ImagePath", DBNull.Value);

			try
			{
				connection.Open();
				object result = command.ExecuteScalar();
				if (result != null && int.TryParse(result.ToString(), out int insertedID))
				{
					PersonID = insertedID;
				}
			}
			catch (Exception)
			{
				PersonID = -1;
			}
			finally
			{
				connection.Close();
			}

			return PersonID;
		}

		public static bool UpdatePerson(int PersonID, string NationalNo, string FirstName, string SecondName, string ThirdName, string LastName
			, DateTime DateOfBirth, short Gendor, string Address, string Phone, string Email,
			int NationalityCountryID, string ImagePath)
		{
			int rowsAffected = 0;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Update People set
                            NationalNo=@NationalNo,FirstName=@FirstName,SecondName=@SecondName,ThirdName=@ThirdName,
                            LastName=@LastName,DateOfBirth=@DateOfBirth,Gendor=@Gendor,Address=@Address,Phone=@Phone,
                            Email=@Email,NationalityCountryID=@NationalityCountryID,ImagePath=@ImagePath
                                    Where PersonID=@PersonID";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@PersonID", PersonID);
			command.Parameters.AddWithValue("@NationalNo", NationalNo);
			command.Parameters.AddWithValue("@FirstName", FirstName);
			command.Parameters.AddWithValue("@SecondName", SecondName);
			if (!string.IsNullOrEmpty(ThirdName))
				command.Parameters.AddWithValue("@ThirdName", ThirdName);
			else
				command.Parameters.AddWithValue("@ThirdName", DBNull.Value);
			command.Parameters.AddWithValue("@LastName", LastName);
			command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
			command.Parameters.AddWithValue("@Gendor", Gendor);
			command.Parameters.AddWithValue("@Address", Address);
			command.Parameters.AddWithValue("@Phone", Phone);
			if (!string.IsNullOrEmpty(Email))
				command.Parameters.AddWithValue("@Email", Email);
			else
				command.Parameters.AddWithValue("@Email", DBNull.Value);
			command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);
			if (!string.IsNullOrEmpty(ImagePath))
				command.Parameters.AddWithValue("@ImagePath", ImagePath);
			else
				command.Parameters.AddWithValue("@ImagePath", DBNull.Value);

			try
			{
				connection.Open();
				rowsAffected = command.ExecuteNonQuery();
			}
			catch (Exception)
			{
				return false;
			}
			finally
			{
				connection.Close();
			}

			return (rowsAffected > 0);
		}

		public static bool DeletePerson(int PersonID)
		{
			int rowsAffected = 0;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Delete From People Where PersonID = @PersonID";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@PersonID", PersonID);

			try
			{
				connection.Open();
				rowsAffected = command.ExecuteNonQuery();
			}
			catch (Exception)
			{
				return false;
			}
			finally
			{
				connection.Close();
			}

			return (rowsAffected > 0);
		}

		public static DataTable GetAllPeople()
		{
			DataTable dt = new DataTable();
			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Select * From People";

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

		public static bool IsPersonExist(int PersonID)
		{
			bool isFound = false;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Select 1 From People Where PersonID=@PersonID";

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
				isFound = false;
			}
			finally
			{
				connection.Close();
			}

			return isFound;
		}

		public static bool IsPersonExist(string NationalNo)
		{
			bool isFound = false;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Select 1 From People Where NationalNo=@NationalNo";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@NationalNo", NationalNo);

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
			}
			finally
			{
				connection.Close();
			}

			return isFound;
		}

		public static DataTable GetFilterPeople(string columnName, string startWith)
		{
			DataTable dt = new DataTable();

			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query;

				if (columnName == "DateOfBirth")
				{
					// تحويل التاريخ إلى نص بصيغة yyyy-MM-dd ثم فلترة
					query = @"SELECT * FROM People
                      WHERE CONVERT(varchar, DateOfBirth, 23) LIKE @StartWith + '%'";
				}
				else
				{
					query = $@"SELECT * FROM People
                       WHERE {columnName} LIKE @StartWith + '%'";
				}

				SqlCommand command = new SqlCommand(query, connection);
				command.Parameters.AddWithValue("@StartWith", startWith);

				try
				{
					connection.Open();
					SqlDataReader reader = command.ExecuteReader();
					if (reader.HasRows)
						dt.Load(reader);
					reader.Close();
				}
				catch
				{
					throw;
				}
			}

			return dt;
		}
	}
}