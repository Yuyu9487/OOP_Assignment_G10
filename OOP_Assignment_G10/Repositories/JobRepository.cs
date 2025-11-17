using OOP_Assignment_G10.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace OOP_Assignment_G10.Repositories
{
    partial class Repository
    {
        public List<Job> GetJobs() //get all jobs
        {
            var jobs = new List<Job>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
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

        
        public List<Job> GetJobsWithStatus(bool open = true) //get jobs with status
        {
            var jobs = new List<Job>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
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

        public List<Job> GetJobsWithCompany(int companyID) //get jobs with company id
        {
            var jobs = new List<Job>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();

                    string sql = "SELECT * FROM Jobs Where CompanyID = @companyID";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@companyID", companyID);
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

        public List<Job> GetJobs(string nameFilter, int companyID = 0) //get job with name filter and company id
        {
            var jobs = new List<Job>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();

                    string sql = "SELECT * FROM Jobs Where [Name] like @name";
                    if (companyID != 0) sql += " AND CompanyID = @companyID";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@name", $"%{nameFilter}%");
                        if (companyID != 0) command.Parameters.AddWithValue("@companyID", companyID);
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

        public List<Job> GetAllAppliedJobByStudentID(int studentID) //get all applied job by student id
        {
            var jobs = new List<Job>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();

                    string sql = "SELECT * FROM Jobs j join Applications a on a.JobID = j.JobID join students s on a.StudentID = s.studentID where s.StudentID = @studentID";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@studentID", studentID);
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
        public Job GetJobWithApplication(int applicationID) //get job with application id
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();

                    string sql = "SELECT * FROM Jobs j join Applications a on a.JobID = j.JobID where a.ApplicationID = @applicationID";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@applicationID", applicationID);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                return getJobFromReader(reader);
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
        public Job GetJob(int jobID) //get job by id
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();

                    string sql = "SELECT * FROM Jobs WHERE JobID = @jobID";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@jobID", jobID);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                return getJobFromReader(reader);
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

        public void CreateJob(Job job) //create a new job
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();
                    string sql = "INSERT INTO Jobs " +
                                 "([Name], CompanyID, Qualification, StartSalary, EndSalary, JobTask, [Status]) " +
                                 "VALUES (@name, @companyID, @qualification, @startSalary, @endSalary, @jobTask, @status)";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@name", job.name);
                        command.Parameters.AddWithValue("@companyID", job.companyID);
                        command.Parameters.AddWithValue("@qualification", job.qualification);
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

        public void UpdateJob(Job job) //update job
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();
                    string sql = "Update Jobs Set [Name] = @name, Qualification = @qualification, StartSalary = @startSalary" +
                                 ", EndSalary = @endSalary, JobTask = @jobTask, [Status] = @status Where JobID = @jobID";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@name", job.name);
                        command.Parameters.AddWithValue("@qualification", job.qualification);
                        command.Parameters.AddWithValue("@startSalary", job.startSalary);
                        command.Parameters.AddWithValue("@endSalary", job.endSalary);
                        command.Parameters.AddWithValue("@jobTask", job.jobTask);
                        command.Parameters.AddWithValue("@status", job.status);
                        command.Parameters.AddWithValue("@jobID", job.jobID);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            }
        }

        public List<string> GetJobRolesForCombo(int companyID) //get job roles for combo box
        {
            List<string> roles = new List<string>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                if (connection == null) connectionFail();
                connection.Open();
                string sql = @"SELECT DISTINCT j.Name 
                       FROM Applications a
                       INNER JOIN Jobs j ON a.JobID = j.JobID
                       WHERE j.CompanyID = @companyID";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@companyID", companyID);
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            roles.Add(reader.GetString(0));
                        }
                    }
                }
            }

            return roles;
        }

        public DataTable GetApplicationsWithJobRole(int companyID) //get applications with job role for a specific company
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                if (connection == null) connectionFail();
                connection.Open();
                string sql = @"SELECT a.ApplicationID, u.Name AS StudentName, j.Name AS JobRole, a.Status, a.Details, a.StartDate, a.Duration,
                             a.Salary, a.UserResponse FROM Applications a INNER JOIN Jobs j ON a.JobID = j.JobID 
                             INNER JOIN Users u ON a.StudentID = u.UserID WHERE j.CompanyID = @companyID";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@companyID", companyID);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dt);
                    }
                }
            }

            return dt;
        }

        public bool DeleteJob(int jobID) //Delete a job by job ID
        {
            try
            {
                ClearStudentJob(jobID);
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();
                    string sql = "DELETE FROM Jobs WHERE JobID = @jobID";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@jobID", jobID);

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

        public bool DeleteJobWithApplication(int jobID)
        {
            try
            {
                // delete connected applications first
                DeleteApplicationsByJobID(jobID);

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = "DELETE FROM Jobs WHERE JobID = @jobID";

                    using (SqlCommand cmd = new SqlCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@jobID", jobID);

                        int rows = cmd.ExecuteNonQuery();
                        return rows > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting job: " + ex.Message);
                return false;
            }
        }

        public bool DeleteJobWithCompanyID(int companyID) //Delete a job by company ID
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();
                    string sql = "DELETE FROM Jobs WHERE CompanyID = @companyID";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@companyID", companyID);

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


        private Job getJobFromReader(SqlDataReader reader) //map data from reader to Job object
        {
            Job job = new Job();
            job.jobID = reader.GetInt32(0);
            if (reader.IsDBNull(1))
                job.name = "";
            else
                job.name = reader.GetString(1);
            if (reader.IsDBNull(2))
                job.companyID = 0;
            else
                job.companyID = reader.GetInt32(2);
            if (reader.IsDBNull(3))
                job.qualification = "";
            else
                job.qualification = reader.GetString(3);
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
