using System;
using System.ComponentModel.DataAnnotations;

namespace NailSalon
{
    public class Material
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "Маркировка")]
        [Required(ErrorMessage = "Введите маркировку")]
        public string Mark { get; set; }


        [Display(Name = "Цена")]
        [Required(ErrorMessage = "Введите цену")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Цена должна быть больше 0")]
        public decimal Price { get; set; }


        [Display(Name = "Дата")]
        [Required(ErrorMessage = "Введите дату")]
        public DateTime ValidUntil { get; set; }


        [Display(Name = "Цена за использование")]
        [Required(ErrorMessage = "Введите цену за использование")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Цена за использование должна быть больше 0")]
        public decimal PricePerUse { get; set; }

        public bool IsActive {  get; set; } = true;

        public override string ToString()
        {
            return Mark + "\n Цена:" + Price + "\n Цена за использование:" + PricePerUse + "\n Срок годности:" + ValidUntil;
        }
    }
}
