using DataAccess.Context;
using DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class BookRepo : IBookRepo
    {

        private BookDbContext _BookDb;
        public BookRepo(BookDbContext BookDb)
        {

            _BookDb = BookDb;
        }


        IQueryable<Book> IBookRepo.GetAll()
        {
            return _BookDb.Books.AsQueryable();
        }        


        public async Task Add(Book book)
        {
            _BookDb.Books.Add(book);
            await _BookDb.SaveChangesAsync();

        }

        

        public async Task Delete(int id)
        {

            var data = await GetById(id);
            _BookDb.Books.Remove(data);
            await _BookDb.SaveChangesAsync();

        }
      
        public async Task<Book> GetById(int id)
        {
            return await _BookDb.Books.FindAsync(id);
        }

        public async Task Update(Book  book)
        {
            _BookDb.Books.Update(book);
            await _BookDb.SaveChangesAsync();
        }

        
    }
}
