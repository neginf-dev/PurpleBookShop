using DataAccess.Context;
using DataAccess.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DataAccess.Repository
{
    public  class AuthorRepo : IAuthorRepo
    {
        private BookDbContext _BookDb;
        public AuthorRepo(BookDbContext BookDb) 
        {
            _BookDb = BookDb;
        }


        public async Task Add(Author author)
        {
            _BookDb.Authors.Add(author);
            await _BookDb.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {

            var author = await GetById(id);
            _BookDb.Authors.Remove(author);
            await _BookDb.SaveChangesAsync();
        }



        public async Task<IQueryable<Author>> GetAll()
        {
            return _BookDb.Authors.AsQueryable();
        }



        public async Task<Author> GetById(int id)
        {
            return await _BookDb.Authors.FindAsync(id);
        }

        public async Task Update(Author author)
        {
            _BookDb.Authors.Update(author);
            await _BookDb.SaveChangesAsync();
        }

        IQueryable<Author> IAuthorRepo.GetAll()
        {
            throw new NotImplementedException();
        }
    }
}
