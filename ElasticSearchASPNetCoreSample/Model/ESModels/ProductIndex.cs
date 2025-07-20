namespace ElasticSearchASPNetCoreSample.Model.ESModels
{
    public class ProductIndex
    {
        public Guid id { get; set; } 

        public string name { get; set; }

        public string description { get; set; }

        public decimal Price { get; set; }
    }
}
