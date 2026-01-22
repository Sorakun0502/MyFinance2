using MyFinance.Models;
using Npgsql;
using System;
using System.Collections.Generic;

namespace MyFinance.Repositories
{
    internal class TransactionRespitory
    {
        /// <summary>
        /// Adds a new transaction for the specified user to the database.
        /// Validates input values, normalizes the amount based on income or expense,
        /// and inserts the transaction with the current UTC timestamp.
        /// Returns true if the transaction was successfully inserted.
        /// </summary>
        /// <param name="userid">The ID of the user owning the transaction.</param>
        /// <param name="recieverSender">The sender or receiver of the transaction.</param>
        /// <param name="amount">The transaction amount (will be normalized).</param>
        /// <param name="notes">Optional notes for the transaction.</param>
        /// <param name="IsIncome">Determines whether the transaction is income or expense.</param>
        /// <returns>>True if the transaction was inserted successfully; otherwise false.</returns>
        /// <exception cref="ArgumentException">Thrown when the sender/receiver is empty or the amount is less than or equal to zero.</exception>
        /// <exception cref="ApplicationException">Thrown when an error occurs while inserting the transaction into the database.</exception>
        public bool AddTransaction(int userid, string recieverSender, decimal amount, string notes, bool IsIncome)
        {
            if (string.IsNullOrWhiteSpace(recieverSender))
                throw new ArgumentException("Der Empfänger/Absender darf nicht leer sein.");
            if (amount <= 0)
            {
                throw new ArgumentException("Betrag von 0 ist unzulässig");
            }
            if (IsIncome)
            {
                amount = Math.Abs(amount);
            }
            else
            {
                amount = -Math.Abs(amount);
            }

            try
            {
                using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "INSERT INTO buchung (datum,betrag,user_id, sender_reciever,notiz) VALUES (@datum, @betrag, @user_id, @sender_reciever, @notiz) RETURNING b_id";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@user_id", userid);
                        cmd.Parameters.AddWithValue("@sender_reciever", recieverSender);
                        cmd.Parameters.AddWithValue("@betrag", amount);
                        cmd.Parameters.AddWithValue("@notiz", notes);
                        cmd.Parameters.AddWithValue("@datum", DateTime.UtcNow);

                        int insertedId = Convert.ToInt32(cmd.ExecuteScalar());
                        return insertedId > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Fehler beim Hinzufügen der Transaktion.", ex);
            }
        }

        public List<Transaction> GetTransactionByUser(int userid)
        {
            List<Transaction> transactions = new List<Transaction>();

            try
            {
                using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    string query = @"SELECT * FROM buchung WHERE user_id = @user_id and sz_id is null ORDER BY datum DESC";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@user_id", userid);
                        using (NpgsqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                transactions.Add(new Transaction
                                {
                                    TransactionId = reader.GetInt32(reader.GetOrdinal("b_id")),
                                    Date = reader.GetDateTime(reader.GetOrdinal("datum")),
                                    Amount = reader.GetDecimal(reader.GetOrdinal("betrag")),
                                    UserId = reader.GetInt32(reader.GetOrdinal("user_id")),
                                    ReceiverSender = reader.GetString(reader.GetOrdinal("sender_reciever")),
                                    Notes = reader.GetString(reader.GetOrdinal("notiz")),
                                });
                            }
                        }
                    }
                }

