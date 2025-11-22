using OOP_Assignment_G10.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_G10.Repositories
{
    partial class Repository
    {
        public List<Company> GetCompanies() //get all companies
        {
            List<Company> companies = new List<Company>(); 

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();

                    string sql = "SELECT * FROM Companies";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Company company = getCompanyFromReader(reader);

                                companies.Add(company);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            }

            return companies;
        }

        public List<Company> GetCompanies(string nameFilter, string location = null) //get companies with filter
        {
            List<Company> companies = new List<Company>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();

                    string sql = "SELECT * FROM Companies Where [Name] like @name";
                    if (location != null) sql += " AND [Location] = @location";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@name", "%" + nameFilter + "%");
                        if (location != null) command.Parameters.AddWithValue("@location", location);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Company company = getCompanyFromReader(reader);

                                companies.Add(company);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            }

            return companies;
        }

        public Company GetCompany(int companyID) //get company by ID
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();

                    string sql = "SELECT * FROM Companies WHERE CompanyID = @companyID";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@companyID", companyID);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                return getCompanyFromReader(reader);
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

        public Company GetCompanyWithJob(int jobID) //get company by job ID
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();

                    string sql = "SELECT * FROM Companies c join Jobs j on c.CompanyID = j.CompanyID where j.JobID = @jobID";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@jobID", jobID);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                return getCompanyFromReader(reader);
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
        public void CreateCompany(Company company) //create a new company
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();
                    string sql = "INSERT INTO Companies " +
                                 "([Name], [Location]) " +
                                 "VALUES (@name, @location)";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@name", company.name);
                        command.Parameters.AddWithValue("@location", company.location);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            }
        }

        public bool UpdateCompany(Company company) //update company
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();
                    string sql = "Update Companies Set [Name] = @name, Location = @location Where CompanyID = @companyID";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@companyID", company.companyID);
                        command.Parameters.AddWithValue("@name", company.name);
                        command.Parameters.AddWithValue("@location", company.location);

                        command.ExecuteNonQuery();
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

        public bool DeleteCompany(int companyID) //Delete a company by company ID
        {
            List<HumanResource> humanResources = GetHumanResources(companyID);
            foreach (HumanResource HR in humanResources)
            {
                DeleteHumanResource(HR.HRID);
                DeleteUser(HR.userID);
            }
            List<Job> jobs = GetJobsWithCompany(companyID);
            foreach (Job job in jobs)
            {
                DeleteJob(job.jobID);
            }
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();
                    string sql = "DELETE FROM Companies WHERE CompanyID = @companyID";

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

        private Company getCompanyFromReader(SqlDataReader reader) //map data from reader to Company object
        {
            Company job = new Company();
            job.companyID = reader.GetInt32(0);
            if (reader.IsDBNull(1))
                job.name = "";
            else
                job.name = reader.GetString(1);
            if (reader.IsDBNull(2))
                job.location = "";
            else
                job.location = reader.GetString(2);

            return job;
        }
    }
}
