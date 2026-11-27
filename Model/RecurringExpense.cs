using System;

namespace Model
{
    public sealed class RecurringExpense
    {
        public int ID { get; set; }
        public int UserID { get; private set; }

        public string Name { get; private set; } = "";
        public decimal Amount { get; private set; }

        public string Frequency { get; private set; } = "Monthly";

        public DateTime? NextDueDate { get; private set; }

        private RecurringExpense() { }

        public RecurringExpense(int userId, string name, decimal amount, string frequency, DateTime? nextDueDate)
        {
            UserID = userId;
            Name = (name ?? "").Trim();
            Amount = amount;
            Frequency = NormalizeFrequency(frequency);
            NextDueDate = nextDueDate?.Date;
        }

        public void ApplyChanges(string name, decimal amount, string frequency, DateTime? nextDueDate)
        {
            Name = (name ?? "").Trim();
            Amount = amount;
            Frequency = NormalizeFrequency(frequency);
            NextDueDate = nextDueDate?.Date;
        }

        public static string NormalizeFrequency(string? frequency)
        {
            var f = (frequency ?? "").Trim();

            if (f.Equals("Daily", StringComparison.OrdinalIgnoreCase)) return "Daily";
            if (f.Equals("Weekly", StringComparison.OrdinalIgnoreCase)) return "Weekly";
            if (f.Equals("Monthly", StringComparison.OrdinalIgnoreCase)) return "Monthly";

            if (f.StartsWith("Every:", StringComparison.OrdinalIgnoreCase))
            {
                var part = f.Substring("Every:".Length).Trim();
                if (int.TryParse(part, out var days) && days >= 1 && days <= 3650)
                    return $"Every:{days}";
            }

            return "Monthly";
        }

        public static DateTime ComputeNextDueDate(DateTime from, string frequency)
        {
            var norm = NormalizeFrequency(frequency);

            if (norm == "Daily") return from.Date.AddDays(1);
            if (norm == "Weekly") return from.Date.AddDays(7);
            if (norm == "Monthly") return from.Date.AddMonths(1);

            if (norm.StartsWith("Every:", StringComparison.OrdinalIgnoreCase))
            {
                var part = norm.Substring("Every:".Length);
                if (int.TryParse(part, out var days) && days >= 1 && days <= 3650)
                    return from.Date.AddDays(days);
            }

            return from.Date.AddMonths(1);
        }
    }
}
