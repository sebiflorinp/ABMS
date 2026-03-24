namespace Application.Utils;

public static class IdCounter
{
    private static int currentCount = 0;
    
    public static int GetId()
    {
        return ++currentCount;
    }
}