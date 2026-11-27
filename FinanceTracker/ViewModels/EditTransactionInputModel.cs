using System;
using System.ComponentModel.DataAnnotations;

namespace FinanceTracker.ViewModels
{
    public class EditTransactionInputModel
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = "";

        [Range(0.01, 99999999)]
        public decimal Amount { get; set; }

        [Required]
        public string Category { get; set; } = "";

        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [Required]
        public string Type { get; set; } = "Expense";
    }
}
