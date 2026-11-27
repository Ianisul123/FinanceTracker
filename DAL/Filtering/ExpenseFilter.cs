using System;

namespace DAL.Filtering
{
    public sealed class ExpenseFilter
    {
        public string? Category { get; set; }   
        public string? Type { get; set; }       
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
    }
}
