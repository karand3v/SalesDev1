namespace salesReportBackend.models
{
    public class SalesManagementDataResponse
    {
        public Guid Id { get; set; }
        public int UserId { get; set; }
        public DateTime DocumentDate { get; set; }
        public string? VoucherNo { get; set; }
        public string? Narration { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public List<SalesManagementRowResponse> Rows { get; set; } = new();
        public decimal GrandTotal => Rows.Sum(row => row.Amount);

        public string UserPassword { get; internal set; }
    }

    public class SalesManagementRowResponse
    {
        public int LineNo { get; set; }
        public string ItemDetail { get; set; } = string.Empty;
        public decimal Qty { get; set; }
        public string? Uom { get; set; }
        public decimal Rate { get; set; }
        public decimal Amount => Qty * Rate;
    }
}
