using DataAccess.Repository;
using DataAccess;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Model;
using Microsoft.EntityFrameworkCore;

namespace Core.AuthorService
{
    public class AuthorService
    {
        private readonly IAuthorRepo _authorRepo;
        
        public  AuthorService(IAuthorRepo authorRepo)
        {
            _authorRepo = authorRepo;
        }

        public async Task<IEnumerable<Author>> GetAllAuthor()
        {
            return await _authorRepo.GetAll().ToListAsync();
                   
        }

        public async Task<Author> GetAuthor(int id) 
        {
            return await _authorRepo.GetById(id);
        }

        public async Task CreateAuthor(Author author)
        {
             await _authorRepo.Add(author);
        }
        
        public async Task UpdateAuthor(Author author)
        {
             await _authorRepo.Update(author);
        }
        
        public async Task DeleteAuthor(int id)
        {
            await _authorRepo.Delete(id);
        }




    }
}
