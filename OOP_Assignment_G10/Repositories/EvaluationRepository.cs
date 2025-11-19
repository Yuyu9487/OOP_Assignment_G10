using OOP_Assignment_G10.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;


namespace OOP_Assignment_G10.Repositories
{
    partial class Repository
    {
        public List<Evaluation> GetEvaluations() //Get all evaluations
        {
            List<Evaluation> evaluations = new List<Evaluation>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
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
                MessageBox.Show("GetEvaluations ERROR:\n" + ex.Message);
                //Console.WriteLine("Exception: " + ex.ToString());
            }

            return evaluations;
        }

        public Evaluation GetEvaluation(int evaluationID) //Get evaluation by ID
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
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

        public List<Evaluation> GetEvaluationsWithSupervisorID(int supervisorID) //Get evaluations by supervisor ID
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
            }

            return evaluations;
        }

        public List<Evaluation> GetEvaluationsWithStudentID(int studentID) //Get evaluations by student ID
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

        public Evaluation GetEvaluationWithStudentIDAndSVID(int studentID, int supervisorID) //Get evaluation by student ID and supervisor ID
        {

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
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
            }
            return null;
        }

        public void CreateEvaluation(Evaluation evaluation) //Create a new evaluation
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();
                    string sql = "INSERT INTO Evaluations " +
                                 "(Marks, Feedback, SupervisorID, StudentID) " +
                                 "VALUES (@marks, @feedback, @supervisorID, @studentID)";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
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


        //Creat By Lee for Update Evaluation
        public void UpdateEvaluation(Evaluation evaluation) //Create a new evaluation
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();
                    string sql = "update Evaluations set Marks = @mark, Feedback = @feedback where EvaluationID = @evaluationID";


                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@mark", evaluation.marks);              // .marks, .feedback . evaluationID -> have to follow 'MODEL' Evaluation given/set
                        command.Parameters.AddWithValue("@Feedback", evaluation.feedback);
                        command.Parameters.AddWithValue("@evaluationID", evaluation.evaluationID);
                        int rows = command.ExecuteNonQuery();
                        command.ExecuteNonQuery();

                        if (rows == 0)
                        {
                            MessageBox.Show("No row was updated. Check EvaluationID value.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            }
        }

        public void DeleteEvaluation(int evaluationID) //Delete an evaluation by ID
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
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
            }
        }

        public void DeleteEvaluationWithStudentID(int studentID) //Delete an evaluation by student ID
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();
                    string sql = "Delete From Evaluations Where StudentID = @studentID";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@studentID", studentID);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            }
        }

        public void DeleteEvaluationWithSupervisorID(int supervisorID) //Delete an evaluation by supervisor ID
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();
                    string sql = "Delete From Evaluations Where SupervisorID = @supervisorID";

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

        private Evaluation getEvaluationFromReader(SqlDataReader reader) //Map data from reader to Evaluation object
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
