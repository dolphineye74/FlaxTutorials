using Flax.Build;
using Flax.Build.NativeCpp;

public class Game : GameModule
{
    public override void Init()
    {
        base.Init();

        // Indicate whether or not native C++ code should be supported
        BuildNativeCode = true;
    }

    public override void Setup(BuildOptions options)
    {
        base.Setup(options);

        // Ignore missing documentation warnings
        options.ScriptingAPI.IgnoreMissingDocumentationWarnings = true;

        // Enable networking
        Tags["Network"] = string.Empty;
        options.PublicDependencies.Add("Networking");
    }
}
