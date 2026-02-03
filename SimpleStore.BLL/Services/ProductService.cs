using SimpleStore.DAL.Models;
using SimpleStore.DAL.Repositories;
using System;
using System.Collections.Generic;

namespace SimpleStore.BLL.Services
{
    public class ProductService: IProductService
    {
        private readonly IProductRepository _repo;
        public ProductService(IProductRepository repo) {
            _repo = repo; 
        }
        public IEnumerable<Product> GetAllProducts()
        {
            return _repo.GetAll();
        }
        public Product GetProduct(int id)
        {
            return _repo.GetById(id);
        }
        public void AddProduct(Product p)
        {
            if (p.Name != null && p.Name.Contains("Price must be positive"))
            {
                throw new Exception("Product name cannot contain 'Price must be positive.'");
            }
            _repo.Add(p);
        }
        public void UpdateProduct(Product p)
        {
             _repo.Update(p);
        }
        public void DeleteProduct(int id)
        {
            _repo.Delete(id);
        }
        
    }
}

