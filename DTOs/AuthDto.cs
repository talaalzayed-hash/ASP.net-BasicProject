namespace TaskManager.DTOs
{
    public partial class AuthDto
    {
        public string Email { get; set; }
        public byte[] PasswordHash { get; set; }
        public byte[] PasswordSalt { get; set; }

        public AuthDto()
        {
            Email ??= "";
            PasswordHash ??= Array.Empty<byte>();
            PasswordSalt ??= Array.Empty<byte>();
        }
    }
}