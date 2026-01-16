namespace Daily_Expenses.DTOs.Page
{
    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new();
        public int TotalRecords { get; set; }
        public int FilteredRecords { get; set; }
    }
}
