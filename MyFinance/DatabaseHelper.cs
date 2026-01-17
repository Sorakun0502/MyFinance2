using Npgsql;
using System;
using System.Windows;

namespace MyFinance.Repositories
{
	static class DatabaseHelper
	{
		private static readonly string ConnectionString = "Host=aws-1-eu-west-1.pooler.supabase.com;Database=postgres;Username=postgres.kwcqjsulounnrkzovcot;Password=Myfinancedb123;SSL Mode=Require;Trust Server Certificate=true;Timeout=30;";
		
		public static NpgsqlConnection GetConnection()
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
	}
}
