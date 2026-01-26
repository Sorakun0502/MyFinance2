using Npgsql;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;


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
               
                if (!File.Exists(filePath))
                    throw new FileNotFoundException("Die angegebene Datei wurde nicht gefunden.", filePath);

                string extension = Path.GetExtension(filePath).ToLower();
                string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };

                if (Array.IndexOf(allowedExtensions, extension) == -1)
                    throw new InvalidOperationException("Nur Bilddateien sind erlaubt (.jpg, .jpeg, .png, .gif, .bmp).");

                FileInfo fileInfo = new FileInfo(filePath);
                if (fileInfo.Length > 5 * 1024 * 1024)
                    throw new InvalidOperationException("Die Datei darf maximal 5MB groß sein.");

                
                SupabaseClient client = await SupaBaseHelper.GetClient();

                string fileName = $"avatar{extension}";
                string storagePath = $"{userId}/{fileName}";

                
                await DeleteOldProfilePicture(userId);

                
                byte[] fileBytes = File.ReadAllBytes(filePath);

                await client.Storage
                    .From(BUCKET_NAME)
                    .Upload(fileBytes, storagePath, new Supabase.Storage.FileOptions
                    {
                        CacheControl = "3600",
                        Upsert = true
                    });

                
                await SaveProfilePicturePath(userId, storagePath);

                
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

                
                IReadOnlyList<StorageFile> files = await client.Storage
                    .From(BUCKET_NAME)
                    .List($"{userId}");

                
                foreach (StorageFile file in files)
                {
                    try
                    {
                        await client.Storage
                            .From(BUCKET_NAME)
                            .Remove($"{userId}/{file.Name}");
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine(
                            $"Fehler beim Löschen von {file.Name}: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Fehler beim Löschen alter Profilbilder für User {userId}: {ex.Message}");
            }
        }

        private async Task SaveProfilePicturePath(int userId, string path)
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    await conn.OpenAsync();

                    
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

        
        public async Task<string> GetProfilePictureUrl(int userId)
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    await conn.OpenAsync();

                    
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

        
        private async Task<string> GetSignedUrl(string path)
        {
            try
            {
                SupabaseClient client = await SupaBaseHelper.GetClient();

                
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