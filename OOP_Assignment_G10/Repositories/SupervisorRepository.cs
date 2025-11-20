using OOP_Assignment_G10.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace OOP_Assignment_G10.Repositories
{
    partial class Repository
    {
        public List<Supervisor> GetSupervisors() //Get all supervisors
        {
            List<Supervisor> supervisors = new List<Supervisor>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();

                    string sql = "SELECT * FROM Supervisors";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Supervisor supervisor = getSupervisorFromReader(reader);
                                supervisors.Add(supervisor);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            }

            return supervisors;
        }

        public List<Supervisor> GetSupervisors(string nameFilter) //Get supervisors with name filter
        {
            List<Supervisor> supervisors = new List<Supervisor>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();

                    string sql = "SELECT * FROM Supervisors Where [Name] like @nameFilter";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@nameFilter", nameFilter);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Supervisor supervisor = getSupervisorFromReader(reader);
                                supervisors.Add(supervisor);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            }

            return supervisors;
        }

        public Supervisor GetSupervisor(int supervisorID) //Get supervisor by supervisorID
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();

                    string sql = "SELECT * FROM Supervisors Where SupervisorID = @supervisorID";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@supervisorID", supervisorID);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                return getSupervisorFromReader(reader);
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

        public Supervisor GetSupervisorWithUserID(int userID) //Get supervisor by userID
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();

                    string sql = "SELECT * FROM Supervisors Where UserID = @userID";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@userID", userID);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                return getSupervisorFromReader(reader);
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

        public List<Supervisor> GetStudentSupervisor(int studentID) //Get supervisors for a specific student
        {
            List<Supervisor> supervisors = new List<Supervisor>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();

                    string sql = "select * from Supervisors SV join Students Stu on Stu.SupervisorID = SV.SupervisorID Where Stu.StudentID = @studentID";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@studentID", studentID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Supervisor supervisor = getSupervisorFromReader(reader);
                                supervisors.Add(supervisor);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            }

            return supervisors;
        }

        public void CreateSupervisor(Supervisor supervisor) //Create a new supervisor
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();
                    string sql = "INSERT INTO Supervisors (UserID) VALUES (@userID)";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@userID", supervisor.userID);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            }
        }

        public bool DeleteSupervisor(int userID) //Delete a supervisor by user ID
        {
            try
            {
                Supervisor supervisor = GetSupervisorWithUserID(userID);
                if (supervisor == null) return false;
                DeleteEvaluationWithSupervisorID(supervisor.supervisorID);
                ClearStudentSupervisor(supervisor.supervisorID);
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();
                    string sql = "DELETE FROM Supervisors WHERE UserID = @userID";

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

        private Supervisor getSupervisorFromReader(SqlDataReader reader) //Map data from SqlDataReader to Supervisor object
        {
            Supervisor supervisor = new Supervisor();
            supervisor.supervisorID = reader.GetInt32(0);
            if (reader.IsDBNull(1))
                supervisor.userID = 0;
            else
                supervisor.userID = reader.GetInt32(1);

            return supervisor;
        }
    }
}
