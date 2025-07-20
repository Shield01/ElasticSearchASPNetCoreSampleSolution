using Elastic.Clients.Elasticsearch;
using ElasticSearchASPNetCoreSample.Configuration;
using ElasticSearchASPNetCoreSample.Model;
using Microsoft.Extensions.Options;

namespace ElasticSearchASPNetCoreSample.Services
{
    public class ElasticService : IElasticService
    {
        private readonly ElasticsearchClient _client;
        private readonly ElasticSettings _elasticSettings;

        public ElasticService(IOptions<ElasticSettings> optionsMonitor)
        {
            _elasticSettings = optionsMonitor.Value;

            var settings = new ElasticsearchClientSettings(new Uri(_elasticSettings.Url))

                .DefaultIndex(_elasticSettings.DefaultIndex);

            _client = new ElasticsearchClient(settings);
        }

        public async Task<bool> AddOrUpdate(Product product)
        {
            var response = await _client.IndexAsync(product, idx =>
            {
            idx.Index(_elasticSettings.DefaultIndex)

            .OpType(OpType.Index);
            });

            return response.IsValidResponse;
        }

        public async Task<bool> AddOrUpdateBulk(IEnumerable<Product> products, string indexName)
        {
            var response = await _client.BulkAsync(b => b.Index(_elasticSettings.DefaultIndex)

            .UpdateMany(products, (productUpdateDescriptor, product) => productUpdateDescriptor.Doc(product)

            .DocAsUpsert(true)));

            return response.IsValidResponse;
        }

        public async Task CreateIndexIfNotExistAsync(string indexName)
        {
            if (!_client.Indices.Exists(indexName).Exists)
            {
                await _client.Indices.CreateAsync(indexName);
            }
        }

        public async Task<long?> DeleteAll()
        {
            var response = await _client.DeleteByQueryAsync<Product>(requestDescriptor =>
            {
                requestDescriptor.Indices(_elasticSettings.DefaultIndex);
            });

            return response.IsValidResponse ? response.Deleted : default;
        }

        public async Task<bool> DeleteProduct(Guid productId)
        {
            var response = await _client.DeleteAsync<Product>(productId, requestDescriptor =>
            {
                requestDescriptor.Index(_elasticSettings.DefaultIndex);
            });

            return response.IsValidResponse;
        }

        public async Task<Product?> Get(Guid productId)
        {
            var response = await _client.GetAsync<Product>(productId, requestDescriptor =>
            {
                requestDescriptor.Index(_elasticSettings.DefaultIndex);
            });

            return response.IsValidResponse ? response.Source : default;
        }

        public async Task<IEnumerable<Product>?> GetAllProducts()
        {
            var response = await _client.SearchAsync<Product>(requestDescriptor =>
            {
                requestDescriptor.Indices(_elasticSettings.DefaultIndex);
            });

            return response.IsValidResponse ? response.Documents.ToList() : default;
        }
    }
}
