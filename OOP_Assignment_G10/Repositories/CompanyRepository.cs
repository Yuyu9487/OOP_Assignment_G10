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
        public List<Company> GetCompanies()
        {
            List<Company> companies = new List<Company>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null)
                    {
                        connectionFail();
                    }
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

        private Company getCompanyFromReader(SqlDataReader reader)
        {
            Company job = new Company();
            if (reader.IsDBNull(0))
                job.companyID = "";
            else
                job.companyID = reader.GetString(0);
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
