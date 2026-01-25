using MyFinance.Models;
using Npgsql;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Data.Common;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Documents;

namespace MyFinance.Repositories
{
    public class UserRepository
    {
        /// <summary>
        /// Validates the specified username and password against the user database.
        /// </summary>
        /// <remarks>Returns false if either parameter is null or empty, or if a database error occurs during
        /// validation.</remarks>
        /// <param name="username">The username to authenticate. Cannot be null or empty.</param>
        /// <param name="password">The password associated with the specified username. Cannot be null or empty.</param>
        /// <returns>true if the username and password combination is valid; otherwise, false.</returns>
        public bool ValidateLogin(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                return false;
            try
            {
                using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string hashedPasswort = HashPassword(password);

                    string query = @"SELECT COUNT(*) From usertable Where Username = @Username AND Password = @Password";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@Password", hashedPasswort);

                        long count = (long)cmd.ExecuteScalar();
                        return count > 0;
                    }
                }
            }
            catch (NpgsqlException sqlEx)
            {
                MessageBox.Show($"Datenbankfehler beim Login:\n{sqlEx.Message}", "SQL-Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }
        /// <summary>
        /// Creates a new user account with the specified username and password.
        /// </summary>
        /// <remarks>If the username already exists or if either parameter is invalid, the method returns false and
        /// displays a message to the user. The password is securely hashed before being stored in the database.</remarks>
        /// <param name="username">The username for the new user account. Cannot be null or empty. Must be unique within the user database.</param>
        /// <param name="password">The password for the new user account. Cannot be null or empty.</param>
        /// <returns>true if the user account was created successfully; otherwise, false.</returns>
        public bool CreateUser(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Benutzername und Passwort sind erforderlich!", "Validierungsfehler", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            try
            {
                using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    string checkQuery = "SELECT COUNT(*) FROM usertable Where Username = @Username";
                    using (NpgsqlCommand checkcmd = new NpgsqlCommand(checkQuery, conn))
                    {
                        checkcmd.Parameters.AddWithValue("@Username", username);
                        long exists = (long)checkcmd.ExecuteScalar();

                        if (exists > 0)
                        {
                            MessageBox.Show("BenutzerName bereits vergeben!", "Fehler", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return false;
                        }
                    }

                    string hashedPassword = HashPassword(password);
                    string insertQuery = @"INSERT INTO UserTable(Username, Password, registered_since) VALUES (@username, @password, @registered_since)";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", hashedPassword);
                        cmd.Parameters.AddWithValue("@registered_since", DateTime.Now);

                        int rowsaffected = cmd.ExecuteNonQuery();

                        return rowsaffected > 0;
                    }
                }
            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show($"Datenbankfehler beim Erstellen des Benutzers:\n{ex.Message}", "SQL-Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Datenbankfehler beim Erstellen des Benutzers:\n{ex.Message}", "SQL-Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }
        /// <summary>
        /// Retrieves a user by their username.
        /// </summary>
        /// <param name="username">The username of the user to retrieve. Cannot be null or empty.</param>
        /// <returns>A User object representing the user with the specified username, or null if no such user exists.</returns>
        /// <exception cref="Exception">Thrown if an error occurs while retrieving the user from the database.</exception>
        public User GetUserByName(string username)
        {
            try
            {
                using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    string query = @"SELECT u.user_id, u.username, u.registered_since, l.login_timestamp
									FROM usertable u
									LEFT JOIN login_history l
										ON l.userid = u.user_id
									   AND l.login_timestamp = (
										   SELECT MAX(login_timestamp)
										   FROM login_history
										   WHERE userid = u.user_id
									   )
									WHERE u.username = @username
									;";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);

                        using (NpgsqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new User
                                {
                                    UserID = reader.GetInt32(0),
                                    UserName = reader.GetString(1),
                                    RegisteredSince = reader.GetDateTime(2),
                                    LastLogin = reader.IsDBNull(3)
                                                ? DateTime.MinValue
                                                : reader.GetDateTime(3)
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Fehler beim abrufen des Benutzers: " + ex.Message);
            }
            return null;
        }
        /// <summary>
        /// Attempts to change the password for the specified user, verifying the current password before updating to the new
        /// password.
        /// </summary>
        /// <remarks>If the current password does not match or the user is not found, the password is not changed and
        /// the method returns false. This method displays an error message if an exception occurs during the
        /// operation.</remarks>
        /// <param name="userid">The unique identifier of the user whose password is to be changed.</param>
        /// <param name="oldPassword">The current password of the user. Used to verify the user's identity before allowing the password change.</param>
        /// <param name="newPassword">The new password to set for the user. This value will replace the existing password if the current password is
        /// verified.</param>
        /// <returns>true if the password was successfully changed; otherwise, false.</returns>
        public bool ChangePassword(int userid, string oldPassword, string newPassword)
        {
            try
            {
                using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string checkQuery = @"SELECT COUNT(*) From usertable WHERE user_id = @userid and password=@oldpassword";

                    using (NpgsqlCommand checkcmd = new NpgsqlCommand(checkQuery, conn))
                    {
                        checkcmd.Parameters.AddWithValue("@user_id", userid);
                        checkcmd.Parameters.AddWithValue("@oldpassword", oldPassword);

                        long count = (long)checkcmd.ExecuteScalar();

                        if (count == 0)
                        {
                            throw new InvalidOperationException("Altes Passwort ist falsch oder User nicht gefunden");
                        }
                    }

                    string updatequery = @"UPDATE USertable SET password=@newpassword WHERE user_id=@userid";

                    using (NpgsqlCommand updateCmd = new NpgsqlCommand(updatequery, conn))
                    {
                        updateCmd.Parameters.AddWithValue("@userid", userid);
                        updateCmd.Parameters.AddWithValue("@newpassword", newPassword);

                        int rowsaffected = updateCmd.ExecuteNonQuery();
                        return rowsaffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Fehler beim ändern des Passworts: {ex.Message}");
            }
        }
        /// <summary>
        /// Deletes the user with the specified user ID from the database.
        /// </summary>
        /// <param name="userid">The unique identifier of the user to delete.</param>
        /// <returns>true if the user was successfully deleted; otherwise, false.</returns>
        public bool DeleteUser(int userid)
        {
            try
            {
                using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    using (NpgsqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                           
                            string deleteLoginHistory = "DELETE FROM login_history WHERE userid = @user_id";
                            using (NpgsqlCommand cmd = new NpgsqlCommand(deleteLoginHistory, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@user_id", userid);
                                cmd.ExecuteNonQuery();
                            }

                            
                            string deleteBuchungen = "DELETE FROM buchung WHERE user_id = @user_id";
                            using (NpgsqlCommand cmd = new NpgsqlCommand(deleteBuchungen, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@user_id", userid);
                                cmd.ExecuteNonQuery();
                            }

                           
                            string deleteSparziele = "DELETE FROM sparziele WHERE user_id = @user_id";
                            using (NpgsqlCommand cmd = new NpgsqlCommand(deleteSparziele, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@user_id", userid);
                                cmd.ExecuteNonQuery();
                            }

                            
                            string deleteUser = "DELETE FROM usertable WHERE user_id = @user_id";
                            using (NpgsqlCommand cmd = new NpgsqlCommand(deleteUser, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@user_id", userid);
                                int rowsAffected = cmd.ExecuteNonQuery();

                                if (rowsAffected > 0)
                                {
                                    transaction.Commit();
                                    return true;
                                }
                                else
                                {
                                    transaction.Rollback();
                                    return false;
                                }
                            }
                        }
                        catch (Exception)
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Fehler beim Löschen des Benutzers: {ex.Message}");
            }
        }
        public List<DateTime> GetAllLoginsByUserId(int userId, NpgsqlConnection conn)
        {
            List<DateTime> loginDates = new List<DateTime>();
            try
            {
                using (conn)
                {
                    conn.Open();
                    string query = "select login_timestamp from login_history where userid=@userid order by login_timestamp desc";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userid", userId);
                        using (NpgsqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                loginDates.Add(reader.GetDateTime(0));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Fehler beim Abrufen der Login-Daten: {ex.Message}");
            }
            return loginDates;
        }
        public void Log_LoginDateTimeByUserId(int userId, NpgsqlConnection conn)
        {
            try
            {
                using (conn)
                {
                    conn.Open();
                    string query = "insert into login_history(login_timestamp,userid) values (@login_timestamp,@userid)";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@login_timestamp", DateTime.Now);
                        cmd.Parameters.AddWithValue("@userid", userId);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Fehler beim Protokollieren des Login-Zeitpunkts: {ex.Message}");
            }
        }
        /// <summary>
        /// Determines whether a user with the specified username exists in the database.
        /// </summary>
        /// <remarks>If the username already exists, a warning message is displayed to the user. The method disposes
        /// the provided connection regardless of its initial state.</remarks>
        /// <param name="username">The username to check for existence in the user table. Cannot be null.</param>
        /// <param name="conn">An open or closed NpgsqlConnection to the database. The connection will be opened and disposed by this method.</param>
        /// <returns>true if the username does not exist in the database; otherwise, false.</returns>
        private bool UserExists(string username, NpgsqlConnection conn)
        {
            using (conn)
            {
                conn.Open();

                string checkQuery = "SELECT COUNT(*) FROM usertable Where Username = @Username";
                using (NpgsqlCommand checkcmd = new NpgsqlCommand(checkQuery, conn))
                {
                    checkcmd.Parameters.AddWithValue("@Username", username);
                    long exists = (long)checkcmd.ExecuteScalar();

                    if (exists > 0)
                    {
                        throw new Exception("BenutzerName bereits vergeben!");
                    }
                }
            }
            return true;
        }
        /// <summary>
        /// Computes a SHA-256 hash of the specified password and returns the result as a Base64-encoded string.
        /// </summary>
        /// <remarks>The returned hash is suitable for storage or comparison, but should not be used as a password
        /// hash in production systems without additional security measures such as salting and key stretching.</remarks>
        /// <param name="password">The password to hash. Cannot be null or empty.</param>
        /// <returns>A Base64-encoded string representing the SHA-256 hash of the password.</returns>
        /// <exception cref="ArgumentException">Thrown if the password is null or empty.</exception>
        private string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("Passwort darf nicht Leer sein!");
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                byte[] hash = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }
    }
}