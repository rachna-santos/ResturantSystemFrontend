namespace ResturantSystemFrontend.Models
{
    public class LoginResponseDto
    {
        public string Token { get; set; }
        public string Id { get; set; }
        public string Name { get; set; }
        public string Role { get; set; }
        public DateTime Expiration { get; set; }
    }
}




