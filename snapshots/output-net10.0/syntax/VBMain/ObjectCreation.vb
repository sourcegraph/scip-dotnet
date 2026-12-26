  Namespace VBMain
'           ^^^^^^ reference scip-dotnet nuget . . VBMain/
      Public Class ObjectCreation
'                  ^^^^^^^^^^^^^^ definition scip-dotnet nuget . . VBMain/ObjectCreation#
'                                 documentation ```vb\nClass ObjectCreation\n```
          Private Sub New()
'                     ^^^ definition scip-dotnet nuget . . VBMain/ObjectCreation#`.ctor`().
'                         documentation ```vb\nPrivate Sub ObjectCreation.New()\n```
          End Sub

          Public Sub New(x As Integer)
'                    ^^^ definition scip-dotnet nuget . . VBMain/ObjectCreation#`.ctor`(+1).
'                        documentation ```vb\nPublic Sub ObjectCreation.New(x As Integer)\n```
'                        ^ definition scip-dotnet nuget . . VBMain/ObjectCreation#`.ctor`(+1).(x)
'                          documentation ```vb\nx As Integer\n```
          End Sub

          Public Shared Function Overload() As ObjectCreation
'                                ^^^^^^^^ definition scip-dotnet nuget . . VBMain/ObjectCreation#Overload().
'                                         documentation ```vb\nPublic Shared Function ObjectCreation.Overload() As ObjectCreation\n```
'                                              ^^^^^^^^^^^^^^ reference scip-dotnet nuget . . VBMain/ObjectCreation#
              Dim first As New ObjectCreation()
'                 ^^^^^ definition local 0
'                       documentation ```vb\nfirst As Class ObjectCreation\n```
'                          ^^^ reference scip-dotnet nuget . . VBMain/ObjectCreation#`.ctor`().
'                              ^^^^^^^^^^^^^^ reference scip-dotnet nuget . . VBMain/ObjectCreation#
              Return New ObjectCreation(1)
'                    ^^^ reference scip-dotnet nuget . . VBMain/ObjectCreation#`.ctor`(+1).
'                        ^^^^^^^^^^^^^^ reference scip-dotnet nuget . . VBMain/ObjectCreation#
          End Function
      End Class
  End Namespace
