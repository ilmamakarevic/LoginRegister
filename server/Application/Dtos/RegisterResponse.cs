namespace Application.Dtos
{
    public class RegisterResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public UserDto? User { get; set; }
        public List<string>? Errors { get; set; }  // Lista grešaka

    }
}