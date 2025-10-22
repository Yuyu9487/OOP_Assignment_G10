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
        public List<Evaluation> GetEvaluation()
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

        private Evaluation getEvaluationFromReader(SqlDataReader reader)
        {
            Evaluation evaluation = new Evaluation();
            if (reader.IsDBNull(0))
                evaluation.EvaluationID = "";
            else
                evaluation.EvaluationID = reader.GetString(0);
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
