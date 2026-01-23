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

                string fileName = $"avatar{extension}";
                string storagePath = $"{userId}/{fileName}";

                // Alte Bilder löschen (optional, da wir überschreiben)
                await DeleteOldProfilePicture(userId);

                // Datei hochladen
                byte[] fileBytes = File.ReadAllBytes(filePath);

                await client.Storage
                    .From(BUCKET_NAME)
                    .Upload(fileBytes, storagePath, new Supabase.Storage.FileOptions
                    {
                        CacheControl = "3600",
                        Upsert = true
                    });

                // Speichere nur den Pfad, nicht die URL
                await SaveProfilePicturePath(userId, storagePath);

                // Gebe eine signierte URL zurück
                return await GetSignedUrl(storagePath);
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

                // Liste alle Dateien im Benutzerordner
                IReadOnlyList<StorageFile> files = await client.Storage
                    .From(BUCKET_NAME)
                    .List($"{userId}");

                // Lösche jede Datei
                foreach (StorageFile file in files)
                {
                    try
                    {
                        await client.Storage
                            .From(BUCKET_NAME)
                            .Remove($"{userId}/{file.Name}");
                    }
                    catch
                    {
                        // Fehler beim Löschen einzelner Dateien ignorieren
                    }
                }
            }
            catch
            {
                // Fehler beim Löschen ignorieren
            }
        }

        private async Task SaveProfilePicturePath(int userId, string path)
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    await conn.OpenAsync();

                    // Überprüfe, ob die Spalte existiert, wenn nicht, füge sie hinzu
                    string checkColumnQuery = @"
                        SELECT EXISTS (
                            SELECT FROM information_schema.columns 
                            WHERE table_name = 'usertable' 
                            AND column_name = 'profile_picture_path'
                        );";

                    using (var checkCmd = new NpgsqlCommand(checkColumnQuery, conn))
                    {
                        bool columnExists = (bool)await checkCmd.ExecuteScalarAsync();

                        if (!columnExists)
                        {
                            string addColumnQuery = @"
                                ALTER TABLE usertable 
                                ADD COLUMN profile_picture_path TEXT;";

                            using (var addCmd = new NpgsqlCommand(addColumnQuery, conn))
                            {
                                await addCmd.ExecuteNonQueryAsync();
                            }
                        }
                    }

                    // Jetzt den Pfad speichern
                    string query = @"
                        UPDATE usertable
                        SET profile_picture_path = @path
                        WHERE user_id = @userId";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@path", path);
                        cmd.Parameters.AddWithValue("@userId", userId);

                        await cmd.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Fehler beim Speichern des Profilbild-Pfads in der Datenbank: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Holt den Profilbild-Pfad aus der Datenbank und erstellt eine signierte URL
        /// </summary>
        public async Task<string> GetProfilePictureUrl(int userId)
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    await conn.OpenAsync();

                    // Überprüfe erst, ob die Spalte existiert
                    string checkColumnQuery = @"
                        SELECT EXISTS (
                            SELECT FROM information_schema.columns 
                            WHERE table_name = 'usertable' 
                            AND column_name = 'profile_picture_path'
                        );";

                    using (var checkCmd = new NpgsqlCommand(checkColumnQuery, conn))
                    {
                        bool columnExists = (bool)await checkCmd.ExecuteScalarAsync();

                        if (!columnExists)
                        {
                            return null;
                        }
                    }

                    // Hole den Pfad
                    string query = @"
                        SELECT profile_picture_path
                        FROM usertable
                        WHERE user_id = @userId";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", userId);

                        object result = await cmd.ExecuteScalarAsync();

                        if (result != null && result != DBNull.Value)
                        {
                            string path = result.ToString();
                            // Erstelle eine signierte URL mit 1 Stunde Gültigkeit
                            return await GetSignedUrl(path);
                        }

                        return null;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Fehler beim Abrufen der Profilbild-URL: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Erstellt eine signierte URL für den privaten Bucket
        /// Gültig für 1 Stunde (3600 Sekunden)
        /// </summary>
        private async Task<string> GetSignedUrl(string path)
        {
            try
            {
                SupabaseClient client = await SupaBaseHelper.GetClient();

                // Erstelle eine signierte URL mit 1 Stunde Gültigkeit
                string signedUrl = await client.Storage
                    .From(BUCKET_NAME)
                    .CreateSignedUrl(path, 3600); // 3600 Sekunden = 1 Stunde

                return signedUrl;
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Fehler beim Erstellen der signierten URL: {ex.Message}", ex);
            }
        }

        ///<summary>
        ///Löscht das Profilbild eines Benutzers komplett
        ///</summary>
        ///
        public async Task DeleteProfilePicture(int userId)
        {
            try
            {
                await DeleteOldProfilePicture(userId);

                using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
                {
                    await conn.OpenAsync();

                    string query = @"
                        UPDATE usertable
                        SET profile_picture_path = NULL
                        WHERE user_id = @userId";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", userId);
                        await cmd.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Fehler beim Löschen des Profilbildes: {ex.Message}", ex);
            }
        }
    }
}