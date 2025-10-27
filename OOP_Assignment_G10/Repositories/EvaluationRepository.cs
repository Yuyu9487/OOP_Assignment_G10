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
            }

            return evaluations;
        }

        public Evaluation GetEvaluation(string evaluationID)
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
            }
        }

        private Evaluation getEvaluationFromReader(SqlDataReader reader)
        {
            Evaluation evaluation = new Evaluation();
            if (reader.IsDBNull(0))
                evaluation.evaluationID = "";
            else
                evaluation.evaluationID = reader.GetString(0);
            if (reader.IsDBNull(1))
                evaluation.marks = 0;
            else
                evaluation.marks = reader.GetInt32(1);
            if (reader.IsDBNull(2))
                evaluation.feedback = "";
            else
                evaluation.feedback = reader.GetString(2);
            if (reader.IsDBNull(3))
                evaluation.supervisorID = "";
            else
                evaluation.supervisorID = reader.GetString(3);
            if (reader.IsDBNull(4))
                evaluation.studentID = "";
            else
                evaluation.studentID = reader.GetString(4);

            return evaluation;
        }
    }
}
