using Amazon.Lambda.Core;
using Amazon.Lambda.Serialization.SystemTextJson;

[assembly: LambdaSerializer(typeof(DefaultLambdaJsonSerializer))]

namespace ReportSender;

public class Function(TimeProvider clock, Func<DateOnly, Task> deliver)
{
    public Function() : this(TimeProvider.System, static _ => Task.CompletedTask)
    {
    }

    public async Task FunctionHandler(ILambdaContext context)
    {
        var date = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        await deliver(date);
    }
}
