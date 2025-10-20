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
        public List<Job> GetJobs()
        {
            var jobs = new List<Job>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null)
                    {
                        connectionFail();
                    }
                    connection.Open();

                    string sql = "SELECT * FROM Jobs";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Job job = new Job();
                                if (reader.IsDBNull(0))
                                    job.jobID = "";
                                else
                                    job.jobID = reader.GetString(0);
                                if (reader.IsDBNull(1))
                                    job.name = "";
                                else
                                    job.name = reader.GetString(1);
                                if (reader.IsDBNull(2))
                                    job.companyID = "";
                                else
                                    job.companyID = reader.GetString(2);
                                if (reader.IsDBNull(3))
                                    job.quanlification = "";
                                else
                                    job.quanlification = reader.GetString(3);
                                if (reader.IsDBNull(4))
                                    job.startDate = DateTime.Parse("0/1/2000");
                                else
                                    job.startDate = reader.GetDateTime(4);
                                if (reader.IsDBNull(5))
                                    job.endDate = DateTime.Parse("0/1/2000");
                                else
                                    job.endDate = reader.GetDateTime(5);
                                if (reader.IsDBNull(6))
                                    job.jobTask = "";
                                else
                                    job.jobTask = reader.GetString(6);

                                jobs.Add(job);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            }

            return jobs;
        }
    }
}
