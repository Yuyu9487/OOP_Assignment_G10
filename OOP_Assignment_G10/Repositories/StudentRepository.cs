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
        public List<Student> GetStudents()
        {
            List<Student> students = new List<Student>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null)
                    {
                        connectionFail();
                    }
                    connection.Open();

                    string sql = "SELECT * FROM Students";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Student student = getStudentFromReader(reader);

                                students.Add(student);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            }

            return students;
        }

        private Student getStudentFromReader(SqlDataReader reader)
        {
            Student job = new Student();
            if (reader.IsDBNull(0))
                job.studentID = "";
            else
                job.studentID = reader.GetString(0);
            if (reader.IsDBNull(1))
                job.userID = "";
            else
                job.userID = reader.GetString(1);
            if (reader.IsDBNull(2))
                job.jobID = "";
            else
                job.jobID = reader.GetString(2);
            if (reader.IsDBNull(3))
                job.supervisorID = "";
            else
                job.supervisorID = reader.GetString(3);

            return job;
        }
    }
}
