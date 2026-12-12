
using System.Data.Common;
using ExploreEgypt.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;

namespace ExploreEgypt.Infrastructure.Persistence.Interceptors;

/// <summary>
/// Monitors database commands and logs warnings when execution is slow.
/// </summary>
public sealed class SlowQueryInterceptor : DbCommandInterceptor
{
    private static readonly TimeSpan SlowCommandThreshold =
        TimeSpan.FromMilliseconds(500);

    private readonly ILogger<SlowQueryInterceptor> _logger;

    /// <summary>
    /// Initializes a new instance of the interceptor.
    /// </summary>
    /// <param name="logger">Logger used to record slow database commands.</param>
    public SlowQueryInterceptor(
        ILogger<SlowQueryInterceptor> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Checks the execution duration of a completed reader command.
    /// </summary>
    public override DbDataReader ReaderExecuted(
        DbCommand command,
        CommandExecutedEventData eventData,
        DbDataReader result)
    {
        LogIfSlow(command, eventData);
        return base.ReaderExecuted(command, eventData, result);
    }

    /// <summary>
    /// Checks the execution duration of an asynchronously completed reader command.
    /// </summary>
    public override ValueTask<DbDataReader> ReaderExecutedAsync(
        DbCommand command,
        CommandExecutedEventData eventData,
        DbDataReader result,
        CancellationToken cancellationToken = default)
    {
        LogIfSlow(command, eventData);

        return base.ReaderExecutedAsync(
            command,
            eventData,
            result,
            cancellationToken);
    }

    /// <summary>
    /// Checks the execution duration of a completed scalar command.
    /// </summary>
    public override object? ScalarExecuted(
        DbCommand command,
        CommandExecutedEventData eventData,
        object? result)
    {
        LogIfSlow(command, eventData);
        return base.ScalarExecuted(command, eventData, result);
    }

    /// <summary>
    /// Checks the execution duration of an asynchronously completed scalar command.
    /// </summary>
    public override ValueTask<object?> ScalarExecutedAsync(
        DbCommand command,
        CommandExecutedEventData eventData,
        object? result,
        CancellationToken cancellationToken = default)
    {
        LogIfSlow(command, eventData);

        return base.ScalarExecutedAsync(
            command,
            eventData,
            result,
            cancellationToken);
    }

    /// <summary>
    /// Checks the execution duration of a completed non-query command.
    /// </summary>
    public override int NonQueryExecuted(
        DbCommand command,
        CommandExecutedEventData eventData,
        int result)
    {
        LogIfSlow(command, eventData);
        return base.NonQueryExecuted(command, eventData, result);
    }

    /// <summary>
    /// Checks the execution duration of an asynchronously completed non-query command.
    /// </summary>
    public override ValueTask<int> NonQueryExecutedAsync(
        DbCommand command,
        CommandExecutedEventData eventData,
        int result,
        CancellationToken cancellationToken = default)
    {
        LogIfSlow(command, eventData);

        return base.NonQueryExecutedAsync(
            command,
            eventData,
            result,
            cancellationToken);
    }

    /// <summary>
    /// Logs a warning when a database command exceeds the configured threshold.
    /// </summary>
    /// <param name="command">The executed database command.</param>
    /// <param name="eventData">Execution information provided by EF Core.</param>
    private void LogIfSlow(
        DbCommand command,
        CommandExecutedEventData eventData)
    {
        if (eventData.Duration < SlowCommandThreshold)
        {
            return;
        }

        _logger.LogWarning(
            "Slow database command detected. Execution time: {ElapsedMilliseconds} ms. Command type: {CommandType}.",
            eventData.Duration.TotalMilliseconds,
            command.CommandType);
    }
}
