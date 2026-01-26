using MyFinance.Models;
using Npgsql;
using System;
using System.Collections.Generic;

namespace MyFinance.Repositories
{
    public class SparzielRepository
    {
        public long AddSparziel(long userid, string bezeichnung, decimal zielbetrag)
        {
            if (string.IsNullOrWhiteSpace(bezeichnung))
                throw new ArgumentException("Die Bezeichnung des Sparziels darf nicht leer sein.");

            if (zielbetrag <= 0)
                throw new ArgumentException("Der Zielbetrag muss größer als 0 sein.");

            try
            {
                using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    string query = @"INSERT INTO sparziele (bezeichnung, betrag, user_id, erstellt_am)
                                   VALUES (@bezeichnung, @betrag, @user_id, @erstellt_am)
                                   RETURNING sz_id";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@bezeichnung", bezeichnung);
                        cmd.Parameters.AddWithValue("@betrag", zielbetrag);
                        cmd.Parameters.AddWithValue("@user_id", userid);
                        cmd.Parameters.AddWithValue("@erstellt_am", DateTime.UtcNow);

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

        public List<Sparziel> GetSparzielByUser(long userid)
        {
            List<Sparziel> sparziele = new List<Sparziel>();

            try
            {
                using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        SELECT
                            s.sz_id,
                            s.bezeichnung,
                            s.betrag,
                            s.user_id,
                            COALESCE(SUM(b.betrag), 0) as aktueller_betrag
                        FROM sparziele s
                        LEFT JOIN buchung b ON s.sz_id = b.sz_id
                        WHERE s.user_id = @user_id
                        GROUP BY s.sz_id, s.bezeichnung, s.betrag, s.user_id
                        ORDER BY s.sz_id DESC";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@user_id", userid);

                        using (NpgsqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Sparziel sparziel = new Sparziel
                                {
                                    SZ_ID = reader.GetInt64(reader.GetOrdinal("sz_id")),
                                    Bezeichnung = reader.GetString(reader.GetOrdinal("bezeichnung")),
                                    Betrag = reader.GetDecimal(reader.GetOrdinal("betrag")),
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

        public bool UpdateSparziel(long sparzielId, string neueBezeichnung, decimal neuerZielbetrag)
        {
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
                                   SET bezeichnung = @bezeichnung, betrag = @betrag
                                   WHERE sz_id = @sz_id";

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

        public bool DeleteSparziel(long sparzielId)
        {
            try
            {
                using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    string query = @"DELETE FROM sparziele WHERE sz_id = @sz_id";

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

        public DateTime? GetErstellungsdatum(long sparzielId)
        {
            try
            {
                using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    string query = @"SELECT erstellt_am FROM sparziele WHERE sz_id = @sz_id";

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

        public DateTime? GetLetzteEinzahlung(long sparzielId)
        {
            try
            {
                using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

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