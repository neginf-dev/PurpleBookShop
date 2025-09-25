using DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public interface IAuthorRepo  
    {
        IQueryable<Author> GetAll();
        Task<Author> GetById(int id);
        Task Add(Author author);
        Task Delete(int id);
        Task Update(Author author);


    }
}
