namespace Helpers;

public static class TestHelper
{
    public static void AssertEqual<T>(T expected, T actual)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
            throw new Exception($"Expected {expected}, got {actual}");

        Console.WriteLine("Test passed!");
    }
}
