using System.ComponentModel.DataAnnotations;

namespace ProniaSimulation.ViewModels.ProductViewModels
{
    public class ProductGetVM
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
        public int Price { get; set; }
        public int Reyting { get; set; }
        public string CategoryName { get; set; } = string.Empty;

    }
}
