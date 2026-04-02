using MaxiShop.Domain.Contracts;
using MaxiShop.Domain.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MaxiShop.Domain.Contracts;
using MaxiShop.Infrastructure.DbContexts;

namespace MaxiShop.Infrastructure.Ropositories
{
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(ApplicationDbContext dbcontext) : base(dbcontext)
        {
        }
        public async Task UpdateAsync(Category category)
        {
            _dbcontext.Update(category);
            await _dbcontext.SaveChangesAsync();
        }
    }
}
