using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NailSalon
{
    public class Order
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Выберите услугу")]
        public int ServiceId { get; set; }
        public Service Service { get; set; }
        [Required(ErrorMessage = "Выберите мастера")]
        public int MasterId { get; set; }
        [Required(ErrorMessage = "Выберите клиента")]
        public int ClientId { get; set; }
        [Required(ErrorMessage = "Выберите окошко")]
        public int RecordId { get; set; }

        public Record Record { get; set; }

        public string Addres { get; set; } = null;

        public override string ToString()
        {
            return Service.Name + ": " + Record.DateTime;
        }

    }
}
