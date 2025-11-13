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
        public List<Supervisor> GetSupervisors()
        {
            List<Supervisor> supervisors = new List<Supervisor>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null)
                    {
                        connectionFail();
                    }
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
                connectionFail();
            }

            return supervisors;
        }

        public List<Supervisor> GetSupervisors(string nameFilter)
        {
            List<Supervisor> supervisors = new List<Supervisor>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null)
                    {
                        connectionFail();
                    }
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
                connectionFail();
            }

            return supervisors;
        }

        public Supervisor GetSupervisor(int supervisorID)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null)
                    {
                        connectionFail();
                    }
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
                connectionFail();
            }
            return null;
        }

        public Supervisor GetSupervisorWithUserID(int userID)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null)
                    {
                        connectionFail();
                    }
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
                connectionFail();
            }
            return null;
        }

        public List<Supervisor> GetStudentSupervisor(int studentID)
        {
            List<Supervisor> supervisors = new List<Supervisor>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null)
                    {
                        connectionFail();
                    }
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
                connectionFail();
            }

            return supervisors;
        }

        public void CreateSupervisor(Supervisor supervisor)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "INSERT INTO Companies " +
                                 "(SupervisorID, UserID) " +
                                 "VALUES (@supervisorID, @userID)";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@supervisorID", supervisor.supervisorID);
                        command.Parameters.AddWithValue("@userID", supervisor.userID);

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

        private Supervisor getSupervisorFromReader(SqlDataReader reader)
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
