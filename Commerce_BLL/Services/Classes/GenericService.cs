using Commerce_BLL.Services.Interfaces;
using Commerce_DAL.DTO.DTOResponses;
using Commerce_DAL.Repositories.Classes;
using Commerce_DAL.Repositories.Interfaces;
using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Commerce_BLL.Services.Classes
{
    public class GenericService<TRequest, TResponse, TEntity> : IGenericService<TRequest, TResponse, TEntity> where TEntity : class
    {
        private readonly IGenericRespository<TEntity> _genericRespository;
    public GenericService(IGenericRespository<TEntity> genericRespository)
    {
            _genericRespository = genericRespository;
        }
    public int Add(TRequest request)
    {

        var Product = request.Adapt<TEntity>();
        if (Product == null)
        {
            throw new Exception("Product is Null");
        }
            var json = new ProductResponse()
            {

                Name = "Product1",

            };
            return _genericRespository.Add(Product);
    }
}
}
