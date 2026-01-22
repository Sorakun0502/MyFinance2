using MyFinance.Repositories;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFinance.Services
{
    public class TransactionService : INotifyPropertyChanged
    {
        private static TransactionService _instance;
        private static readonly object _lock = new object();

        public static TransactionService Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new TransactionService();
                        }
                    }
                }
                return _instance;
            }
        }

        private TransactionService()
        {
            Transactions = new ObservableCollection<Transaction>();
            _transactionRepository = new TransactionRespitory();
        }

        private readonly TransactionRespitory _transactionRepository;
        public ObservableCollection<Transaction> Transactions { get; private set; }

        private decimal _balance;
        public decimal Balance
        {
            get { return _balance; }
            private set
            {
                if (_balance != value)
                {
                    _balance = value;
                    OnPropertyChanged(nameof(Balance));
                }
            }
        }
        private decimal _income;
        public decimal Income
        {
            get { return _income; }
            private set
            {
                if (_income != value)
                {
                    _income = value;
                    OnPropertyChanged(nameof(Income));
                }
            }
        }
        private decimal _expanse;
        public decimal Expanse
        {
            get { return _expanse; }
            private set
            {
                if (_expanse != value)
                {
                    _expanse = value;
                    OnPropertyChanged(nameof(Expanse));
                }
            }
        }
        public void LoadTransactions(int userId)
        {
            try
            {


                List<Transaction> transactions = _transactionRepository.GetTransactionByUser(userId);
                Transactions.Clear();

                foreach (Transaction transaction in transactions)
                {
                    Transactions.Add(transaction);
                }
                CalculateStatistics();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("An error occurred while loading transactions.", ex);
            }
        }
        public bool AddTransaction(int userId, string receiverSender, decimal amount, string notes, bool isIncome)
        {
            try
            {
                bool success = _transactionRepository.AddTransaction(userId, receiverSender, amount, notes, isIncome);

                if (success)
                {
                    LoadTransactions(userId);
                }

                return success;
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Fehler beim Hinzufügen der Transaktion: {ex.Message}", ex);
            }
        }
        public void FilterByDate(int userId, DateTime date)
        {
            try
            {
                var filteredTransactions = _transactionRepository.GetTransactionsByDate(userId, date);

                Transactions.Clear();

                foreach (var transaction in filteredTransactions)
                {
                    Transactions.Add(transaction);
                }

                CalculateStatistics();
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Fehler beim Filtern nach Datum: {ex.Message}", ex);
            }
        }
        public void SearchByName(int userId, string searchText)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchText))
                {
                    LoadTransactions(userId);
                    return;
                }

                List<Transaction> foundTransactions = _transactionRepository.SearchTransactionsByName(userId, searchText);

                Transactions.Clear();

                foreach (var transaction in foundTransactions)
                {
                    Transactions.Add(transaction);
                }

                CalculateStatistics();
            }
            catch (Exception ex)
            {
                if (ex is KeyNotFoundException)
                {
                    Transactions.Clear();
                    CalculateStatistics();
                }
                else
                {
                    throw new ApplicationException($"Fehler bei der Suche: {ex.Message}", ex);
                }
            }
        }
        public void ResetFilters(int userId)
        {
            LoadTransactions(userId);
        }
        public ObservableCollection<Transaction> GetRecentTransactions(int count = 5)
        {
            ObservableCollection<Transaction> recent = new ObservableCollection<Transaction>();

            int itemCount = Math.Min(count, Transactions.Count);

            for (int i = 0; i < itemCount; i++)
            {
                recent.Add(Transactions[i]);
            }

            return recent;
        }
        private void CalculateStatistics()
        {
            Balance = 0;
            Income = 0;
            Expanse = 0;

            foreach (Transaction transaction in Transactions)
            {
                Balance += transaction.Amount;

                if (transaction.Amount > 0)
                {
                    Income += transaction.Amount;
                }
                else
                {
                    Expanse += Math.Abs(transaction.Amount);
                }
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
