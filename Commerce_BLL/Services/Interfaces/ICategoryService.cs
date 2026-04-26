using Commerce_DAL.DTO.DTORequests;
using Commerce_DAL.DTO.DTOResponses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Commerce_BLL.Services.Interfaces
{
   public interface ICategoryService:IGenericService<CategoryRequest, CategoryResponse, Commerce_DAL.Models.Category>
    {


    }
}
