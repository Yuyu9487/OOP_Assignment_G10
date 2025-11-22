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
        public List<User> GetUsers() //Get all users
        {
            List<User> users = new List<User>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();

                    string sql = "SELECT * FROM Users";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                User user = getUserFromReader(reader);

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

        public List<User> GetUsers(string nameFilter, string role = null) //Get users with name filter and optional role filter
        {
            List<User> users = new List<User>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();

                    string sql = "SELECT * FROM Users WHERE [Name] like @name";
                    if (role != null) sql += " AND [Role] = @role";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@name", "%" + nameFilter + "%");
                        if (role != null) command.Parameters.AddWithValue("@role", role);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                User user = getUserFromReader(reader);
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

        public List<User> GetUsersforName(string nameFilter, string role = null) //Get users with name filter and optional role filter
        {
            List<User> users = new List<User>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();

                    string sql = "SELECT * FROM Users WHERE [Name] like @name";
                    if (role != null) sql += " AND [Role] = @role";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@name", "%" + nameFilter + "%");
                        if (role != null) command.Parameters.AddWithValue("@role", role);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                User user = getUserFromReader(reader);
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

        public List<User> GetUsersFormStudentsWithHasSupervisor(bool hasSupervisor, string nameFilter = null)
        {
            List<User> users = new List<User>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();

                    string sql = "SELECT u.UserID, u.Name, u.Email, u.Password, u.Contact, u.Role FROM Users u Left Join Students s On u.UserID = s.UserID Where u.Role = 'Student' AND";
                    if (hasSupervisor) sql += " s.SupervisorID is not null";
                    else sql += " s.SupervisorID is null";
                    if (nameFilter != null) sql += " AND u.Name like @nameFilter";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        if (nameFilter != null) command.Parameters.AddWithValue("@nameFilter", $"%{nameFilter}%");
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                User user = getUserFromReader(reader);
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

        public List<User> GetUsersFormHRWithCompanyID(int companyID ,string nameFilter = null)
        {
            List<User> users = new List<User>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();

                    string sql = "SELECT u.UserID, u.Name, u.Email, u.Password, u.Contact, u.Role FROM HumanResources h Left Join Companies c On h.CompanyID = c.CompanyID Left Join Users u On u.UserID = h.UserID WHERE c.CompanyID = @companyID";
                    if (nameFilter != null) sql += " AND u.Name like @nameFilter";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@companyID", companyID);
                        if (nameFilter != null) command.Parameters.AddWithValue("@nameFilter", $"%{nameFilter}%");
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                User user = getUserFromReader(reader);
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

        public User GetUserWithName(string name)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = "SELECT * FROM Users WHERE Name = @name";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@name", name);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                return getUserFromReader(reader);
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
        public User GetUser(int id) //Get user by ID
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();

                    string sql = "SELECT * FROM Users WHERE UserID = @id";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                return getUserFromReader(reader);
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

        public User GetUser(string email, string password) //Get user by email and password (for login)
        {
            string hashedPassword = passwordHashing(password);
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();

                    string sql = "SELECT * FROM Users WHERE Email = @email AND [Password] = @password";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@email", email);
                        command.Parameters.AddWithValue("@password", hashedPassword);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                return getUserFromReader(reader);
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
        public User CheckRepeatingEmail(string email, int userID = 0) //Check if email already exists
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();

                    string sql = "SELECT * FROM Users WHERE Email = @email";
                    if (userID != 0) sql += " AND UserID != @userID";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@email", email);
                        if (userID != 0) command.Parameters.AddWithValue("@userID", userID); ;
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                return getUserFromReader(reader);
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
        public void CreateUser(User user)//Create a new user
        {
            string hashedPassword = passwordHashing(user.password);
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();
                    string sql = "INSERT INTO Users " +
                                 "(Name, Email, Password, Contact, Role) " +
                                 "VALUES (@name, @email, @password, @contact, @role)";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@name", user.name);
                        command.Parameters.AddWithValue("@email", user.email);
                        command.Parameters.AddWithValue("@password", hashedPassword);
                        if (user.contact == null)
                            command.Parameters.AddWithValue("@contact", DBNull.Value);
                        else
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

        public bool UpdateUser(User user)//Update user details without changing password
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();
                    string sql = "Update Users Set [Name] = @name, [Email] = @email, [Contact] = @contact Where UserID = @userID";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@name", user.name);
                        command.Parameters.AddWithValue("@email", user.email);
                        command.Parameters.AddWithValue("@contact", user.contact);
                        command.Parameters.AddWithValue("@userID", user.userID);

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

        public bool UpdateUserWithPassword(User user) //Update user details including password
        {
            string hashedPassword = passwordHashing(user.password);
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();
                    string sql = "Update Users Set [Name] = @name, [Email] = @email, [Password] = @password, [Contact] = @contact Where UserID = @userID";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@name", user.name);
                        command.Parameters.AddWithValue("@email", user.email);
                        command.Parameters.AddWithValue("@password", hashedPassword);
                        command.Parameters.AddWithValue("@contact", user.contact);
                        command.Parameters.AddWithValue("@userID", user.userID);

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

        public bool UpdateUserPassword(int userID, string password) //Update only user password
        {
            string hashedPassword = passwordHashing(password);
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();
                    string sql = "Update Users Set [Password] = @password Where UserID = @userID";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@password", hashedPassword);
                        command.Parameters.AddWithValue("@userID", userID);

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

        public bool DeleteUser(int userID) //Delete user by ID
        {
            try
            {
                User user = GetUser(userID);
                if (user == null) return false;

                // Delete all data that reference the user
                switch (user.role) {
                    case "Student":
                        DeleteStudent(userID);
                        break;
                    case "Supervisor":
                        DeleteSupervisor(userID);
                        break;
                    case "HR":
                        DeleteHumanResource(userID);
                        break;
                    default:
                        break;
                }

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (connection == null) connectionFail();
                    connection.Open();
                    string sql = "Delete From Users Where UserID = @userID";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@userID", userID);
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

        private User getUserFromReader(SqlDataReader reader) //Map data from SqlDataReader to User object
        {
            User user = new User();
            user.userID = reader.GetInt32(0);
            if (reader.IsDBNull(1))
                user.name = "";
            else
                user.name = reader.GetString(1);
            if (reader.IsDBNull(2))
                user.email = "";
            else
                user.email = reader.GetString(2);
            if (reader.IsDBNull(3))
                user.password = "";
            else
                user.password = reader.GetString(3);
            if (reader.IsDBNull(4))
                user.contact = "";
            else
                user.contact = reader.GetString(4);
            if (reader.IsDBNull(5))
                user.role = "";
            else
                user.role = reader.GetString(5);

            return user;
        }
    }
}
