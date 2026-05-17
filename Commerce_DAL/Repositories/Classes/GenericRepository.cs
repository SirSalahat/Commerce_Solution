using Commerce_DAL.ApplicationDbContextFolder;
using Commerce_DAL.Models;
using Commerce_DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Commerce_DAL.Repositories.Classes
{
  public  class GenericRepository<TEntity> : IGenericRespository<TEntity>where TEntity : class
    {
        private readonly ApplicationDbContext _context;

        public GenericRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public int Add(TEntity Entity)
        {

            if (Entity != null)
            {
                 _context.Set<TEntity>().Add(Entity);
                return _context.SaveChanges();
            }
            throw new Exception("Entity is Null");
        }

        public TEntity Get(int entity)
        {


           var product= _context.Set<TEntity>().Find(entity);
            return product;
        }
    }
}
