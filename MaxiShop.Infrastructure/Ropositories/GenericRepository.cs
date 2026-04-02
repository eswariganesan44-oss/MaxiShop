using MaxiShop.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MaxiShop.Domain.Contracts;

using System.Linq.Expressions;
using MaxiShop.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace MaxiShop.Infrastructure.Ropositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseModel
    {
        protected readonly ApplicationDbContext _dbcontext;
        public GenericRepository(ApplicationDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }
        public async Task<T> CreateAsync(T entity)
        {
           var addedentity=await _dbcontext.Set<T>().AddAsync(entity);
            await _dbcontext.SaveChangesAsync();
            return addedentity.Entity;
        }

        public async Task DeleteAsync(T entity)
        {
            _dbcontext.Remove(entity);
            await _dbcontext.SaveChangesAsync();
            

        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
           return await _dbcontext.Set<T>().AsNoTracking(). ToListAsync();
        }

        public async Task<T> GetByIdAsync(Expression<Func<T, bool>> condition)
        {
            return await _dbcontext.Set<T>().AsNoTracking().FirstOrDefaultAsync(condition);
        }
    }

}
