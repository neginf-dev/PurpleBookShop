using DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public interface IBookRepo
    {
        IQueryable<Book> GetAll();
        Task<Book> GetById(int id);
        Task Add(Book book);
        Task Delete(int id);
        Task Update(Book book);

    }
}
