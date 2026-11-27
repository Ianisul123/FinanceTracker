using System;

namespace Model
{
    public sealed class Transaction
    {
        public int Id { get; set; }

        public int UserId { get; private set; }
        public string Name { get; private set; } = "";
        public decimal Amount { get; private set; }
        public string Category { get; private set; } = "";
        public DateTime Date { get; private set; }
        public string Type { get; private set; } = "";
        public User User { get; set; } = null!;

        private Transaction() { }

        public Transaction(int userId, string name, decimal amount,
                           string category, DateTime date, string type)
        {
            UserId = userId;
            Name = name;
            Amount = amount;
            Category = category;
            Date = date;
            Type = type;
        }

        public void ApplyChanges(string name, decimal amount,
                                 string category, DateTime date, string type)
        {
            Name = name;
            Amount = amount;
            Category = category;
            Date = date;
            Type = type;
        }
    }
}
