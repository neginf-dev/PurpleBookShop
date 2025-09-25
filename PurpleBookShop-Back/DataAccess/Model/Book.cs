using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Model
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }      
        public string Description { get; set; }       
        public string TitleImage { get; set; }
        public float Price { get; set; }
        public bool IsAvail { get; set; }


        [ForeignKey("AuthorID")]
        public Author? Authors { get; set; }        
        public int AuthorID { get; set; }

    }
}
