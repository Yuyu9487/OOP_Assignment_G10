using OOP_Assignment_G10.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace OOP_Assignment_G10.Repositories
{
    partial class Repository
    {
        public List<ApplicationForm> GetApplications() // Get all applications
        {
            List<ApplicationForm> applications = new List<ApplicationForm>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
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
            }

            return applications;
        }

        public List<ApplicationForm> GetApplicationWithStatus(string status) // Get Application with status
        {
            List<ApplicationForm> applications = new List<ApplicationForm>();
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();

                    string sql = "SELECT * FROM Applications WHERE Status = @status";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@status", status);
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
                return applications;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            }
            return null;
        }

        public ApplicationForm GetAcceptedApplicationWithStudentID(int studentID) //student's job
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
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
            }
            return null;
        }
       
        public List<ApplicationForm> GetApplicationsWithStudentID(int studentID) //Get applications by student ID
        {
            List<ApplicationForm> applications = new List<ApplicationForm>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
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
            }

            return applications;
        }

        public List<ApplicationForm> GetStudentAcceptedJobList() //Get applications by student ID
        {
            List<ApplicationForm> applications = new List<ApplicationForm>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();

                    string sql = "SELECT * FROM Applications WHERE UserResponse = @UserResponse";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@UserResponse", "Accepted");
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
            }

            return applications;
        }

        public List<ApplicationForm> GetApplicationsWithJobID(int jobID) //Get applications by job ID
        {
            List<ApplicationForm> applications = new List<ApplicationForm>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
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
            }

            return applications;
        }

        public List<ApplicationForm> GetApplications(int studentID, int jobID) //get applications by student ID and job ID
        {
            List<ApplicationForm> applications = new List<ApplicationForm>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();

                    string sql = "SELECT * FROM Applications WHERE StudentID = @studentID AND JobID = @jobID";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@studentID", studentID);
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
            }

            return applications;
        }
        public List<ApplicationForm> GetApplications(string jobNameFilter, int companyID = 0) //get job with name filter and company id
        {
            List<ApplicationForm> applications = new List<ApplicationForm>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();

                    string sql = "SELECT a.ApplicationID, a.StudentID, a.JobID, a.[Status], a.Details, a.StartDate, a.Duration, a.Salary, a.UserResponse FROM " +
                        "Applications a Left Join Jobs j On a.JobID = j.JobID Where j.[Name] like @jobNameFilter";
                    if (companyID != 0) sql += " AND j.CompanyID = @companyID";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@jobNameFilter", $"%{jobNameFilter}%");
                        if (companyID != 0) command.Parameters.AddWithValue("@companyID", companyID);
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
            }

            return applications;
        }

        public ApplicationForm GetApplicationWithAppID(int applicationID) //Get application by application ID
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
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
            }

            return null;
        }


       
        public void GetStudentAcceptApplication(int ApplicationID) //Student accept an application, updating UserResponse to "Accepted"
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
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
                            Console.WriteLine("Application updated successfully.");
                        else
                            Console.WriteLine("No Application found with that LogID.");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            }
        }
        public void CreateApplication(ApplicationForm application) //Create a new application
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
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
            }
        }
        public void DeleteApplication(int ApplicationID) //Delete application by application ID
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();
                    string sql = "DELETE FROM Applications WHERE ApplicationID = @ApplicationID";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@ApplicationID", ApplicationID);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                            Console.WriteLine("Application deleted successfully.");
                        else
                            Console.WriteLine("No Application found with that LogID.");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            }
        }

        public void DeleteApplicationsByJobID(int jobID) // delete Application by JobID
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = "DELETE FROM Applications WHERE JobID = @JobID";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@JobID", jobID);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            }
        }

        public bool DeleteApplicationWithStudentID(int studentID) //Delete application by student ID
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();
                    string sql = "DELETE FROM Applications WHERE StudentID = @studentID";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@studentID", studentID);
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            }
            return false;
        }

        public bool DeleteApplicationWithJobID(int jobID) //Delete application by job ID
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();
                    string sql = "DELETE FROM Applications WHERE JobID = @jobID";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@jobID", jobID);
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            }
            return false;
        }

        public ApplicationForm getApplicationFromReader(SqlDataReader reader) //Map data from SqlDataReader to ApplicationForm object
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
    }
}
