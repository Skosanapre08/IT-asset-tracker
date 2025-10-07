using System.ComponentModel.DataAnnotations;

namespace ITAssetTracker.Models
{
    public class Asset
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = "";
        public string Category { get; set; } = "";
        public string SerialNumber { get; set; } = "";
        public string AssignedTo { get; set; } = "";
        public DateTime? PurchaseDate { get; set; }
        public string Status { get; set; } = "In Stock";
        public string Notes { get; set; } = "";
    }
}
