namespace Task3.Dtos.Auth
{
    public class RegisterDto
    {
        public string UserName { get; set; } = default!;
        public string EmailAddress { get; set; } = default!;
        public string Password { get; set; } = default!;
    }

    public class LoginDto
    {
        public string UserName { get; set; } = default!;
        public string Password { get; set; } = default!;
    }

    public class AuthResultDto
    {
        public bool Success { get; set; }
        public string Token { get; set; }
        public string RefreshToken { get; set; }
        public string Error { get; set; }
    }
}
