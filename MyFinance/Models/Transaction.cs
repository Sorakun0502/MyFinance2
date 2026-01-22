using System;
using System.ComponentModel;

public class Transaction : INotifyPropertyChanged
{
    private int transactionId;
    private int userId;
    private string receiverSender;
    private decimal amount;
    private string notes;
    private DateTime date;

    public int TransactionId
    {
        get { return transactionId; }
        set
        {
            if (transactionId != value)
            {
                transactionId = value;
                OnPropertyChanged("TransactionId");
            }
        }
    }

    public int UserId
    {
        get { return userId; }
        set
        {
            if (userId != value)
            {
                userId = value;
                OnPropertyChanged("UserId");
            }
        }
    }

    public string ReceiverSender
    {
        get { return receiverSender; }
        set
        {
            if (receiverSender != value)
            {
                receiverSender = value;
                OnPropertyChanged("ReceiverSender");
            }
        }
    }

    public decimal Amount
    {
        get { return amount; }
        set
        {
            if (amount != value)
            {
                amount = value;
                OnPropertyChanged("Amount");
                OnPropertyChanged("IsIncome");
                OnPropertyChanged("ColorCode");
            }
        }
    }

    public string Notes
    {
        get { return notes; }
        set
        {
            if (notes != value)
            {
                notes = value;
                OnPropertyChanged("Notes");
            }
        }
    }

    public DateTime Date
    {
        get { return date; }
        set
        {
            if (date != value)
            {
                date = value;
                OnPropertyChanged("Date");
            }
        }
    }

    public bool IsIncome
    {
        get { return Amount > 0; }
    }

    public string Currency
    {
        get { return "€"; }
    }

    public string ColorCode
    {
        get { return IsIncome ? "#193c0b" : "#4f0707"; }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    protected void OnPropertyChanged(string propertyName)
    {
        PropertyChangedEventHandler handler = PropertyChanged;
        if (handler != null)
        {
            handler(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
