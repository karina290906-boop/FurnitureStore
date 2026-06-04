using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations.Schema;

namespace FurnitureStore.Models
{
    
    [Table("Замовлення")]
    public class Order
    {
        [Key]
        public int Id { get; set; }

        public string? Name { get; set; }

        public string? Phone { get; set; }

        public string? Address { get; set; }

        public DateTime OrderDate { get; set; }

        public decimal TotalPrice { get; set; }

        public string? DeliveryType { get; set; }

        public string? PaymentType { get; set; }

        public string? Email { get; set; }

        public string Status { get; set; } = "В обробці";
    }

}