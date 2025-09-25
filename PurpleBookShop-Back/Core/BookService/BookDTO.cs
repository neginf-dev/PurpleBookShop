using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.BookService
{
    public class BookDTO
    {
        public int Id { get; set; }
        public string TitleBook { get; set; }
        public float Price { get; set; }
        public string Description { get; set; }
        public string? AuthorName { get; set; }

    }
}
