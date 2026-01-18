using ProniaSimulation.Models.Common;

namespace ProniaSimulation.Models
{
    public class Product:BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
        public int Reyting { get; set; } 
        public int Price { get; set; } 
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
    }
}
