using Amazon.Lambda.Core;
using Moq;

namespace Restaurant.Tests;

public class ReportSenderTests
{
    [Fact]
    public async Task AwaitsOneDeliveryForTheUtcDate()
    {
        var instant = new DateTimeOffset(2031, 2, 3, 0, 15, 0, TimeSpan.Zero);
        var clock = new Mock<TimeProvider>();
        clock.Setup(provider => provider.GetUtcNow()).Returns(instant);

        var dates = new List<DateOnly>();
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var timeout = TimeSpan.FromSeconds(10);
        var handler = new ReportSender.Function(clock.Object, date =>
        {
            dates.Add(date);
            started.TrySetResult();
            return release.Task;
        });

        var invocation = handler.FunctionHandler(Mock.Of<ILambdaContext>());
        try
        {
            await started.Task.WaitAsync(timeout);
            Assert.False(invocation.IsCompleted);
        }
        finally
        {
            release.TrySetResult();
        }

        await invocation.WaitAsync(timeout);
        Assert.Equal(new DateOnly(2031, 2, 3), Assert.Single(dates));
    }
}
