using FelvételiRendszer.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FelvételiRendszer.Data
{
    internal class UserRepository
    {
        public bool UsernameExists(string username)
        {
            using (MySqlConnection connection = Database.GetConnection())
            {
                connection.Open();

                string query = "SELECT COUNT(*) FROM felhasznalo WHERE nev = @username";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@username", username);
                    int count = Convert.ToInt32(command.ExecuteScalar());

                    return count > 0;
                }
            }
        }

        public bool EmailExists(string email)
        {
            using (MySqlConnection connection = Database.GetConnection())
            {
                connection.Open();

                string query = "SELECT COUNT(*) FROM felhasznalo WHERE email = @email";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@email", email);

                    int count = Convert.ToInt32(command.ExecuteScalar());

                    return count > 0;
                }
            }
        }

        public bool MobileExists(string mobile)
        {
            using (MySqlConnection connection = Database.GetConnection())
            {
                connection.Open();

                string query = "SELECT COUNT(*) FROM felhasznalo WHERE telefonszam = @mobile";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@mobile", mobile);

                    int count = Convert.ToInt32(command.ExecuteScalar());

                    return count > 0;
                }
            }
        }

        
        /*******  ONLY FOR TERSTING  *******/
        /*******/
        public void RegisterUser(string username, string email, string password, string mobile)
        {
            string passwordHash = PasswordHasher.HashPassword(password);

            using (MySqlConnection connection = Database.GetConnection())
            {
                connection.Open();

                string query = @"
                    INSERT INTO felhasznalo (nev, email, jelszo_hash, telefonszam, etterem, jogkor, interjuztathat)
                    VALUES (@username, @email, @passwordHash, @mobile, 'F2', 'etteremvezeto', 1)
                ";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@username", username);
                    command.Parameters.AddWithValue("@email", email);
                    command.Parameters.AddWithValue("@passwordHash", passwordHash);
                    command.Parameters.AddWithValue("@mobile", mobile);

                    command.ExecuteNonQuery();
                }
            }
        }
        /*******/
        /*******  ONLY FOR TERSTING  *******/


        public User GetUserByUsernameOrEmail(string loginText)
        {
            using (MySqlConnection connection = Database.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT id, nev, email, jelszo_hash, telefonszam, etterem, jogkor, interjuztathat
                    FROM felhasznalo
                    WHERE nev = @loginText OR email = @loginText
                    LIMIT 1
                ";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@loginText", loginText);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            User user = new User();

                            user.id = Convert.ToInt32(reader["id"]);
                            user.username = reader["nev"].ToString();
                            user.email = reader["email"].ToString();
                            user.passwordHash = reader["jelszo_hash"].ToString();
                            user.mobile = reader["telefonszam"].ToString();
                            user.etterem = reader["etterem"].ToString();
                            user.jogkor = reader["jogkor"].ToString();
                            user.interjuztathat = Convert.ToBoolean(reader["interjuztathat"]);

                            return user;
                        }
                    }
                }
            }

            return null;
        }

        public User Login(string loginText, string password)
        {
            User user = GetUserByUsernameOrEmail(loginText);

            if (user == null)
            {
                return null;
            }

            bool passwordCorrect = PasswordHasher.VerifyPassword(password, user.passwordHash);

            if (passwordCorrect == false)
            {
                return null;
            }

            return user;
        }
    }
}
