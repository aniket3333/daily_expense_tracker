namespace Daily_Expenses.DTOs.Expense
{
    public class ExpenseCreateUpdateDto
    {
        public string Title { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public int UserId { get; set; }
        public bool Room { get; set; }    
    }
}
