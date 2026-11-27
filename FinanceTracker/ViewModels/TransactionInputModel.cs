using System;
using System.ComponentModel.DataAnnotations;

namespace FinanceTracker.ViewModels
{
    public class TransactionInputModel
    {
        [Required, StringLength(100, MinimumLength = 1)]
        public string Name { get; set; } = "";

        [Range(0.01, 99999999)]
        public decimal Amount { get; set; }

        [Required, StringLength(50)]
        public string Category { get; set; } = "";

        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Today;

        [Required]
        public string Type { get; set; } = "Expense";
    }
}
