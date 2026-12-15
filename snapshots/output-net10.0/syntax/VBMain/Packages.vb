  Imports System.Diagnostics.CodeAnalysis
'         ^^^^^^ reference scip-dotnet nuget . . System/
'                ^^^^^^^^^^^ reference scip-dotnet nuget . . System/Diagnostics/
'                            ^^^^^^^^^^^^ reference scip-dotnet nuget . . System/Diagnostics/CodeAnalysis/
  Imports DiffPlex.DiffBuilder
'         ^^^^^^^^ reference scip-dotnet nuget DiffPlex 1.9.0.0 DiffPlex/
'                  ^^^^^^^^^^^ reference scip-dotnet nuget DiffPlex 1.9.0.0 DiffPlex/DiffBuilder/
  Imports DiffPlex.DiffBuilder.Model
'         ^^^^^^^^ reference scip-dotnet nuget DiffPlex 1.9.0.0 DiffPlex/
'                  ^^^^^^^^^^^ reference scip-dotnet nuget DiffPlex 1.9.0.0 DiffPlex/DiffBuilder/
'                              ^^^^^ reference scip-dotnet nuget DiffPlex 1.9.0.0 DiffPlex/DiffBuilder/Model/

  Namespace VBMain
'           ^^^^^^ reference scip-dotnet nuget . . VBMain/VBMain/
      <SuppressMessage("ReSharper", "all")>
'      ^^^^^^^^^^^^^^^ reference scip-dotnet nuget System.Runtime 10.0.0.0 System/Diagnostics/CodeAnalysis/SuppressMessageAttribute#`.ctor`().
      Public Class Packages
'                  ^^^^^^^^ definition scip-dotnet nuget . . VBMain/VBMain/Packages#
'                           documentation ```vb\nClass Packages\n```
          Private Function Diff() As DiffPaneModel
'                          ^^^^ definition scip-dotnet nuget . . VBMain/VBMain/Packages#Diff().
'                               documentation ```vb\nPrivate Function Packages.Diff() As DiffPaneModel\n```
'                                    ^^^^^^^^^^^^^ reference scip-dotnet nuget DiffPlex 1.9.0.0 DiffPlex/DiffBuilder/Model/DiffPaneModel#
              Return InlineDiffBuilder.Diff("a", "b")
'                    ^^^^^^^^^^^^^^^^^ reference scip-dotnet nuget DiffPlex 1.9.0.0 DiffPlex/DiffBuilder/InlineDiffBuilder#
'                                      ^^^^ reference scip-dotnet nuget DiffPlex 1.9.0.0 DiffPlex/DiffBuilder/InlineDiffBuilder#Diff().
          End Function
      End Class
  End Namespace
