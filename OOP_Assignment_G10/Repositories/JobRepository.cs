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
                job.endSalart = 0;
            else
                job.endSalart = reader.GetInt32(5);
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

        public List<Company> GetCompanies()
        {
            var companies = new List<Company>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string sql = "SELECT * FROM Companies";
                using (SqlCommand command = new SqlCommand(sql, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Company company = new Company();
                        company.companyID = reader.GetString(0);
                        company.name = reader.GetString(1);
                        company.location = reader.GetString(2);
                        companies.Add(company);
                    }
                }
            }
            return companies;
        }
    }
}
