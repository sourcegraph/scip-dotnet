namespace Main;

public class ObjectCreation
{
    private ObjectCreation()
    {
    }

    public ObjectCreation(int x)
    {
    }

    public static ObjectCreation Private() => new ObjectCreation();
    public static ObjectCreation Overload() => new ObjectCreation(1);
    public static ObjectCreation TargetTyped() => new(1);
    public static Exception External() => new Exception("message");
}
