using Npgsql;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

// Aliase gegen Namenskonflikte
using SupabaseClient = Supabase.Client;
using StorageFile = Supabase.Storage.FileObject;

namespace MyFinance.Repositories
{
    internal class ProfilePicturesRepository
    {
        private const string BUCKET_NAME = "profile-pictures";

        public async Task<string> UploadProfilePicture(int userId, string filePath)
        {
            try
            {
                // Datei prüfen
                if (!File.Exists(filePath))
                    throw new FileNotFoundException("Die angegebene Datei wurde nicht gefunden.", filePath);

                string extension = Path.GetExtension(filePath).ToLower();
                string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };

                if (Array.IndexOf(allowedExtensions, extension) == -1)
                    throw new InvalidOperationException("Nur Bilddateien sind erlaubt (.jpg, .jpeg, .png, .gif, .bmp).");

                FileInfo fileInfo = new FileInfo(filePath);
                if (fileInfo.Length > 5 * 1024 * 1024)
                    throw new InvalidOperationException("Die Datei darf maximal 5MB groß sein.");

                // Supabase Client holen
                SupabaseClient client = await SupaBaseHelper.GetClient();

                string fileName = $"{userId}_{DateTime.UtcNow.Ticks}{extension}";
                string storagePath = $"{userId}/{fileName}";

                // Alte Bilder löschen
                await DeleteOldProfilePicture(userId);

                // Datei hochladen
                byte[] fileBytes = File.ReadAllBytes(filePath);

                await client.Storage
                    .From(BUCKET_NAME)
                    .Upload(fileBytes, storagePath);

                // Öffentliche URL holen
                string publicUrl = client.Storage
                    .From(BUCKET_NAME)
                    .GetPublicUrl(storagePath);

                // URL speichern
                await SaveProfilePictureUrl(userId, publicUrl);

                return publicUrl;
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Fehler beim Hochladen des Profilbildes: {ex.Message}", ex);
            }
        }

        private async Task DeleteOldProfilePicture(int userId)
        {
            try
            {
                SupabaseClient client = await SupaBaseHelper.GetClient();

                IReadOnlyList<StorageFile> files = await client.Storage
                    .From(BUCKET_NAME)
                    .List($"{userId}");

                foreach (StorageFile file in files)
                {
                    await client.Storage
                        .From(BUCKET_NAME)
                        .Remove($"{userId}/{file.Name}");

                }
            }
            catch
            {
                // Fehler beim Löschen ignorieren
            }
        }

        private async Task SaveProfilePictureUrl(int userId, string url)
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    await conn.OpenAsync();

                    string query = @"UPDATE usertable
                                     SET profile_picture_url = @url
                                     WHERE user_id = @userId";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@url", url);
                        cmd.Parameters.AddWithValue("@userId", userId);

                        await cmd.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Fehler beim Speichern der Profilbild-URL in der Datenbank: {ex.Message}", ex);
            }
        }

        public async Task<string> GetProfilePictureUrl(int userId)
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    await conn.OpenAsync();

                    string query = @"SELECT profile_picture_url
                                     FROM usertable
                                     WHERE user_id = @userId";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", userId);

                        object result = await cmd.ExecuteScalarAsync();

                        return result != null && result != DBNull.Value
                            ? result.ToString()
                            : null;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Fehler beim Abrufen der Profilbild-URL aus der Datenbank: {ex.Message}", ex);
            }
        }
    }
}
