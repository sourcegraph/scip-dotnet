  namespace Shop.FileScoped.Inner;
//          ^^^^ reference scip-dotnet nuget . . Shop/
//               ^^^^^^^^^^ reference scip-dotnet nuget . . Shop/FileScoped/
//                          ^^^^^ reference scip-dotnet nuget . . Shop/FileScoped/Inner/

  public class Widget
//             ^^^^^^ definition scip-dotnet nuget . . Shop/FileScoped/Inner/Widget#
//                    documentation ```cs\nclass Widget\n```
  {
      public Shop.Models.Products.Product? Source { get; set; }
//           ^^^^ reference scip-dotnet nuget . . Shop/
//                ^^^^^^ reference scip-dotnet nuget . . Shop/Models/
//                       ^^^^^^^^ reference scip-dotnet nuget . . Shop/Models/Products/
//                                ^^^^^^^ reference scip-dotnet nuget . . Shop/Models/Products/Product#
//                                         ^^^^^^ definition scip-dotnet nuget . . Shop/FileScoped/Inner/Widget#Source.
//                                                documentation ```cs\npublic Product? Widget.Source { get; set; }\n```
  }
