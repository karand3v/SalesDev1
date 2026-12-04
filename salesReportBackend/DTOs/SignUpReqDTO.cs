namespace salesReportBackend.DTOs
{
    public class SignUpReqDTO
    {
        public string? UserName { get; set; }
        public string ? UserHashedPassword { get; set; }
        public string ? UserEmail  { get; set; }
    }   
}
