using System;

namespace ExpenseTrackerApp.Models
{
    public class ExpenseSummary
    {
        public int SummaryId { get; set; }
        public int UserId { get; set; }
        public decimal TotalIncome { get; set; }
        public decimal TotalExpense { get; set; }
        public decimal Balance { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }

        public void Calculate()
        {
            Balance = TotalIncome - TotalExpense;
        }
    }
}