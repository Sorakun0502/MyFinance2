using MyFinance.Models;
using Npgsql;
using System;
using System.Collections.Generic;

namespace MyFinance.Repositories
{
    /// <summary>
    /// Repository für die Verwaltung von Sparziel-Buchungen in der Datenbank
    /// </summary>
    public class BuchungSparzielRepository
    {
        /// <summary>
        /// Erstellt eine neue Buchung für ein Sparziel
        /// </summary>
        /// <param name="sparzielId">Die ID des Sparziels</param>
        /// <param name="betrag">Der Betrag (positiv für Einzahlung, negativ für Auszahlung)</param>
        /// <param name="notiz">Optional: Notiz zur Buchung</param>
        /// <returns>Die ID der neu erstellten Buchung</returns>
        public long AddBuchung(long sparzielId, decimal betrag, string notiz = "")
        {
            if (betrag == 0)
                throw new ArgumentException("Der Betrag darf nicht 0 sein.");

            try
            {
                using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    // Erst die user_id vom Sparziel holen
                    string getUserQuery = @"SELECT user_id FROM sparziele WHERE ""SZ_ID"" = @sz_id";
                    long userId;

                    using (NpgsqlCommand getUserCmd = new NpgsqlCommand(getUserQuery, conn))
                    {
                        getUserCmd.Parameters.AddWithValue("@sz_id", sparzielId);
                        object userResult = getUserCmd.ExecuteScalar();

                        if (userResult == null)
                            throw new InvalidOperationException("Sparziel nicht gefunden.");

                        userId = Convert.ToInt64(userResult);
                    }

                    // Sparziel-Bezeichnung holen für bessere Nachvollziehbarkeit
                    string getSparzielQuery = @"SELECT ""Bezeichnung"" FROM sparziele WHERE ""SZ_ID"" = @sz_id";
                    string sparzielName;

                    using (NpgsqlCommand getSparzielCmd = new NpgsqlCommand(getSparzielQuery, conn))
                    {
                        getSparzielCmd.Parameters.AddWithValue("@sz_id", sparzielId);
                        sparzielName = getSparzielCmd.ExecuteScalar()?.ToString() ?? "Sparziel";
                    }

                    // Buchung erstellen
                    string query = @"INSERT INTO buchung (sz_id, betrag, datum, notiz, user_id, sender_reciever)
                                   VALUES (@sz_id, @betrag, @datum, @notiz, @user_id, @sender_reciever)
                                   RETURNING b_id";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@sz_id", sparzielId);
                        cmd.Parameters.AddWithValue("@betrag", betrag);
                        cmd.Parameters.AddWithValue("@datum", DateTime.UtcNow);
                        cmd.Parameters.AddWithValue("@notiz", notiz ?? "");
                        cmd.Parameters.AddWithValue("@user_id", userId);
                        cmd.Parameters.AddWithValue("@sender_reciever", $"Sparziel: {sparzielName}");

                        object result = cmd.ExecuteScalar();
                        return Convert.ToInt64(result);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Fehler beim Erstellen der Buchung: " + ex.Message, ex);
            }
        }

        /// <summary>
        /// Holt alle Buchungen eines bestimmten Benutzers
        /// </summary>
        /// <param name="userId">Die ID des Benutzers</param>
        /// <returns>Liste aller Buchungen des Benutzers</returns>
        public List<BuchungSparziel> GetBuchungenByUser(long userId)
        {
            List<BuchungSparziel> buchungen = new List<BuchungSparziel>();

            try
            {
                using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            b.b_id,
                            b.datum,
                            s.""Bezeichnung"" as sparziel_name,
                            b.betrag,
                            b.notiz
                        FROM buchung b
                        INNER JOIN sparziele s ON b.sz_id = s.""SZ_ID""
                        WHERE s.user_id = @user_id AND b.sz_id IS NOT NULL
                        ORDER BY b.datum DESC";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@user_id", userId);

                        using (NpgsqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                decimal betrag = reader.GetDecimal(reader.GetOrdinal("betrag"));

                                buchungen.Add(new BuchungSparziel
                                {
                                    B_ID = reader.GetInt64(reader.GetOrdinal("b_id")),
                                    Datum = reader.GetDateTime(reader.GetOrdinal("datum")),
                                    Sparziel = reader.GetString(reader.GetOrdinal("sparziel_name")),
                                    Betrag = Math.Abs(betrag),
                                    Typ = betrag > 0 ? "Einzahlung" : "Auszahlung",
                                    Notiz = reader.IsDBNull(reader.GetOrdinal("notiz")) ? "" : reader.GetString(reader.GetOrdinal("notiz"))
                                });
                            }
                        }
                    }
                }

                return buchungen;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Fehler beim Abrufen der Buchungen: " + ex.Message, ex);
            }
        }

        /// <summary>
        /// Holt alle Buchungen für ein bestimmtes Sparziel
        /// </summary>
        /// <param name="sparzielId">Die ID des Sparziels</param>
        /// <returns>Liste aller Buchungen des Sparziels</returns>
        public List<BuchungSparziel> GetBuchungenBySparziel(long sparzielId)
        {
            List<BuchungSparziel> buchungen = new List<BuchungSparziel>();

            try
            {
                using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            b.b_id,
                            b.datum,
                            s.""Bezeichnung"" as sparziel_name,
                            b.betrag,
                            b.notiz
                        FROM buchung b
                        INNER JOIN sparziele s ON b.sz_id = s.""SZ_ID""
                        WHERE b.sz_id = @sz_id
                        ORDER BY b.datum DESC";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@sz_id", sparzielId);

                        using (NpgsqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                decimal betrag = reader.GetDecimal(reader.GetOrdinal("betrag"));

                                buchungen.Add(new BuchungSparziel
                                {
                                    B_ID = reader.GetInt64(reader.GetOrdinal("b_id")),
                                    Datum = reader.GetDateTime(reader.GetOrdinal("datum")),
                                    Sparziel = reader.GetString(reader.GetOrdinal("sparziel_name")),
                                    Betrag = Math.Abs(betrag),
                                    Typ = betrag > 0 ? "Einzahlung" : "Auszahlung",
                                    Notiz = reader.IsDBNull(reader.GetOrdinal("notiz")) ? "" : reader.GetString(reader.GetOrdinal("notiz"))
                                });
                            }
                        }
                    }
                }

                return buchungen;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Fehler beim Abrufen der Buchungen: " + ex.Message, ex);
            }
        }

        /// <summary>
        /// Löscht eine Buchung
        /// </summary>
        /// <param name="buchungId">Die ID der zu löschenden Buchung</param>
        /// <returns>True wenn erfolgreich, sonst False</returns>
        public bool DeleteBuchung(long buchungId)
        {
            try
            {
                using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    string query = "DELETE FROM buchung WHERE b_id = @b_id";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@b_id", buchungId);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Fehler beim Löschen der Buchung: " + ex.Message, ex);
            }
        }
    }
}