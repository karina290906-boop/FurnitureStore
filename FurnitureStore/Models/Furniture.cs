using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FurnitureStore.Models
{
    [Table("Товари")]
    public class Furniture
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Вкажіть назву товару")]
        [StringLength(100)]
        [Display(Name = "Назва")]
        [Column("Назва")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Вкажіть категорію")]
        [StringLength(50)]
        [Display(Name = "Категорія")]
        [Column("Категорія")]
        public string Category { get; set; }

        [Required(ErrorMessage = "Вкажіть опис")]
        [StringLength(500)]
        [Display(Name = "Опис")]
        [Column("Опис")]    
        public string Description { get; set; }

        [Required(ErrorMessage = "Вкажіть ціну")]
        [Range(0.01, 1000000, ErrorMessage = "Ціна повинна бути більше 0")]
        [Display(Name = "Ціна")]
        [Column("Ціна", TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Вкажіть кількість")]
        [Range(0, 10000, ErrorMessage = "Кількість не може бути від'ємною")]
        [Display(Name = "Кількість на складі")]
        [Column("Кількість_на_складі")]
        public int QuantityInStock { get; set; }

        [Column("ImageUrl")]
        public string? ImageUrl { get; set; }

        [Column("Width")]
        public string? Width { get; set; }

        [Column("Height")]
        public string? Height { get; set; }

        [Column("Depth")]
        public string? Depth { get; set; }

        [Column("Weight")]
        public string? Weight { get; set; }

        [Column("Material")]
        public string? Material { get; set; }

        [Column("Manufacturer")]
        public string? Manufacturer { get; set; }

        [Column("Style")]
        public string? Style { get; set; }

        [Column("Color")]
        public string? Color { get; set; }

        [Column("Характеристики")]
        public string? Характеристики { get; set; }

        [Column("ДетальнийОпис")]
        public string? ДетальнийОпис { get; set; }
    }
}