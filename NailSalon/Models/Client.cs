using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Windows.Documents;

namespace NailSalon
{
    public class Client
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "ФИО")]
        [Required(ErrorMessage = "Введите ФИО")]
        public string FullName { get; set; }

        [Display(Name = "Телефон")]
        [Required(ErrorMessage = "Введите телефон")]
        [RegularExpression(@"^(\+7|8)\d{10}$", ErrorMessage = "Неверный формат телефона")]
        public string Phone { get; set; }

        public List<Order> Orders { get; set; } = new List<Order>();

        public override string ToString()
        {
            return FullName + ", телефон:" + Phone;
        }
    }
}
