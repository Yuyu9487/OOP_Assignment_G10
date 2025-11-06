using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using OOP_Assignment_G10.Models;

namespace OOP_Assignment_G10.Repositories
{
    partial class Repository
    {
        public List<Logbook> GetLogs()
        {
            List<Logbook> logbooks = new List<Logbook>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if(connection == null)
                    {
                        connectionFail();
                    }
                    connection.Open();

                    string sql = "SELECT * FROM Logbooks";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Logbook logbook = GetLogFromReader(reader);

                                logbooks.Add(logbook);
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

            return logbooks;
        }

        public List<Logbook> GetLogsWithStudentID(string studentID)
        {
            List<Logbook> logbooks = new List<Logbook>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null)
                    {
                        connectionFail();
                    }
                    connection.Open();

                    string sql = "SELECT * FROM Logbooks WHERE StudentID = @id";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@id", studentID);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Logbook logbook = GetLogFromReader(reader);

                                logbooks.Add(logbook);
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

            return logbooks;
        }

        public void CreateLogbook(Logbook logbook)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "INSERT INTO Logbooks " +
                                 "(LogID, StudentiD, [Week], [Day], Activity) " +
                                 "VALUES (@logID, @studentID, @week, @day, @activity)";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@logID", logbook.logID);
                        command.Parameters.AddWithValue("@studentID", logbook.studentID);
                        command.Parameters.AddWithValue("@week", logbook.week);
                        command.Parameters.AddWithValue("@day", logbook.day);
                        command.Parameters.AddWithValue("@activity", logbook.activity);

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

        private Logbook GetLogFromReader(SqlDataReader reader)
        {
            Logbook logbook = new Logbook();
                logbook.logID = reader.GetInt32(0);
            if (reader.IsDBNull(1))
                logbook.studentID = 0;
            else
                logbook.studentID = reader.GetInt32(1);
            if (reader.IsDBNull(2))
                logbook.week = 0;
            else
                logbook.week = reader.GetInt32(2);
            if (reader.IsDBNull(3))
                logbook.day = "";
            else
                logbook.day = reader.GetString(3);
            if (reader.IsDBNull(4))
                logbook.activity = "";
            else
                logbook.activity = reader.GetString(4);

            return logbook;
        }
    }
}
