using OOP_Assignment_G10.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_G10.Repositories
{
    partial class Repository
    {
        public List<Logbook> GetLogs() //Get all logbooks
        {
            List<Logbook> logbooks = new List<Logbook>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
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
            }

            return logbooks;
        }

        public List<Logbook> GetLogsWithStudentID(int studentID) //Get logbooks by student ID
        {
            List<Logbook> logbooks = new List<Logbook>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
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
            }

            return logbooks;
        }

        public void CreateLogbook(Logbook logbook) //Create a new logbook entry
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();
                    string sql = "INSERT INTO Logbooks " +
                                 "(StudentID, [Week], [Day], Activity) " +
                                 "VALUES (@studentID, @week, @day, @activity)";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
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
            }
        }

        public bool DeleteLogbook(int logID) //Delete a logbook entry by LogID
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();
                    string sql = "DELETE FROM Logbooks WHERE LogID = @logID";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@logID", logID);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                            Console.WriteLine("Logbook deleted successfully.");
                        else
                            Console.WriteLine("No logbook found with that LogID.");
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

        public bool DeleteLogbookWithStudentID(int studentID) //Delete a logbook entry by StudentID
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();
                    string sql = "DELETE FROM Logbooks WHERE StudentID = @studentID";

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

        public bool UpdateLogbook(int logID, string activity) //Update the activity of a logbook entry by LogID
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();

                    string sql = "UPDATE Logbooks " +
                                 "SET Activity = @activity " +
                                 "WHERE LogID = @logID";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@activity", activity);
                        command.Parameters.AddWithValue("@logID", logID);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                            Console.WriteLine("Logbook updated successfully.");
                        else
                            Console.WriteLine("No logbook found with that LogID.");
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

        private Logbook GetLogFromReader(SqlDataReader reader) //Helper method to map data from SqlDataReader to Logbook object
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
