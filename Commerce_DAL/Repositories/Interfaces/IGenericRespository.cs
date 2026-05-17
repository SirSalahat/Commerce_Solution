using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Commerce_DAL.Repositories.Interfaces
{
   public interface IGenericRespository<TEntity> where TEntity : class
    {
         public int Add(TEntity entity);
        public TEntity Get(int entity);
    }
}
