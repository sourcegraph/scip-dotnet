  using System.Diagnostics.CodeAnalysis;
//      ^^^^^^ reference scip-dotnet nuget . . System/
//             ^^^^^^^^^^^ reference scip-dotnet nuget . . System/Diagnostics/
//                         ^^^^^^^^^^^^ reference scip-dotnet nuget . . System/Diagnostics/CodeAnalysis/
  using DiffPlex.DiffBuilder;
//      ^^^^^^^^ reference scip-dotnet nuget DiffPlex 1.9.0.0 DiffPlex/
//               ^^^^^^^^^^^ reference scip-dotnet nuget DiffPlex 1.9.0.0 DiffPlex/DiffBuilder/
  using DiffPlex.DiffBuilder.Model;
//      ^^^^^^^^ reference scip-dotnet nuget DiffPlex 1.9.0.0 DiffPlex/
//               ^^^^^^^^^^^ reference scip-dotnet nuget DiffPlex 1.9.0.0 DiffPlex/DiffBuilder/
//                           ^^^^^ reference scip-dotnet nuget DiffPlex 1.9.0.0 DiffPlex/DiffBuilder/Model/

  namespace Main;
//          ^^^^ reference scip-dotnet nuget . . Main/

  [SuppressMessage("ReSharper", "all")]
// ^^^^^^^^^^^^^^^ reference scip-dotnet nuget System.Runtime 10.0.0.0 System/Diagnostics/CodeAnalysis/SuppressMessageAttribute#`.ctor`().
  public class Packages
//             ^^^^^^^^ definition scip-dotnet nuget . . Main/Packages#
//                      documentation ```cs\nclass Packages\n```
  {
      DiffPaneModel Diff()
//    ^^^^^^^^^^^^^ reference scip-dotnet nuget DiffPlex 1.9.0.0 DiffPlex/DiffBuilder/Model/DiffPaneModel#
//                  ^^^^ definition scip-dotnet nuget . . Main/Packages#Diff().
//                       documentation ```cs\nprivate DiffPaneModel Packages.Diff()\n```
      {
          return InlineDiffBuilder.Diff("a", "b");
//               ^^^^^^^^^^^^^^^^^ reference scip-dotnet nuget DiffPlex 1.9.0.0 DiffPlex/DiffBuilder/InlineDiffBuilder#
//                                 ^^^^ reference scip-dotnet nuget DiffPlex 1.9.0.0 DiffPlex/DiffBuilder/InlineDiffBuilder#Diff().
      }
  }
