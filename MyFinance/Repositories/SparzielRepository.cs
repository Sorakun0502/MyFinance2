using MyFinance.Models;
using Npgsql;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace MyFinance.Repositories
{
    /// <summary>
    /// Repository für die Verwaltung von Sparzielen in der Datenbank.
    /// Enthält alle Datenbankoperationen für Sparziele.
    /// </summary>
    public class SparzielRepository
    {
        /// <summary>
        /// Erstellt ein neues Sparziel für den angegebenen Benutzer.
        /// </summary>
        /// <param name="userId">Die Id des Benutzers, dem das Sparziel gehört</param>
        /// <param name="bezeichnung">Der Name/Bezeichnung des Sparziels</param>
        /// <param name="zielbetrag">Der Zielbetrag, der erreicht werden soll</param>
        /// <returns>Die ID des neu erstellten Sparziels, oder -1 bei Fehler</returns>
        /// <exception cref="ArgumentException">Wird geworfen wenn Bezeichnung leer ist oder Betrag <= 0</exception>
        public long AddSparziel(long userid, string bezeichnung, decimal zielbetrag)
        {
            // 1. Validierung: Prüfe ob die eingegebenen Werte gültig sind
            if (string.IsNullOrWhiteSpace(bezeichnung))
                throw new ArgumentException("Die Bezeichnung des Sparziels darf nicht leer sein.");

            if (zielbetrag <= 0)
                throw new ArgumentException("Der Zielbetrag muss größer als 0 sein.");

            try
            {
                // 2. Datenbankverbindung: Holt eine Verbindung zur Datenbank
                using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    // 3. SQL-Query: Definiert die SQL Anweisung
                    // RETURNING SZ_ID gibt uns die ID des neu eingefügten Datensatzes zurück.
                    string query = @"INSERT INTO sparziele (""Bezeichnung"", ""Betrag"", user_id, erstellt_am)
                                   VALUES (@bezeichnung, @betrag, @user_id, @erstellt_am)
                                   RETURNING ""SZ_ID""";

                    // 4. Command: Erstellt das SQL-Command Objekt
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        // 5. PARAMETER: Fügt die Parameter hinzu (schützt vor SQL_Injection)
                        cmd.Parameters.AddWithValue("@bezeichnung", bezeichnung);
                        cmd.Parameters.AddWithValue("@betrag", zielbetrag);
                        cmd.Parameters.AddWithValue("@user_id", userid);
                        cmd.Parameters.AddWithValue("@erstellt_am", DateTime.UtcNow);

                        // 6. Ausführung: Führt die Query aus und holt die neue ID
                        object result = cmd.ExecuteScalar();
                        return Convert.ToInt64(result);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Fehler beim Erstellen des Sparziels: " + ex.Message, ex);
            }
        }

        /// <summary>
        /// Ruft alle Sparziele eines bestimmten Benutzers ab.
        /// Wichtig: der "aktuell" Wert wird aus den Buchungen berechnet.
        /// </summary>
        /// <param name="userId">Die ID des Benutzers</param>
        /// <returns>Liste aller Sparziele des Benutzers mit berechnetem aktuellen Betrag</returns>
        public List<Sparziel> GetSparzielByUser(long userid)
        {
            List<Sparziel> sparziele = new List<Sparziel>();

            try
            {
                using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    // Dieses Query berechnet den aktuellen Betrag aus den Buchungen
                    // COALESCE gibt 0 zurück wenn keine Buchungen vorhanden sind
                    string query = @"
                        SELECT
                            s.""SZ_ID"",
                            s.""Bezeichnung"",
                            s.""Betrag"",
                            s.""user_id"",
                            COALESCE(SUM(b.betrag), 0) as aktueller_betrag
                        FROM sparziele s
                        LEFT JOIN buchung b ON s.""SZ_ID"" = b.sz_id
                        WHERE s.user_id = @user_id
                        GROUP BY s.""SZ_ID"", s.""Bezeichnung"", s.""Betrag"", s.""user_id""
                        ORDER BY s.""SZ_ID"" DESC";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@user_id", userid);

                        // DataReader: Liest die Ergebnisse Zeile für Zeile
                        using (NpgsqlDataReader reader = cmd.ExecuteReader())
                        {
                            // Solange es noch Zeilen gibt
                            while (reader.Read())
                            {
                                // Erstellt ein neues Sparziel-Objekt und füllt es mit Daten
                                Sparziel sparziel = new Sparziel
                                {
                                    SZ_ID = reader.GetInt64(reader.GetOrdinal("SZ_ID")),
                                    Bezeichnung = reader.GetString(reader.GetOrdinal("Bezeichnung")),
                                    Betrag = reader.GetDecimal(reader.GetOrdinal("Betrag")),
                                    Aktuell = reader.GetDecimal(reader.GetOrdinal("aktueller_betrag")),
                                    User_ID = reader.GetInt64(reader.GetOrdinal("user_id"))
                                };

                                sparziele.Add(sparziel);
                            }
                        }
                    }
                }
                return sparziele;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Fehler beim Abrufen der Sparziele: " + ex.Message, ex);
            }
        }

        /// <summary>
        /// Aktualisiert die Bezeichnung und den Zielbetrag eines Sparziels.
        /// </summary>
        /// <param name="sparzielId">Die ID des zu aktualisierenden Sparziels</param>
        /// <param name="neueBezeichnung">Die neue Bezeichnung</param>
        /// <param name="neuerZielbetrag">Der neue Zielbetrag</param>
        /// <returns>True wenn erfolgreich sonst False</returns>
        public bool UpdateSparziel(long sparzielId, string neueBezeichnung, decimal neuerZielbetrag)
        {
            // Validierung
            if (string.IsNullOrWhiteSpace(neueBezeichnung))
                throw new ArgumentException("Die Bezeichnung darf nicht leer sein.");

            if (neuerZielbetrag <= 0)
                throw new ArgumentException("Der Zielbetrag muss größer als 0 sein.");

            try
            {
                using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    string query = @"UPDATE sparziele
                                   SET ""Bezeichnung"" = @bezeichnung, ""Betrag"" = @betrag
                                   WHERE ""SZ_ID"" = @sz_id";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@bezeichnung", neueBezeichnung);
                        cmd.Parameters.AddWithValue("@betrag", neuerZielbetrag);
                        cmd.Parameters.AddWithValue("@sz_id", sparzielId);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Fehler beim Aktualisieren des Sparziels: " + ex.Message, ex);
            }
        }

        /// <summary>
        /// Löscht ein Sparziel aus der Datenbank
        /// </summary>
        /// <param name="sparzielId">Die ID des zu löschenden Sparziels</param>
        /// <returns>True wenn erfolgreich gelöscht, sonst False</returns>
        public bool DeleteSparziel(long sparzielId)
        {
            try
            {
                using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    string query = @"DELETE FROM sparziele WHERE ""SZ_ID"" = @sz_id";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@sz_id", sparzielId);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Fehler beim Löschen des Sparziels: " + ex.Message, ex);
            }
        }

        /// <summary>
        /// Ruft das Erstellungsdatum eines Sparziels ab
        /// </summary>
        /// <param name="sparzielId">Die ID des Sparziels</param>
        /// <returns>Das Erstellungsdatum oder null falls nicht gefunden</returns>
        public DateTime? GetErstellungsdatum(long sparzielId)
        {
            try
            {
                using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    string query = @"SELECT erstellt_am FROM sparziele WHERE ""SZ_ID"" = @sz_id";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@sz_id", sparzielId);

                        object result = cmd.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            return Convert.ToDateTime(result);
                        }

                        return null;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Fehler beim Abrufen des Erstellungsdatums: " + ex.Message, ex);
            }
        }

        /// <summary>
        /// Ruft das Datum der letzten Einzahlung für ein Sparziel ab
        /// </summary>
        /// <param name="sparzielId">Die ID des Sparziels</param>
        /// <returns>Das Datum der letzten Einzahlung oder null falls keine Einzahlung vorhanden</returns>
        public DateTime? GetLetzteEinzahlung(long sparzielId)
        {
            try
            {
                using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    // Suche nach der letzten Buchung mit positivem Betrag (Einzahlung)
                    string query = @"SELECT MAX(datum) 
                                   FROM buchung 
                                   WHERE sz_id = @sz_id AND betrag > 0";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@sz_id", sparzielId);

                        object result = cmd.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            return Convert.ToDateTime(result);
                        }

                        return null;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Fehler beim Abrufen der letzten Einzahlung: " + ex.Message, ex);
            }
        }
    }
}