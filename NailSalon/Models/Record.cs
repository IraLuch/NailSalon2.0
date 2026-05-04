using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NailSalon
{
    public class Record
    {
        public int Id { get; set; }

        [Display(Name = "Дата и время окошка")]
        [Required(ErrorMessage = "Введите дату и время")]
        public DateTime DateTime { get; set; }

        public bool IsBusy { get; set; } = false;

        public override string ToString()
        {
            return "Окошко:" + DateTime;
        }
    }
}
