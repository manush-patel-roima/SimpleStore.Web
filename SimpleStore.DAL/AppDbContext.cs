using Microsoft.EntityFrameworkCore;
using SimpleStore.DAL.Models;
using System.Collections.Generic;

namespace SimpleStore.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Product> Products { get; set; }
    }
}

