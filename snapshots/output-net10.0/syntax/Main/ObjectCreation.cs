  namespace Main;
//          ^^^^ reference scip-dotnet nuget . . Main/

  public class ObjectCreation
//             ^^^^^^^^^^^^^^ definition scip-dotnet nuget . . Main/ObjectCreation#
//                            documentation ```cs\nclass ObjectCreation\n```
  {
      private ObjectCreation()
//            ^^^^^^^^^^^^^^ definition scip-dotnet nuget . . Main/ObjectCreation#`.ctor`().
//                           documentation ```cs\nprivate ObjectCreation.ObjectCreation()\n```
      {
      }

      public ObjectCreation(int x)
//           ^^^^^^^^^^^^^^ definition scip-dotnet nuget . . Main/ObjectCreation#`.ctor`(+1).
//                          documentation ```cs\npublic ObjectCreation.ObjectCreation(int x)\n```
//                              ^ definition scip-dotnet nuget . . Main/ObjectCreation#`.ctor`(+1).(x)
//                                documentation ```cs\nint x\n```
      {
      }

      public static ObjectCreation Private() => new ObjectCreation();
//                  ^^^^^^^^^^^^^^ reference scip-dotnet nuget . . Main/ObjectCreation#
//                                 ^^^^^^^ definition scip-dotnet nuget . . Main/ObjectCreation#Private().
//                                         documentation ```cs\npublic static ObjectCreation ObjectCreation.Private()\n```
//                                              ^^^ reference scip-dotnet nuget . . Main/ObjectCreation#`.ctor`().
//                                                  ^^^^^^^^^^^^^^ reference scip-dotnet nuget . . Main/ObjectCreation#
      public static ObjectCreation Overload() => new ObjectCreation(1);
//                  ^^^^^^^^^^^^^^ reference scip-dotnet nuget . . Main/ObjectCreation#
//                                 ^^^^^^^^ definition scip-dotnet nuget . . Main/ObjectCreation#Overload().
//                                          documentation ```cs\npublic static ObjectCreation ObjectCreation.Overload()\n```
//                                               ^^^ reference scip-dotnet nuget . . Main/ObjectCreation#`.ctor`(+1).
//                                                   ^^^^^^^^^^^^^^ reference scip-dotnet nuget . . Main/ObjectCreation#
      public static ObjectCreation TargetTyped() => new(1);
//                  ^^^^^^^^^^^^^^ reference scip-dotnet nuget . . Main/ObjectCreation#
//                                 ^^^^^^^^^^^ definition scip-dotnet nuget . . Main/ObjectCreation#TargetTyped().
//                                             documentation ```cs\npublic static ObjectCreation ObjectCreation.TargetTyped()\n```
//                                                  ^^^ reference scip-dotnet nuget . . Main/ObjectCreation#`.ctor`(+1).
      public static Exception External() => new Exception("message");
//                  ^^^^^^^^^ reference scip-dotnet nuget System.Runtime 10.0.0.0 System/Exception#
//                            ^^^^^^^^ definition scip-dotnet nuget . . Main/ObjectCreation#External().
//                                     documentation ```cs\npublic static Exception ObjectCreation.External()\n```
//                                          ^^^ reference scip-dotnet nuget System.Runtime 10.0.0.0 System/Exception#`.ctor`(+2).
//                                              ^^^^^^^^^ reference scip-dotnet nuget System.Runtime 10.0.0.0 System/Exception#
  }
