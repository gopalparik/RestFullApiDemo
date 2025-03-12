using RestFullApiDemo.Models;

namespace RestFullApiDemo.Infrastructure
{
    public interface IProduct
    {
        IEnumerable<Product> Get();
        Product GetById(int id);
        void Insert(Product product);
        void Update(Product product);
        void Delete(Product product);
    }
}
