using System.ComponentModel.DataAnnotations;

namespace ProniaSimulation.ViewModels.ProductViewModels
{
    public class ProductCreateVM
    {
        public int Id { get; set; }
        [Required, MaxLength(256), MinLength(3)]
        public string Name { get; set; } = string.Empty;
        [Required, MaxLength(256), MinLength(3)]
        public string Description { get; set; } = string.Empty;
        [Required]
        public IFormFile Image { get; set; } = null!;
        [Required, Range(0, double.MaxValue)]
        public int Price { get; set; }
        [Required, Range(0, 5)]
        public int Reyting { get; set; }
        [Required]
        public int CategoryId { get; set; }
    }
}
