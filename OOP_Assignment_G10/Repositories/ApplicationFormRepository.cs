using OOP_Assignment_G10.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_G10.Repositories
{
    partial class Repository
    {
        public List<ApplicationForm> GetApplications()
        {
            List<ApplicationForm> applications = new List<ApplicationForm>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = "SELECT * FROM Applications";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                ApplicationForm application = getApplicationFromReader(reader);

                                applications.Add(application);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
                connectionFail();
            }

            return applications;
        }
        public ApplicationForm GetAcceptedApplicationWithStudentID(int studentID)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = "SELECT * FROM Applications WHERE StudentID = @studentID and UserResponse = @UserResponse";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@studentID", studentID);
                        command.Parameters.AddWithValue("@UserResponse", "Accepted");
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return getApplicationFromReader(reader);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
                //connectionFail();
            }
            return null;
        }
        public List<ApplicationForm> GetApplicationsWithStudentID(int studentID)
        {
            List<ApplicationForm> applications = new List<ApplicationForm>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = "SELECT * FROM Applications WHERE StudentID = @studentID";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@studentID", studentID);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                applications.Add(getApplicationFromReader(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
                connectionFail();
            }

            return applications;
        }

        public List<ApplicationForm> GetApplicationsWithJobID(int jobID)
        {
            List<ApplicationForm> applications = new List<ApplicationForm>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = "SELECT * FROM Applications WHERE JobID = @jobID";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@jobID", jobID);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                applications.Add(getApplicationFromReader(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
                connectionFail();
            }

            return applications;
        }

        public ApplicationForm GetApplicationWithAppID(int applicationID)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = "SELECT * FROM Applications WHERE ApplicationID = @applicationID";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@applicationID", applicationID);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                return getApplicationFromReader(reader);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
                connectionFail();
            }

            return null;
        }
        public void DeleteApplication(int ApplicationID)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "DELETE FROM Applications WHERE ApplicationID = @ApplicationID";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@ApplicationID", ApplicationID);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                            Console.WriteLine("Application deleted successfully.");
                        else
                            Console.WriteLine("No logbook found with that LogID.");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
                connectionFail();
            }
        }

        public void StudentAcceptApplication(int ApplicationID)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = "UPDATE applications " +
                                 "SET UserResponse = @UserResponse " +
                                 "WHERE ApplicationID = @ApplicationID";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@UserResponse", "Accepted");
                        command.Parameters.AddWithValue("@ApplicationID", ApplicationID);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                            Console.WriteLine("Logbook updated successfully.");
                        else
                            Console.WriteLine("No logbook found with that LogID.");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
                connectionFail();
            }
        }
        public void CreateApplication(ApplicationForm application)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "INSERT INTO Applications " +
                                 "(StudentID, JobID, [Status], Details, StartDate, Duration, Salary, UserResponse) " +
                                 "VALUES (@studentID, @jobID, @status, @details, @startDate, @duration, @salary, @userResponse)";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@studentID", application.studentID);
                        command.Parameters.AddWithValue("@jobID", application.jobID);
                        command.Parameters.AddWithValue("@status", application.status);
                        command.Parameters.AddWithValue("@details", application.details);
                        command.Parameters.AddWithValue("@startDate", application.startDate);
                        command.Parameters.AddWithValue("@duration", application.duration);
                        command.Parameters.AddWithValue("@salary", application.salary);
                        command.Parameters.AddWithValue("@userResponse", application.userResponse);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
                connectionFail();
            }
        }

        public DataTable GetApplicationsWithJobRole(int companyID)
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string sql = @"SELECT j.Name AS JobRole, 
                              a.StartDate, 
                              a.Duration
                       FROM Applications a
                       INNER JOIN Jobs j ON a.JobID = j.JobID
                       WHERE j.CompanyID = @companyID";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@companyID", companyID);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dt);
                    }
                }
            }

            return dt;
        }

        public List<string> GetJobRolesForCombo(int companyID)
        {
            List<string> roles = new List<string>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string sql = @"SELECT DISTINCT j.Name 
                       FROM Applications a
                       INNER JOIN Jobs j ON a.JobID = j.JobID
                       WHERE j.CompanyID = @companyID";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@companyID", companyID);
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            roles.Add(reader.GetString(0));
                        }
                    }
                }
            }

            return roles;
        }

        public ApplicationForm getApplicationFromReader(SqlDataReader reader)
        {
            ApplicationForm application = new ApplicationForm();
            application.applicationID = reader.GetInt32(0);
            if (reader.IsDBNull(1))
                application.studentID = 0;
            else
                application.studentID = reader.GetInt32(1);
            if (reader.IsDBNull(2))
                application.jobID = 0;
            else
                application.jobID = reader.GetInt32(2);
            if (reader.IsDBNull(3))
                application.status = "";
            else
                application.status = reader.GetString(3);
            if (reader.IsDBNull(4))
                application.details = "";
            else
                application.details = reader.GetString(4);
            if (reader.IsDBNull(5))
                application.startDate = DateTime.MinValue;
            else
                application.startDate = reader.GetDateTime(5);
            if (reader.IsDBNull(6))
                application.duration = 0;
            else
                application.duration = reader.GetInt32(6);
            if (reader.IsDBNull(7))
                application.salary = 0;
            else
                application.salary = reader.GetInt32(7);
            if (reader.IsDBNull(8))
                application.userResponse = "";
            else
                application.userResponse = reader.GetString(8);

            return application;
        }

        internal object GetApplication(object application)
        {
            throw new NotImplementedException();
        }
    }
}
