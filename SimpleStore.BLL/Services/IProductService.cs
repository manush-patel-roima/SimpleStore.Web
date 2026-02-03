using SimpleStore.DAL.Models;
using SimpleStore.DAL.Repositories;
using System;
using System.Collections.Generic;
namespace SimpleStore.BLL.Services
{
    public interface IProductService
    {
        IEnumerable<Product> GetAllProducts();
        Product GetProduct(int id);
        void AddProduct(Product p);
        void UpdateProduct(Product p);
        void DeleteProduct(int id);
        
    }
}
