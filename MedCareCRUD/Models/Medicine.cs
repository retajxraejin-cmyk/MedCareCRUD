using System.ComponentModel.DataAnnotations;

namespace MedCareCRUD.Models
{
    public class Medicine
    {
        public int MedicineId { get; set; }

        [Required]
        public string Name { get; set; }

        public string Description { get; set; }

        public decimal Price { get; set; }

        public int Quantity { get; set; }
    }
}