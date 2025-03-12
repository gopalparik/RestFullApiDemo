using RestFullApiDemo.Data;
using RestFullApiDemo.Models;

namespace RestFullApiDemo.Infrastructure
{
    public class ProductRepo : IProduct
    {
        private readonly ApplicationDBContext _context;

        public ProductRepo(ApplicationDBContext context)
        {
            _context = context;
        }

        public void Delete(Product product)
        {
            _context.Products.Remove(product);
            _context.SaveChanges();
        }

        public IEnumerable<Product> Get()
        {
            return _context.Products;
        }

        public Product GetById(int id)
        {
            return _context.Products.Find(id);
        }

        public void Insert(Product product)
        {
            _context.Products.Add(product);
            _context.SaveChanges();
        }

        public void Update(Product product)
        {
            _context.Products.Update(product);
            _context.SaveChanges();
        }
    }
}
