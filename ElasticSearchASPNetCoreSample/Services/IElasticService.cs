using ElasticSearchASPNetCoreSample.Model;

namespace ElasticSearchASPNetCoreSample.Services
{
    public interface IElasticService
    {
        //Create Index
        Task CreateIndexIfNotExistAsync(string indexName);

        Task<bool> AddOrUpdate(Product product);

        Task<bool> AddOrUpdateBulk(IEnumerable<Product> products, string indexName);

        Task<Product?> Get(Guid productId);

        Task<IEnumerable<Product>?> GetAllProducts();

        Task<bool> DeleteProduct(Guid productId);

        Task<long?> DeleteAll();
    }
}