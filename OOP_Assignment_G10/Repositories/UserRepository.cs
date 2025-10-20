using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using OOP_Assignment_G10.Models;

namespace OOP_Assignment_G10.Repositories
{
    partial class Repository
    {
        public List<User> GetUsers()
        {
            var users = new List<User>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = "SELECT * FROM Users";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                User user = new User();
                                if (reader.IsDBNull(0))
                                    user.userID = "";
                                else
                                    user.userID = reader.GetString(0);
                                if (reader.IsDBNull(1))
                                    user.name = "";
                                else
                                    user.name = reader.GetString(1);
                                if (reader.IsDBNull(2))
                                    user.password = "";
                                else
                                    user.password = reader.GetString(2);
                                if (reader.IsDBNull(3))
                                    user.contact = "";
                                else
                                    user.contact = reader.GetString(3);
                                if (reader.IsDBNull(4))
                                    user.role = "";
                                else
                                    user.role = reader.GetString(4);

                                users.Add(user);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            }

            return users;
        }

        public User GetUser(string id)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = "SELECT * FROM Users WHERE UserID = @id";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                User user = new User();
                                if (reader.IsDBNull(0))
                                    user.userID = "";
                                else
                                    user.userID = reader.GetString(0);
                                if (reader.IsDBNull(1))
                                    user.name = "";
                                else
                                    user.name = reader.GetString(1);
                                if (reader.IsDBNull(2))
                                    user.password = "";
                                else
                                    user.password = reader.GetString(2);
                                if (reader.IsDBNull(3))
                                    user.contact = "";
                                else
                                    user.contact = reader.GetString(3);
                                if (reader.IsDBNull(4))
                                    user.role = "";
                                else
                                    user.role = reader.GetString(4);

                                return user;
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

        public void CreateUser(User user)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "INSERT INTO Users " +
                                 "(UserID, Name, Password, Contact, Role) " +
                                 "VALUES (@userID, @name, @password, @contact, @role)";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@userID", user.userID);
                        command.Parameters.AddWithValue("@name", user.name);
                        command.Parameters.AddWithValue("@password", user.password);
                        command.Parameters.AddWithValue("@contact", user.contact);
                        command.Parameters.AddWithValue("@role", user.role);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            }
        }
    }
}
