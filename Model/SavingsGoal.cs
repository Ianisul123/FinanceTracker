namespace FinanceTracker.Domain.Models
{
    public sealed class SavingsGoal
    {
        public int ID { get;  set; }
        public int UserID { get; private set; }
        public string Name { get; private set; } = "";
        public decimal TargetAmount { get; private set; }
        public decimal CurrentAmount { get; private set; }
        public DateTime Deadline { get; private set; }
        public bool IsCompleted { get; private set; }
        public DateTime? CompletedAt { get; private set; }

        public SavingsGoal() { }

        public SavingsGoal(int userId, decimal targetAmount, DateTime deadline, string name)
        {
            UserID = userId;
            TargetAmount = targetAmount;
            Deadline = deadline;
            Name = name;
            CurrentAmount = 0m;
            IsCompleted = false;
            CompletedAt = null;
        }

        public void AddFunds(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Amount to add must be positive.", nameof(amount));
            CurrentAmount += amount;
            if (CurrentAmount > TargetAmount)
                CurrentAmount = TargetAmount;
        }
        public void LoadFromDb(decimal currentAmount, bool isCompleted, DateTime? completedAt)
        {
            CurrentAmount = currentAmount;
            IsCompleted = isCompleted;
            CompletedAt = completedAt;
        }
        public decimal ProgressPercent()
        {
            if (TargetAmount <= 0) return 0m;
            var p = (CurrentAmount / TargetAmount) * 100m;
            if (p > 100m)
            {
                return 100m;
            }
            else
            {
                return p;
            }
        }
    }
}
