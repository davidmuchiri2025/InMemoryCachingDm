using InMemoryCachingDm.DTOs;
using InMemoryCachingDm.Models;

namespace InMemoryCachingDm.Services.Abstract
{
    public interface IProductService
    {
        Task<Product> Get(Guid id);
        Task<List<Product>> GetAll();
        Task<Product> Add(ProductCreationDto product);
        }
    }
