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

        public Student GetStudent(string userID)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = "SELECT * FROM Students WHERE UserID = @userID";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@userID", userID);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                return getStudentFromReader(reader);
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

        public void CreateStudent(Student student)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "INSERT INTO Students " +
                                 "(StudentID, UserID, JobID, SupervisorID) " +
                                 "VALUES (@studentID, @userID, @jobID, @supervisorID)";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@studentID", student.studentID);
                        command.Parameters.AddWithValue("@userID", student.userID);
                        command.Parameters.AddWithValue("@jobID", student.jobID);
                        command.Parameters.AddWithValue("@supervisorID", student.supervisorID);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            }
        }

        private Student getStudentFromReader(SqlDataReader reader)
        {
            Student student = new Student();
            if (reader.IsDBNull(0))
                student.studentID = "";
            else
                student.studentID = reader.GetString(0);
            if (reader.IsDBNull(1))
                student.userID = "";
            else
                student.userID = reader.GetString(1);
            if (reader.IsDBNull(2))
                student.jobID = "";
            else
                student.jobID = reader.GetString(2);
            if (reader.IsDBNull(3))
                student.supervisorID = "";
            else
                student.supervisorID = reader.GetString(3);

            return student;
        }
    }
}
