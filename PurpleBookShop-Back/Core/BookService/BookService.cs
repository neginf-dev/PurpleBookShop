using DataAccess.Model;
using DataAccess.Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.BookService
{
    public class BookService
    {
        private readonly IBookRepo _bookRepo ;

        public BookService(IBookRepo bookRepo)
        {
            _bookRepo = bookRepo;
        }

        public async Task<IEnumerable<Book>> GetAllBook()
        {
            return await _bookRepo.GetAll().ToListAsync();

        }
        


        
        public async Task<IEnumerable<Book>> GetBooksWithAuthor()
        {
            return await _bookRepo.GetAll().Include(x => x.Authors.Name).ToListAsync();

        }





        public async Task<Book> GetBook(int id)
        {
            return await _bookRepo.GetById(id);
        }

        public async Task CreateBook(Book book)
        {
            await _bookRepo.Add(book);
        }

        public async Task UpdateBook(Book book)
        {
            await _bookRepo.Update(book);
        }

        public async Task DeleteBook(int id)
        {
            await _bookRepo.Delete(id);
        }



    }
}
