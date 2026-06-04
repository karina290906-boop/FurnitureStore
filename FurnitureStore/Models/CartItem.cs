using System.ComponentModel.DataAnnotations.Schema;

namespace FurnitureStore.Models
{
    [Table("ДеталіЗамовлення")]
    public class CartItem
    {
        public int Id { get; set; }
        public int FurnitureId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }
        public int Quantity { get; set; }
    }
}