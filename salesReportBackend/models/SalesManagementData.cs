using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace salesReportBackend.models
{
    public class SalesManagementData
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
        public int UserId { get; set; }

        public DateTime DocumentDate { get; set; } = DateTime.UtcNow;
        public string? VoucherNo { get; set; }
        public string? Narration { get; set; }
            
        public string RoomNumber { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<SalesManagementRow> Rows { get; set; } = new();
        
        [NotMapped]
        public decimal GrandTotal => Rows.Sum(row => row.Amount);
    }

    public class SalesManagementRow
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid SalesManagementDataId { get; set; }
        [JsonIgnore]
        public SalesManagementData? Document { get; set; }

        public int LineNo { get; set; }

        [Required]
        public string ItemDetail { get; set; } = string.Empty;

        
        public decimal Qty { get; set; }

        public string? Uom { get; set; }

        
        public decimal Rate { get; set; }

        [NotMapped]
        public decimal Amount => Qty * Rate;
    }
}