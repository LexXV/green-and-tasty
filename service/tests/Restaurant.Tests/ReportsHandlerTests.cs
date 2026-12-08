using Amazon.Lambda.Core;
using Amazon.Lambda.SQSEvents;
using Moq;

namespace Restaurant.Tests;

public class ReportsHandlerTests
{
    [Fact]
    public async Task EmptyBatchReturnsNoFailuresAndProcessesNoRecords()
    {
        var processed = new List<SQSEvent.SQSMessage>();
        var handler = new ReportsHandler.Function(record =>
        {
            processed.Add(record);
            return Task.CompletedTask;
        });
        var batch = new SQSEvent { Records = [] };

        var response = await handler.FunctionHandler(batch, Mock.Of<ILambdaContext>());

        Assert.Empty(response.BatchItemFailures);
        Assert.Empty(processed);
    }
}
