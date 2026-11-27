using System.ComponentModel.DataAnnotations;

namespace FinanceTracker.ViewModels
{
    public sealed class CreateGoalInputModel
    {
       
        [Required, StringLength(100)]
        public string Name { get; set; } = "";

        [Range(0.01, 99999999)]
        public decimal TargetAmount { get; set; }

        [DataType(DataType.Date)]
        public DateTime Deadline { get; set; } = DateTime.Today.AddMonths(1);
    }
}
