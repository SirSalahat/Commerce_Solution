using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Commerce_DAL.Models
{          
    

    public class Product
           {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        [JsonIgnore]
        public int Count { get; set; }
       
        public int CategoryId { get; set; }
        public Category Category { get; set; }
     

    }
}
