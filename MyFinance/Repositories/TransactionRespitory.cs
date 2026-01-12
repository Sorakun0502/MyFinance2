using MyFinance.Models;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MyFinance.Repositories
{
    class TransactionRespitory
    {
       /// <summary>
       /// Adds a new transaction record for the specified user.
       /// </summary>
       /// <remarks>The sign of the <paramref name="amount"/> parameter is automatically adjusted based on
       /// the value of <paramref name="IsIncome"/>. The transaction date is set to the current UTC time.</remarks>
       /// <param name="userid">The unique identifier of the user to whom the transaction is associated.</param>
       /// <param name="recieverSender">The name of the transaction's recipient or sender. Cannot be null, empty, or consist only of white-space
       /// characters.</param>
       /// <param name="amount">The monetary amount of the transaction. Must be greater than zero. The sign is determined by the value of
       /// <paramref name="IsIncome"/>.</param>
       /// <param name="notes">Optional notes or description for the transaction. Can be null.</param>
       /// <param name="IsIncome">Indicates whether the transaction is an income. Set to <see langword="true"/> for income transactions;
       /// otherwise, <see langword="false"/> for expenses.</param>
       /// <returns>true if the transaction was successfully added; otherwise, false.</returns>
       /// <exception cref="ArgumentException">Thrown when <paramref name="recieverSender"/> is null, empty, or consists only of white-space characters, or
       /// when <paramref name="amount"/> is less than or equal to zero.</exception>
       /// <exception cref="ApplicationException">Thrown when an error occurs while adding the transaction to the database.</exception>
        public bool AddTransaction(int userid, string recieverSender, decimal amount, string notes, bool IsIncome)
        {
            if(string.IsNullOrWhiteSpace(recieverSender))
                throw new ArgumentException("Der Empfänger/Absender darf nicht leer sein.");
            if (amount <=0)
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

                    using(NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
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
            catch(Exception ex)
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

                    string query = @"SELECT * FROM buchung WHERE user_id = @user_id ORDER BY DATE DESC";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@user_id", UserSession.UserId);
                        using(NpgsqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                transactions.Add(new Transaction
                                {
                                    TransactionId = reader.GetInt32(0),
                                    Date = reader.GetDateTime(1),
                                    Amount = reader.GetDecimal(2),
                                    UserId = reader.GetInt32(3),
                                    ReceiverSender = reader.GetString(4),
                                    Notes = reader.GetString(5),
                                    
                                });
                            }
                        }
                    }
                }

                return transactions;
            }
            catch(Exception ex)
            {
                throw new InvalidOperationException("Fehler beim holen der Transaktion. " + ex.Message);
            }
        }
    }
}
