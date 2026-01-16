namespace Daily_Expenses.Models
{
    public class Expense
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public bool Room { get; set; }

        public int UserId { get; set; }   // FK
        public Users User { get; set; }    // Navigation
    }
}
