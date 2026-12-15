// Two types with the same name in namespaces that share their last segment (issue #85).
// Each symbol must carry its full namespace so the two stay distinct.
namespace Shop.Models.Products
{
    public class Product
    {
        public string Sku { get; set; } = "";
    }
}

namespace Shop.Models.Marketplace.Products
{
    public class Product
    {
        public string ListingId { get; set; } = "";
    }
}

namespace Shop.Services
{
    using CatalogProduct = Shop.Models.Products.Product;
    using MarketplaceProduct = Shop.Models.Marketplace.Products.Product;

    public static class Mapper
    {
        public static MarketplaceProduct ToListing(CatalogProduct product) => new() { ListingId = product.Sku };
    }
}
