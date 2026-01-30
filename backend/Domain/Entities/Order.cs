using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public Dictionary<string, int> ProductQuantities { get; set; } = new();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public List<PackageOption> SelectedPackages { get; set; } = new();
        public int TotalPackages => SelectedPackages.Count;
        
        public Order()
        {
        }

        public Order(Dictionary<string, int> productQuantities)
        {
            ProductQuantities = productQuantities ?? throw new ArgumentNullException(nameof(productQuantities));
        }
    }
}