namespace Daily_Expenses.DTOs.User
{
    public class UserCreateDto
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public DateTime Created { get; set; }
        public DateTime Updated { get; set; }
        public bool IsRemember { get; set; }

    }
}
