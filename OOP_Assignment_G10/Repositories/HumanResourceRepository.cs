using Microsoft.VisualBasic.ApplicationServices;
using OOP_Assignment_G10.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OOP_Assignment_G10.Repositories
{
    partial class Repository
    {
        public List<HumanResource> GetHumanResources() //Get all Human Resources
        {
            List<HumanResource> humanResources = new List<HumanResource>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();

                    string sql = "SELECT * FROM HumanResources";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                HumanResource humanResource = getHumanResourceFromReader(reader);

                                humanResources.Add(humanResource);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            }

            return humanResources;
        }
        public List<HumanResource> GetHumanResources(int companyID) //Get list of Human Resources by companyID
        {
            List<HumanResource> humanResources = new List<HumanResource>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();

                    string sql = "SELECT * FROM HumanResources Where CompanyID = @companyID";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@companyID", companyID);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                HumanResource humanResource = getHumanResourceFromReader(reader);

                                humanResources.Add(humanResource);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            }

            return humanResources;
        }

        public HumanResource GetHumanResource(int userID) //Get Human Resource by UserID
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();

                    string sql = "SELECT * FROM HumanResources WHERE UserID = @userID";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@userID", userID);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                return getHumanResourceFromReader(reader);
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

        public void CreateHumanResource(HumanResource humanResource) //Create a new Human Resource
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();
                    string sql = "INSERT INTO HumanResources " +
                                 "(UserID, CompanyID) " +
                                 "VALUES (@userID, @companyID)";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@userID", humanResource.userID);
                        command.Parameters.AddWithValue("@companyID", humanResource.companyID);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            }
        }

        
        public bool HRAcceptApplication(int salary, int applicationID) // HR accept and assign salary function
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();

                    string query = @"UPDATE Applications SET Status = 'Accepted', Salary = @Salary WHERE ApplicationID = @ApplicationID";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@Salary", salary);
                        cmd.Parameters.AddWithValue("@ApplicationID", applicationID);

                        int rows = cmd.ExecuteNonQuery();
                        return rows > 0; // this will return true if update successful
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            }
            return false;
        }

  
        public bool HRRejectApplication(int applicationID) //HR rejects an applicant
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();

                    string query = @"UPDATE Applications SET Status = 'Rejected', Salary = 0 WHERE ApplicationID = @ApplicationID";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@ApplicationID", applicationID);
                        int rows = cmd.ExecuteNonQuery();
                        return rows > 0; // this will return true if successful
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            }
            return false;
        }

        public DataTable GetHiredStudentsByCompany(int companyID) //Get all hired students for a specific company
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();

                    string sql = @"SELECT a.ApplicationID, u.Name AS StudentName, u.Email, u.Contact, j.Name AS JobRole, a.Salary FROM Applications a
                             INNER JOIN Jobs j ON a.JobID = j.JobID
                             INNER JOIN Users u ON a.StudentID = u.UserID
                             WHERE j.CompanyID = @companyID
                             AND a.Status = 'Accepted'
                             AND a.UserResponse = 'Accepted'";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@companyID", companyID);
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            }

            return dt;
        }

        public bool TerminateApplication(int applicationID) //terminate contract with interns (FIRE)
        {
            bool success = false;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"UPDATE Applications SET JobID = NULL, Salary = 0, Status = 'Terminated', UserResponse = 'N/A' WHERE ApplicationID = @ApplicationID";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ApplicationID", applicationID);

                    int rows = cmd.ExecuteNonQuery();
                    success = rows > 0;
                }
            }

            return success;
        }

        public bool UpdateHumanResource(HumanResource humanResource)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();
                    string sql = "Update HumanResources Set CompanyID = @companyID Where HRID = @HRID";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@HRID", humanResource.HRID);
                        command.Parameters.AddWithValue("@companyID", humanResource.companyID);

                        command.ExecuteNonQuery();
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

        public bool DeleteHumanResource(int userID) //Delete a HR by user ID
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();
                    string sql = "DELETE FROM Humanresources WHERE UserID = @userID";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@userID", userID);

                        int rowsAffected = command.ExecuteNonQuery();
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

        private HumanResource getHumanResourceFromReader(SqlDataReader reader)
        {
            HumanResource HR = new HumanResource();
            HR.HRID = reader.GetInt32(0);
            if (reader.IsDBNull(1))
                HR.userID = 0;
            else
                HR.userID = reader.GetInt32(1);
            if (reader.IsDBNull(2))
                HR.companyID = 0;
            else
                HR.companyID = reader.GetInt32(2);

            return HR;
        }
    }
}
