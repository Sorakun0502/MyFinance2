using Npgsql;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Windows;

namespace MyFinance
{
	static class Login_DatabaseHelper
	{

		private static string ConnectionString = "Host=aws-1-eu-west-1.pooler.supabase.com;Database=postgres;Username=postgres.kwcqjsulounnrkzovcot;Password=Myfinancedb123;SSL Mode=Require;Trust Server Certificate=true;Timeout=30;";

		private static NpgsqlConnection GetConnection()
		{
			return new NpgsqlConnection(ConnectionString);
		}
		public static bool TestConnection()
		{
			try
			{
				MessageBox.Show("Starte Verbindungstest...", "Info");

				string connStr = "Host=aws-1-eu-west-1.pooler.supabase.com;Database=postgres;Username=postgres.kwcqjsulounnrkzovcot;Password=Myfinancedb123;SSL Mode=Require;Trust Server Certificate=true;Timeout=30;";

				using (NpgsqlConnection conn = new NpgsqlConnection(connStr))
				{
					conn.Open();

					MessageBox.Show($"✅ Verbindung erfolgreich!\n\nHost: {conn.Host}\nPort: {conn.Port}\nDatabase: {conn.Database}\nServer Version: {conn.ServerVersion}",
								   "Erfolg!",
								   MessageBoxButton.OK,
								   MessageBoxImage.Information);

					return true;
				}
			}
			catch (Exception ex)
			{
				// Detaillierte Fehlerinformation
				string errorDetails = $"Typ: {ex.GetType().Name}\n\nMessage: {ex.Message}";

				if (ex.InnerException != null)
				{
					errorDetails += $"\n\nInner Exception:\nTyp: {ex.InnerException.GetType().Name}\nMessage: {ex.InnerException.Message}";
				}

				MessageBox.Show($"❌ Verbindung fehlgeschlagen:\n\n{errorDetails}",
							   "Fehler",
							   MessageBoxButton.OK,
							   MessageBoxImage.Error);
				return false;
			}
		}
		public static bool TestConnection1()
		{
			try
			{
				using (NpgsqlConnection conn = GetConnection())
				{
					conn.Open();
					return conn.State == System.Data.ConnectionState.Open;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Datenbankverbindung fehlegschlagen:\n{ex.Message}",
								"Datenbankfehler", MessageBoxButton.OK, MessageBoxImage.Error);
				return false;
			}
		}
		public static bool ValidateLogin(string username, string password)
		{
			if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
				return false;
			try
			{
				using (NpgsqlConnection conn = GetConnection())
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
		public static bool CreateUser(string username, string password)
		{
			if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
			{
				MessageBox.Show("Benutzername und Passwort sind erforderlich!", "Validierungsfehler", MessageBoxButton.OK, MessageBoxImage.Warning);
				return false;
			}
			try
			{
				using (NpgsqlConnection conn = GetConnection())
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
					string insertQuery = @"INSERT INTO UserTable(Username, Password) VALUES (@username, @password)";

					using (NpgsqlCommand cmd = new NpgsqlCommand(insertQuery, conn))
					{
						cmd.Parameters.AddWithValue("@username", username);
						cmd.Parameters.AddWithValue("@password", hashedPassword);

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
		public static string HashPassword(string password)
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
		public static void InitializeDatabase()
		{
			try
			{
				using (NpgsqlConnection conn = GetConnection())
				{
					conn.Open();

					string createTableQuery = @"
                        IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
                        BEGIN
                            CREATE TABLE Users (
                                UserId INT PRIMARY KEY IDENTITY(1,1),
                                Username NVARCHAR(50) NOT NULL UNIQUE,
                                Password NVARCHAR(255) NOT NULL,
                            );
                        END";

					using (NpgsqlCommand cmd = new NpgsqlCommand(createTableQuery, conn))
					{
						cmd.ExecuteNonQuery();
					}

					MessageBox.Show("Datenbank erfolgreich initialisiert!",
								   "Erfolg",
								   MessageBoxButton.OK,
								   MessageBoxImage.Information);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Fehler beim Initialisieren der Datenbank:\n{ex.Message}",
							   "Fehler",
							   MessageBoxButton.OK,
							   MessageBoxImage.Error);
			}
		}

	}
}