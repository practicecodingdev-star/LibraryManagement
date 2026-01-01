namespace LibraryManagement.Models.DTOs
{
    public class AuthReponseDTO
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = null!;
        public string Token { get; set; } = null!;
    }
}
