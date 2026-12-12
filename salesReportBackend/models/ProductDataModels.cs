using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace salesReportBackend.models
{
    public class ProductDataModels
    {
        [Key]
        public int ProductID { get; set; }
        public string ? ProductName { get; set; }

        public string ? ProductCategory { get; set; }

        public string ? ProductDescription { get; set; }
        [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
        public int ? ProductPrice { get; set; }

        public string ? ProductImage { get; set; }
    }   
}
