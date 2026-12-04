using System.ComponentModel.DataAnnotations;

namespace salesReportBackend.models
{
    public class ProductDataModels
    {
        [Key]
        public int ProductID { get; set; }
        public string ? ProductName { get; set; }
    }
}
