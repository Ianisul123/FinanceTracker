using System.ComponentModel.DataAnnotations;

namespace FinanceTracker.ViewModels
{
    public sealed class AddFundsInputModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Please select a goal.")]
        public int GoalId { get; set; }

       [Range(0.01, 99999999)]
       public decimal Amount { get; set; }
        
    }
}
