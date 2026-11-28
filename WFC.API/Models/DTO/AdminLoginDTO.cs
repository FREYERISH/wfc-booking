namespace WFC.API.Models.DTOs
{
    public class AdminLoginDTO
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class AdminLoginResponseDTO
    {
        public string Token { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
    }
}