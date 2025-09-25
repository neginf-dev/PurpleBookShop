using DataAccess.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Model
{
    public  class Basket
    {
        public int Id { get; set; }
        
        public DateTime Created { get; set; }
        public DateTime Payed { get; set; }

        public int UserId { get; set; }
        public string Address { get; set; }
        public string Mobile { get; set; }
        public Status Status { get; set; }


        
        public ICollection<BasketItems> basketItems { get; set; }
        // دوست دارم بدونم اینام ها چجوری هستن
        //
    }
}
