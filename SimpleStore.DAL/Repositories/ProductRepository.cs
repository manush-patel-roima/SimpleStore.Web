using SimpleStore.DAL;
using SimpleStore.DAL.Models;
using System.Collections.Generic;
using System.Linq;

namespace SimpleStore.DAL.Repositories
{
    public class ProductRepository: IProductRepository
    {
        private readonly AppDbContext _context;
        public ProductRepository(AppDbContext context) { 
            _context = context; 
        }
        public IEnumerable<Product> GetAll() => _context.Products.ToList();
        public Product GetById(int id) => _context.Products.Find(id);
        public void Add(Product product) { 
            _context.Products.Add(product);
            _context.SaveChanges(); 
        }
        public void Update(Product product) {
            _context.Products.Update(product);
            _context.SaveChanges(); 
        }
        public void Delete(int id) {
            var p = _context.Products.Find(id);
            if (p != null) {
                _context.Products.Remove(p);
                _context.SaveChanges(); 
            } 
        }
    }
}

