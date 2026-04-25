using System.Runtime.CompilerServices;

namespace EnumsIgnoredBehaviour;

public static class VerifyModuleInitializer
{
    [ModuleInitializer]
    public static void Initialize()
    {
        // Use default Verify settings to demonstrate enum behavior
    }
}
