using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Invocation;
using Blackbird.Applications.Sdk.Common.Metadata;

namespace Apps.BuilderIo;

public class Application(InvocationContext context) : BaseInvocable(context), IApplication, ICategoryProvider
{
    public string Name => "Builder.io";

    public IEnumerable<ApplicationCategory> Categories
    {
        get => [ApplicationCategory.Cms];
        set { }
    }

    public T GetInstance<T>() => throw new NotSupportedException($"Service {typeof(T).Name} is not supported.");
}
