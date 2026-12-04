using System.ComponentModel.DataAnnotations;

namespace salesReportBackend.models
{
    public class UserLoginCredentialData
    {
        [Key]
        public int ID { get; set; }
        public string ? UserName { get; set; }

        public string? UserHashedPassword { get; set; }


        public string ? UserEmail { get; set; }
    }
}
    