                return transactions;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Fehler beim holen der Transaktion. " + ex.Message);
            }
        }
        public List<Transaction> SearchTransactionsByName(int userid, string search)
        {
            List<Transaction> foundEntries = new List<Transaction>();
            try
            {
                using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT * From Buchung WHERE sender_reciever ILIKE @sender_reciever AND user_id = @user_id AND sz_id is null";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@sender_reciever","%"+search+"%");
                        cmd.Parameters.AddWithValue("@user_id", userid);

                        using (NpgsqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                foundEntries.Add(new Transaction
                                {
                                    TransactionId = reader.GetInt32(reader.GetOrdinal("b_id")),
                                    Date = reader.GetDateTime(reader.GetOrdinal("datum")),
                                    Amount = reader.GetDecimal(reader.GetOrdinal("betrag")),
                                    UserId = reader.GetInt32(reader.GetOrdinal("user_id")),
                                    ReceiverSender = reader.GetString(reader.GetOrdinal("sender_reciever")),
                                    Notes = reader.GetString(reader.GetOrdinal("notiz")),
                                });
                            }
                        }
                    }
                }
                if(foundEntries.Count == 0)
                {
                    throw new KeyNotFoundException("Es wurden keine Einträge mit dem Suchbegriff gefunden.");
                }
                return foundEntries;
            }
            catch(Exception ex)
            {
                throw new InvalidOperationException("Fehler suchen der Transaktion auf der Datenbank: " + ex.Message);
            }
        }

        public decimal GetBalance(int userid)
        {
            decimal balance = 0;
            try
            {
                using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT SUM(betrag) as balance FROM buchung WHERE user_id = @user_id and sz_id is null;";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@user_id", userid);
                        object result = cmd.ExecuteScalar();
                        if (result != DBNull.Value)
                        {
                            balance = Convert.ToDecimal(result);
                        }
                    }
                }
                return balance;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Fehler beim holen des Kontostands. " + ex.Message);
            }
        }
        public decimal GetBalance(int userid, DateTime date)
        {
            decimal balance = 0;
            try
            {
                using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT SUM(betrag) as balance FROM buchung WHERE user_id = @user_id and DATE(datum) = @date and sz_id is null;";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@user_id", userid);
                        cmd.Parameters.AddWithValue("@date", date.Date);
                        object result = cmd.ExecuteScalar();
                        if (result != DBNull.Value)
                        {
                            balance = Convert.ToDecimal(result);
                        }
                    }
                }
                return balance;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Fehler beim holen des Kontostands. " + ex.Message);
            }
        }

        public decimal GetExpanses(int userid)
        {
            List<Transaction> transactions = GetTransactionByUser(userid);

            decimal expanse = 0;

            if (transactions == null)
                throw new Exception("Es ist ein Fehler beim Holen der Ausgaben aufgetreten.");
            foreach (Transaction transaction in transactions)
            {
                if (!transaction.IsIncome)
                    expanse += transaction.Amount;
            }

            return expanse;
        }
        public decimal GetExpanses(int userid, DateTime date)
        {
            List<Transaction> transactions = GetTransactionsByDate(userid, date);
            decimal expanse = 0;
            if (transactions == null)
                throw new Exception("Es ist ein Fehler beim Holen der Ausgaben aufgetreten.");
            foreach (Transaction transaction in transactions)
            {
                if (!transaction.IsIncome)
                    expanse += transaction.Amount;
            }
            return expanse;
        }

        public decimal GetIncome(int userid)
        {
            List<Transaction> transactions = GetTransactionByUser(userid);
            decimal income = 0;
            if (transactions == null)
                throw new Exception("Es ist ein Fehler beim Holen der Einnahmen aufgetreten.");
            foreach (Transaction transaction in transactions)
            {
                if (transaction.IsIncome)
                    income += transaction.Amount;
            }
            return income;
        }
        public decimal GetIncome (int userid, DateTime date)
        {
            List<Transaction> transactions = GetTransactionsByDate(userid, date);
            decimal income = 0;
            if (transactions == null)
                throw new Exception("Es ist ein Fehler beim Holen der Einnahmen aufgetreten.");
            foreach (Transaction transaction in transactions)
            {
                if (transaction.IsIncome)
                    income += transaction.Amount;
            }
            return income;
        }
        public List<Transaction> GetTransactionsByDate(int userid, DateTime date)
        {
            List<Transaction> transactions = new List<Transaction>();
            try
            {
                using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT * FROM buchung WHERE user_id = @user_id AND DATE(datum) = @date ORDER BY datum DESC";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@user_id", userid);
                        cmd.Parameters.AddWithValue("@date", date.Date);
                        using (NpgsqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                transactions.Add(new Transaction
                                {
                                    TransactionId = reader.GetInt32(reader.GetOrdinal("b_id")),
                                    Date = reader.GetDateTime(reader.GetOrdinal("datum")),
                                    Amount = reader.GetDecimal(reader.GetOrdinal("betrag")),
                                    UserId = reader.GetInt32(reader.GetOrdinal("user_id")),
                                    ReceiverSender = reader.GetString(reader.GetOrdinal("sender_reciever")),
                                    Notes = reader.GetString(reader.GetOrdinal("notiz")),
                                });
                            }
                        }
                    }
                }
                return transactions;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Fehler beim Holen der Transaktionen nach Datum. " + ex.Message);
            }
        }
    }
}