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
                                Job job = getJobFromReader(reader);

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

        public List<Job> GetJobsWithOpen(bool open = true)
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
                    string sql = "";
                    if (!open)
                        sql = "SELECT * FROM Jobs Where [Status] = 'Close'";
                    else
                        sql = "SELECT * FROM Jobs Where [Status] = 'Open'";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Job job = getJobFromReader(reader);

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

        public void CreateJob(Job job)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "INSERT INTO Jobs " +
                                 "(JobID, [Name], CompanyID, Quanlification, StartSalary, EndSalart, JobTask, [Status]) " +
                                 "VALUES (@jobID, @name, @companyID, @quanlification, @startSalary, @endSalary, @jobTask, @status)";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@jobID", job.jobID);
                        command.Parameters.AddWithValue("@name", job.name);
                        command.Parameters.AddWithValue("@companyID", job.companyID);
                        command.Parameters.AddWithValue("@quanlification", job.quanlification);
                        command.Parameters.AddWithValue("@startSalary", job.startSalary);
                        command.Parameters.AddWithValue("@endSalary", job.endSalary);
                        command.Parameters.AddWithValue("@jobTask", job.jobTask);
                        command.Parameters.AddWithValue("@status", job.status);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            }
        }

        private Job getJobFromReader(SqlDataReader reader)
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
                job.startSalary = 0;
            else
                job.startSalary = reader.GetInt32(4);
            if (reader.IsDBNull(5))
                job.endSalary = 0;
            else
                job.endSalary = reader.GetInt32(5);
            if (reader.IsDBNull(6))
                job.jobTask = "";
            else
                job.jobTask = reader.GetString(6);
            if (reader.IsDBNull(7))
                job.status = "";
            else
                job.status = reader.GetString(7);

            return job;
        }
    }
}
