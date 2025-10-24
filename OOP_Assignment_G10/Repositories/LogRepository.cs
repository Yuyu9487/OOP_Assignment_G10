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
            var logbooks = new List<Logbook>();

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
                                Logbook logbook = new Logbook();
                                if (reader.IsDBNull(0))
                                    logbook.logID = "";
                                else
                                    logbook.logID = reader.GetString(0);
                                if (reader.IsDBNull(1))
                                    logbook.studentID = "";
                                else
                                    logbook.studentID = reader.GetString(1);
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

                                logbooks.Add(logbook);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            }

            return logbooks;
        }

            public List<Logbook> GetLogsWithStudentID(string studentID)
            {
                var logbooks = new List<Logbook>();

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
                                    Logbook logbook = new Logbook();
                                    if (reader.IsDBNull(0))
                                        logbook.logID = "";
                                    else
                                        logbook.logID = reader.GetString(0);
                                    if (reader.IsDBNull(1))
                                        logbook.studentID = "";
                                    else
                                        logbook.studentID = reader.GetString(1);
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

                                    logbooks.Add(logbook);
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Exception: " + ex.ToString());
                }

                return logbooks;
            }
        }
}
