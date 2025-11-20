using Microsoft.VisualBasic.ApplicationServices;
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
        public List<Student> GetStudents() //Get all students
        {
            List<Student> students = new List<Student>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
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

        public List<Student> GetStudentsWithSupervisorID(int supervisorID) //Get students by supervisor ID
        {
            List<Student> students = new List<Student>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();

                    string sql = "SELECT * FROM Students Where SupervisorID = @supervisorID";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@supervisorID", supervisorID);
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
    

        public List<Student> GetStudentsWithCompanyID(int companyID) //Get students by company ID
        {
            List<Student> students = new List<Student>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();

                    string sql = "SELECT s.StudentID, s.UserID, s.JobID, s.SupervisorID FROM Students s Left Join Jobs j On s.JobID = j.JobID Where j.CompanyID = @companyID";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@companyID", companyID);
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

        public List<Student> GetStudentsWithJobName(string jobName) //Get students by job name
        {
            List<Student> students = new List<Student>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();

                    string sql = "SELECT s.StudentID, s.UserID, s.JobID, s.SupervisorID FROM Students s Left Join Jobs j On s.JobID = j.JobID Where j.Name = @jobName";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@jobName", jobName);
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

        public Student GetStudent(int userID) //Get student by user ID
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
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

        public Student GetStudentWithStudentID(int studentID) //Get student by student ID
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();

                    string sql = "SELECT * FROM Students WHERE StudentID = @studentID";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@studentID", studentID);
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

        
        public void CreateStudent(Student student) //Create a new student
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();
                    string sql = "INSERT INTO Students " +
                                 "(UserID, JobID, SupervisorID) " +
                                 "VALUES (@userID, null, null)";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@userID", student.userID);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            }
        }

        public bool UpdateStudent(Student student) //Update an existing student
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();
                    string sql = "Update Students Set jobID = @jobID, SupervisorID = @supervisorID Where StudentID = @studentID";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        if (student.jobID == 0)
                            command.Parameters.AddWithValue("@jobID", DBNull.Value);
                        else
                            command.Parameters.AddWithValue("@jobID", student.jobID);
                        if(student.supervisorID == 0)
                            command.Parameters.AddWithValue("@supervisorID", DBNull.Value);
                        else
                            command.Parameters.AddWithValue("@supervisorID", student.supervisorID);
                        command.Parameters.AddWithValue("@studentID", student.studentID);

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

        public void ClearStudentJob(int jobID) //clear a student job by job ID
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();
                    string sql = "Update Students Set JobID = null Where JobID = @jobID";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@jobID", jobID);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            }
        }

        public void ClearStudentSupervisor(int supervisorID) //clear a student supervisor by supervisor ID
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();
                    string sql = "Update Students Set SupervisorID = null Where SupervisorID = @supervisorID";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@supervisorID", supervisorID);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            }
        }

        public bool DeleteStudent(int userID) //Delete a student by user ID
        {
            try
            {
                Student student = GetStudent(userID);
                if (student == null) return false;
                DeleteLogbookWithStudentID(student.studentID);
                DeleteApplicationWithStudentID(student.studentID);
                DeleteEvaluationWithStudentID(student.studentID);
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();
                    string sql = "DELETE FROM Students WHERE UserID = @userID";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@userID", userID);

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

        private Student getStudentFromReader(SqlDataReader reader) //Map data from database to Student object
        {
            Student student = new Student();
            student.studentID = reader.GetInt32(0);
            if (reader.IsDBNull(1))
                student.userID = 0;
            else
                student.userID = reader.GetInt32(1);
            if (reader.IsDBNull(2))
                student.jobID = 0;
            else
                student.jobID = reader.GetInt32(2);
            if (reader.IsDBNull(3))
                student.supervisorID = 0;
            else
                student.supervisorID = reader.GetInt32(3);

            return student;
        }
    }
}
