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
        public List<Supervisor> GetSupervisor()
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
            }
        }

        private Supervisor getSupervisorFromReader(SqlDataReader reader)
        {
            Supervisor supervisor = new Supervisor();
            if (reader.IsDBNull(0))
                supervisor.supervisorID = "";
            else
                supervisor.supervisorID = reader.GetString(0);
            if (reader.IsDBNull(1))
                supervisor.userID = "";
            else
                supervisor.userID = reader.GetString(1);

            return supervisor;
        }
    }
}
