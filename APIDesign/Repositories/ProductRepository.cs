namespace ApiDemo.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly List<Product> _products = new()
        {
            new Product { Id = 1, Name = "Laptop", Price = 35000000, Description = "Laptop gaming" },
            new Product { Id = 2, Name = "Phone", Price = 25000000, Description = "Smartphone" },
            new Product { Id = 3, Name = "Tablet", Price = 18000000, Description = "Tablet 10 inch" }
        };

        private int _nextId = 4;

        public IEnumerable<Product> GetAll() => _products;

        public Product? GetById(int id) => _products.FirstOrDefault(p => p.Id == id);

        public Product Add(Product product)
        {
            product.Id = _nextId++;
            _products.Add(product);
            return product;
        }

        public bool Update(int id, Product product)
        {
            var existing = GetById(id);
            if (existing is null) return false;

            existing.Name = product.Name;
            existing.Price = product.Price;
            existing.Description = product.Description;
            return true;
        }

        public bool Delete(int id)
        {
            var existing = GetById(id);
            if (existing is null) return false;

            _products.Remove(existing);
            return true;
        }
    }
}
