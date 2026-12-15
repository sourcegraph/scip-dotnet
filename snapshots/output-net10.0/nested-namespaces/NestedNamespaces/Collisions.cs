  // Two types with the same name in namespaces that share their last segment (issue #85).
  // Each symbol must carry its full namespace so the two stay distinct.
  namespace Shop.Models.Products
//          ^^^^ reference scip-dotnet nuget . . Shop/
//               ^^^^^^ reference scip-dotnet nuget . . Shop/Models/
//                      ^^^^^^^^ reference scip-dotnet nuget . . Shop/Models/Products/
  {
      public class Product
//                 ^^^^^^^ definition scip-dotnet nuget . . Shop/Models/Products/Product#
//                         documentation ```cs\nclass Product\n```
      {
          public string Sku { get; set; } = "";
//                      ^^^ definition scip-dotnet nuget . . Shop/Models/Products/Product#Sku.
//                          documentation ```cs\npublic string Product.Sku { get; set; }\n```
      }
  }

  namespace Shop.Models.Marketplace.Products
//          ^^^^ reference scip-dotnet nuget . . Shop/
//               ^^^^^^ reference scip-dotnet nuget . . Shop/Models/
//                      ^^^^^^^^^^^ reference scip-dotnet nuget . . Shop/Models/Marketplace/
//                                  ^^^^^^^^ reference scip-dotnet nuget . . Shop/Models/Marketplace/Products/
  {
      public class Product
//                 ^^^^^^^ definition scip-dotnet nuget . . Shop/Models/Marketplace/Products/Product#
//                         documentation ```cs\nclass Product\n```
      {
          public string ListingId { get; set; } = "";
//                      ^^^^^^^^^ definition scip-dotnet nuget . . Shop/Models/Marketplace/Products/Product#ListingId.
//                                documentation ```cs\npublic string Product.ListingId { get; set; }\n```
      }
  }

  namespace Shop.Services
//          ^^^^ reference scip-dotnet nuget . . Shop/
//               ^^^^^^^^ reference scip-dotnet nuget . . Shop/Services/
  {
      using CatalogProduct = Shop.Models.Products.Product;
//                           ^^^^ reference scip-dotnet nuget . . Shop/
//                                ^^^^^^ reference scip-dotnet nuget . . Shop/Models/
//                                       ^^^^^^^^ reference scip-dotnet nuget . . Shop/Models/Products/
//                                                ^^^^^^^ reference scip-dotnet nuget . . Shop/Models/Products/Product#
      using MarketplaceProduct = Shop.Models.Marketplace.Products.Product;
//                               ^^^^ reference scip-dotnet nuget . . Shop/
//                                    ^^^^^^ reference scip-dotnet nuget . . Shop/Models/
//                                           ^^^^^^^^^^^ reference scip-dotnet nuget . . Shop/Models/Marketplace/
//                                                       ^^^^^^^^ reference scip-dotnet nuget . . Shop/Models/Marketplace/Products/
//                                                                ^^^^^^^ reference scip-dotnet nuget . . Shop/Models/Marketplace/Products/Product#

      public static class Mapper
//                        ^^^^^^ definition scip-dotnet nuget . . Shop/Services/Mapper#
//                               documentation ```cs\nclass Mapper\n```
      {
          public static MarketplaceProduct ToListing(CatalogProduct product) => new() { ListingId = product.Sku };
//                      ^^^^^^^^^^^^^^^^^^ reference scip-dotnet nuget . . Shop/Models/Marketplace/Products/Product#
//                                         ^^^^^^^^^ definition scip-dotnet nuget . . Shop/Services/Mapper#ToListing().
//                                                   documentation ```cs\npublic static Product Mapper.ToListing(Product product)\n```
//                                                   ^^^^^^^^^^^^^^ reference scip-dotnet nuget . . Shop/Models/Products/Product#
//                                                                  ^^^^^^^ definition scip-dotnet nuget . . Shop/Services/Mapper#ToListing().(product)
//                                                                          documentation ```cs\nProduct product\n```
//                                                                                      ^^^^^^^^^ reference scip-dotnet nuget . . Shop/Models/Marketplace/Products/Product#ListingId.
//                                                                                                  ^^^^^^^ reference scip-dotnet nuget . . Shop/Services/Mapper#ToListing().(product)
//                                                                                                          ^^^ reference scip-dotnet nuget . . Shop/Models/Products/Product#Sku.
      }
  }
