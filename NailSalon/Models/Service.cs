using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NailSalon
{
    public class Service
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название услуги")]
        [Display(Name= "Название услуги")]
        public string Name { get; set; }

    }
}
