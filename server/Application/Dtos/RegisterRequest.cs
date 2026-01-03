namespace Application.Dtos
{
    public class RegisterRequest
    {
        public string Email { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
        public string PhoneNumber { get; set; }
        
        // Opcionalno prilikom registracije
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
    }
}