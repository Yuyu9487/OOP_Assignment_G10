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
        public List<ApplicationForm> GetApplication()
        {
            List<ApplicationForm> applications = new List<ApplicationForm>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null)
                    {
                        connectionFail();
                    }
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

        public ApplicationForm getApplicationFromReader(SqlDataReader reader)
        {
            ApplicationForm application = new ApplicationForm();
            if (reader.IsDBNull(0))
                application.applicationID = "";
            else
                application.applicationID = reader.GetString(0);
            if (reader.IsDBNull(1))
                application.studentID = "";
            else
                application.studentID = reader.GetString(1);
            if (reader.IsDBNull(2))
                application.jobID = "";
            else
                application.jobID = reader.GetString(2);
            if (reader.IsDBNull(3))
                application.status = "";
            else
                application.status = reader.GetString(3);
            if (reader.IsDBNull(4))
                application.Details = "";
            else
                application.Details = reader.GetString(4);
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
