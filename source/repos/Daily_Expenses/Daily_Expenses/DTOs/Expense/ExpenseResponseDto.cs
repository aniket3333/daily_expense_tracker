namespace Daily_Expenses.DTOs.Expense
{
    public class ExpenseResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public bool Room { get; set; }
        public int UserId { get; set; } 
        public string UserName { get; set; }
    }
}
    