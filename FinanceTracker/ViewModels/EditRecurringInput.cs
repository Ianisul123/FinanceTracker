using System.ComponentModel.DataAnnotations;

namespace FinanceTracker.ViewModels
{
        public sealed class EditRecurringInput
        {
            public int ID { get; set; }

            [Required, StringLength(100, MinimumLength = 1)]
            public string Name { get; set; } = "";

        [Range(0.01, 9999999)]
        public decimal Amount { get; set; }

            [Required]
            public string Frequency { get; set; } = "Monthly";

            [DataType(DataType.Date)]
            public DateTime? NextDueDate { get; set; }
        }
    
}
