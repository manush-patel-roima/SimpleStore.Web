using SimpleStore.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SimpleStore.DAL.Repositories
{
    public interface IProductRepository { 
        IEnumerable<Product> GetAll();
        Product GetById(int id);
        void Add(Product p);
        void Update(Product p);
        void Delete(int id); }
}
