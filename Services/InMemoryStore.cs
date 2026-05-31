using WebApplication2.Models;

namespace WebApplication2.Services;

public class InMemoryStore
{
    private readonly object _usersLock = new();
    private readonly object _productsLock = new();
    private int _userId = 0;
    private int _productId = 0;

    private readonly List<AppUser> _users = new();
    private readonly List<Product> _products = new();

    public bool UsernameExists(string username)
    {
        lock (_usersLock)
        {
            return _users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        }
    }

    public AppUser AddUser(string username, string passwordHash, string passwordSalt, string role)
    {
        lock (_usersLock)
        {
            var user = new AppUser
            {
                Id = ++_userId,
                Username = username,
                PasswordHash = passwordHash,
                PasswordSalt = passwordSalt,
                Role = role
            };

            _users.Add(user);
            return user;
        }
    }

    public AppUser? GetUserByUsername(string username)
    {
        lock (_usersLock)
        {
            return _users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        }
    }

    public IReadOnlyList<Product> GetProducts()
    {
        lock (_productsLock)
        {
            return _products.ToList();
        }
    }

    public Product AddProduct(string name, string description, decimal price)
    {
        lock (_productsLock)
        {
            var product = new Product
            {
                Id = ++_productId,
                Name = name,
                Description = description,
                Price = price
            };

            _products.Add(product);
            return product;
        }
    }
}
