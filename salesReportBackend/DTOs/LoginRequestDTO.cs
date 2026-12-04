using System.ComponentModel.DataAnnotations;

namespace salesReportBackend.DTOs
{
    public class LoginRequestDTO
    {
        public string? UserName { get; set; }

        public string? UserHashedPassword { get; set; }

    }
}
