using System.Collections.Generic;
using DAL.Filtering;
using Model;

namespace BLL.DTOs
{
    public sealed class FilteredExpensesResult
    {
        public List<Transaction> Transactions { get; set; } = new();
        public List<CategoryTotalRow> TotalsPerCategory { get; set; } = new();
        public List<string> AvailableCategories { get; set; } = new();
    }
}
