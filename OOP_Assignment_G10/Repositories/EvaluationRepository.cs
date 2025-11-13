using OOP_Assignment_G10.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace OOP_Assignment_G10.Repositories
{
    partial class Repository
    {
        public List<Evaluation> GetEvaluations()
        {
            List<Evaluation> evaluations = new List<Evaluation>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null)
                    {
                        connectionFail();
                    }
                    connection.Open();

                    string sql = "SELECT * FROM Evaluations";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Evaluation evaluation = getEvaluationFromReader(reader);

                                evaluations.Add(evaluation);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
                connectionFail();
            }

            return evaluations;
        }

        public Evaluation GetEvaluation(int evaluationID)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = "SELECT * FROM Evaluations WHERE EvaluationID = @evaluationID";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@evaluationID", evaluationID);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                return getEvaluationFromReader(reader);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
                connectionFail();
            }

            return null;
        }

        public List<Evaluation> GetEvaluationsWithSupervisorID(int supervisorID)
        {
            List<Evaluation> evaluations = new List<Evaluation>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();

                    string sql = "SELECT * FROM Evaluations WHERE SupervisorID = @supervisorID";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@supervisorID", supervisorID);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Evaluation evaluation = getEvaluationFromReader(reader);

                                evaluations.Add(evaluation);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
                connectionFail();
            }

            return evaluations;
        }

        public List<Evaluation> GetEvaluationsWithStudentID(int studentID)
        {
            List<Evaluation> evaluations = new List<Evaluation>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();

                    string sql = "SELECT * FROM Evaluations WHERE StudentID = @studentID";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@studentID", studentID);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Evaluation evaluation = getEvaluationFromReader(reader);

                                evaluations.Add(evaluation);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            }
            return evaluations;
        }

        public Evaluation GetEvaluationWithStudentIDAndSVID(int studentID, int supervisorID)
        {

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = "SELECT * FROM Evaluations WHERE StudentID = @studentID and SupervisorID = @supervisorID";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@studentID", studentID);
                        command.Parameters.AddWithValue("@supervisorID", supervisorID);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                return getEvaluationFromReader(reader);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
                //connectionFail();
            }
            return null;
        }

        public void CreateEvaluation(Evaluation evaluation)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "INSERT INTO Evaluations " +
                                 "(EvaluationID, Marks, Feedback, SupervisorID, StudentID) " +
                                 "VALUES (@evaluationID, @marks, @feedback, @supervisorID, @studentID)";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@evaluationID", evaluation.evaluationID);
                        command.Parameters.AddWithValue("@marks", evaluation.marks);
                        command.Parameters.AddWithValue("@feedback", evaluation.feedback);
                        command.Parameters.AddWithValue("@supervisorID", evaluation.supervisorID);
                        command.Parameters.AddWithValue("@studentID", evaluation.studentID);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
                connectionFail();
            }
        }

        public void DeleteEvaluation(int evaluationID)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "Delete From Evaluations Where EvaluationID = @evaluationID";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@evaluationID", evaluationID);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
                connectionFail();
            }
        }

        private Evaluation getEvaluationFromReader(SqlDataReader reader)
        {
            Evaluation evaluation = new Evaluation();
            evaluation.evaluationID = reader.GetInt32(0);
            if (reader.IsDBNull(1))
                evaluation.marks = 0;
            else
                evaluation.marks = reader.GetInt32(1);
            if (reader.IsDBNull(2))
                evaluation.feedback = "";
            else
                evaluation.feedback = reader.GetString(2);
            if (reader.IsDBNull(3))
                evaluation.supervisorID = 0;
            else
                evaluation.supervisorID = reader.GetInt32(3);
            if (reader.IsDBNull(4))
                evaluation.studentID = 0;
            else
                evaluation.studentID = reader.GetInt32(4);

            return evaluation;
        }
    }
}
