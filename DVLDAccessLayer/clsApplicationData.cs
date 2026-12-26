using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLDDataAccessLayer
{
	public class clsApplicationData
	{
		public static bool GetApplicationInfoByID(int ApplicationID, ref int ApplicantPersonID,
			ref DateTime ApplicationDate, ref int ApplicationTypeID, ref short ApplicationStatus,
			ref DateTime LastStatusDate, ref decimal PaidFees, ref int CreatedByUserID)
		{
			bool isFound = false;

			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = @"SELECT ApplicantPersonID, ApplicationDate, ApplicationTypeID,
                                        ApplicationStatus, LastStatusDate, PaidFees, CreatedByUserID
                                 FROM Applications WHERE ApplicationID=@ApplicationID";

				using (SqlCommand command = new SqlCommand(query, connection))
				{
					command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
					try
					{
						connection.Open();
						using (SqlDataReader reader = command.ExecuteReader())
						{
							if (reader.Read())
							{
								isFound = true;
								ApplicantPersonID = (int)reader["ApplicantPersonID"];
								ApplicationDate = (DateTime)reader["ApplicationDate"];
								ApplicationTypeID = (int)reader["ApplicationTypeID"];
								ApplicationStatus = Convert.ToInt16(reader["ApplicationStatus"]);
								LastStatusDate = (DateTime)reader["LastStatusDate"];
								PaidFees = (decimal)reader["PaidFees"];
								CreatedByUserID = (int)reader["CreatedByUserID"];
							}
						}
					}
					catch (Exception ex)
					{
						isFound = false;
						throw;
					}
				}
			}
			return isFound;
		}

		public static int AddNewApplication(int ApplicantPersonID, DateTime ApplicationDate,
			int ApplicationTypeID, short ApplicationStatus, DateTime LastStatusDate,
			decimal PaidFees, int CreatedByUserID)
		{
			int ApplicationID = -1;
			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = @"INSERT INTO Applications (ApplicantPersonID, ApplicationDate, ApplicationTypeID,
                                                        ApplicationStatus, LastStatusDate, PaidFees, CreatedByUserID)
                                 VALUES (@ApplicantPersonID, @ApplicationDate, @ApplicationTypeID,
                                         @ApplicationStatus, @LastStatusDate, @PaidFees, @CreatedByUserID);
                                 SELECT SCOPE_IDENTITY();";

				using (SqlCommand command = new SqlCommand(query, connection))
				{
					command.Parameters.AddWithValue("@ApplicantPersonID", ApplicantPersonID);
					command.Parameters.AddWithValue("@ApplicationDate", ApplicationDate);
					command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
					command.Parameters.AddWithValue("@ApplicationStatus", ApplicationStatus);
					command.Parameters.AddWithValue("@LastStatusDate", LastStatusDate);
					command.Parameters.AddWithValue("@PaidFees", PaidFees);
					command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

					try
					{
						connection.Open();
						object result = command.ExecuteScalar();
						if (result != null && int.TryParse(result.ToString(), out int insertedID))
						{
							ApplicationID = insertedID;
						}
					}
					catch (Exception ex)
					{
						throw;
					}
				}
			}
			return ApplicationID;
		}

		public static bool UpdateApplication(int ApplicationID, int ApplicantPersonID, DateTime ApplicationDate,
			int ApplicationTypeID, short ApplicationStatus, DateTime LastStatusDate,
			decimal PaidFees, int CreatedByUserID)
		{
			int rowsAffected = 0;
			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = @"UPDATE Applications
                                 SET ApplicantPersonID=@ApplicantPersonID, ApplicationDate=@ApplicationDate,
                                     ApplicationTypeID=@ApplicationTypeID, ApplicationStatus=@ApplicationStatus,
                                     LastStatusDate=@LastStatusDate, PaidFees=@PaidFees, CreatedByUserID=@CreatedByUserID
                                 WHERE ApplicationID=@ApplicationID";

				using (SqlCommand command = new SqlCommand(query, connection))
				{
					command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
					command.Parameters.AddWithValue("@ApplicantPersonID", ApplicantPersonID);
					command.Parameters.AddWithValue("@ApplicationDate", ApplicationDate);
					command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
					command.Parameters.AddWithValue("@ApplicationStatus", ApplicationStatus);
					command.Parameters.AddWithValue("@LastStatusDate", LastStatusDate);
					command.Parameters.AddWithValue("@PaidFees", PaidFees);
					command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
					try
					{
						connection.Open();
						rowsAffected = command.ExecuteNonQuery();
					}
					catch (Exception ex)
					{
						throw;
					}
				}
			}
			return (rowsAffected > 0);
		}

		public static bool DoesPersonHaveOpenApplication(int PersonID, int ApplicationTypeID)
		{
			bool hasOpenApp = false;
			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = @"SELECT Found=1
                                 FROM Applications
                                 WHERE ApplicantPersonID = @ApplicantPersonID
                                   AND ApplicationTypeID = @ApplicationTypeID
                                   AND ApplicationStatus = 1";

				using (SqlCommand command = new SqlCommand(query, connection))
				{
					command.Parameters.AddWithValue("@ApplicantPersonID", PersonID);
					command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
					try
					{
						connection.Open();
						object result = command.ExecuteScalar();
						if (result != null)
						{
							hasOpenApp = true;
						}
					}
					catch (Exception ex)
					{
						hasOpenApp = false;
						throw;
					}
				}
			}
			return hasOpenApp;
		}

		public static bool UpdateStatus(int ApplicationID, short NewStatus)
		{
			int rowsAffected = 0;
			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = @"UPDATE Applications
                                 SET ApplicationStatus = @NewStatus,
                                     LastStatusDate = @LastStatusDate
                                 WHERE ApplicationID = @ApplicationID";

				using (SqlCommand command = new SqlCommand(query, connection))
				{
					command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
					command.Parameters.AddWithValue("@NewStatus", NewStatus);
					command.Parameters.AddWithValue("@LastStatusDate", DateTime.Now);
					try
					{
						connection.Open();
						rowsAffected = command.ExecuteNonQuery();
					}
					catch (Exception ex) { throw; }
				}
			}
			return (rowsAffected > 0);
		}

		public static bool DeleteApplication(int ApplicationID)
		{
			int rowsAffected = 0;
			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = @"DELETE From Applications WHERE ApplicationID=@ApplicationID";

				using (SqlCommand command = new SqlCommand(query, connection))
				{
					command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
					try
					{
						connection.Open();
						rowsAffected = command.ExecuteNonQuery();
					}
					catch (Exception ex)
					{
						throw;
					}
				}
			}
			return (rowsAffected > 0);
		}

		public static DataTable GetAllApplications()
		{
			DataTable dt = new DataTable();
			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = @"SELECT Applications.ApplicationID,
                                Applications.ApplicantPersonID,
                                People.FirstName + ' ' + People.LastName AS ApplicantFullName,
                                Applications.ApplicationDate,
                                ApplicationTypes.ApplicationTypeTitle,
	                            Applications.ApplicationStatus,
                                Applications.PaidFees
                         FROM Applications
                         INNER JOIN People ON Applications.ApplicantPersonID = People.PersonID
                         INNER JOIN ApplicationTypes ON Applications.ApplicationTypeID = ApplicationTypes.ApplicationTypeID
                         ORDER BY Applications.ApplicationDate DESC";

				using (SqlCommand command = new SqlCommand(query, connection))
				{
					try
					{
						connection.Open();
						using (SqlDataReader reader = command.ExecuteReader())
						{
							if (reader.HasRows)
							{
								dt.Load(reader);
							}
						}
					}
					catch (Exception ex)
					{
						throw;
					}
				}
			}
			return dt;
		}

		public static bool IsApplicationCompleted(int ApplicationID)
		{
			bool isFound = false;

			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = @"Select 1 From Applications Where ApplicationID = @ApplicationID And ApplicationStatus = 3";

				using (SqlCommand command = new SqlCommand(query, connection))
				{
					command.Parameters.AddWithValue("@ApplicationID", ApplicationID);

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
				}
			}

			return isFound;
		}
	}
}