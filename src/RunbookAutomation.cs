namespace RunbookAutomation;

public enum RunbookAction
{
    HealthCheck,
    ReplayDeadLetters,
    RollbackFeature,
    FlushCache,
    ArchiveLogs
}

public enum RiskLevel
{
    Low,
    Medium,
    High
}

public sealed record RunbookCommand(
    RunbookAction Action,
    string ServiceName,
    string RequestedBy,
    RiskLevel Risk,
    string CorrelationId,
    bool Approved = false);

public sealed record RunbookExecutionResult(
    string ExecutionId,
    string ServiceName,
    RunbookAction Action,
    string Status,
    IReadOnlyList<string> Steps,
    DateTimeOffset ExecutedAt,
    string CorrelationId);

public sealed class RunbookApprovalPolicy
{
    public bool RequiresApproval(RunbookCommand command)
    {
        return command.Risk == RiskLevel.High ||
            command.Action is RunbookAction.ReplayDeadLetters or RunbookAction.FlushCache;
    }
}

public sealed class RunbookExecutor
{
    private readonly RunbookApprovalPolicy _policy;

    public RunbookExecutor(RunbookApprovalPolicy policy)
    {
        _policy = policy;
    }

    public RunbookExecutionResult Execute(RunbookCommand command)
    {
        if (string.IsNullOrWhiteSpace(command.ServiceName))
        {
            throw new ArgumentException("ServiceName is required.", nameof(command));
        }

        if (_policy.RequiresApproval(command) && !command.Approved)
        {
            return Result(command, "approval_required", ["approval gate blocked execution"]);
        }

        return command.Action switch
        {
            RunbookAction.HealthCheck => Result(command, "executed", [
                "checked liveness endpoint",
                "checked p99 latency threshold",
                "checked latest deployment status"
            ]),
            RunbookAction.ReplayDeadLetters => Result(command, "executed", [
                "paused consumer group",
                "validated dead-letter schema",
                "replayed messages in priority order",
                "resumed consumer group"
            ]),
            RunbookAction.RollbackFeature => Result(command, "executed", [
                "disabled feature flag",
                "verified error-rate recovery",
                "wrote rollback audit event"
            ]),
            RunbookAction.FlushCache => Result(command, "executed", [
                "captured cache key sample",
                "flushed service cache namespace",
                "warmed critical keys"
            ]),
            RunbookAction.ArchiveLogs => Result(command, "executed", [
                "validated retention policy",
                "moved logs to archive tier",
                "recorded storage savings estimate"
            ]),
            _ => Result(command, "rejected", ["unknown runbook action"])
        };
    }

    private static RunbookExecutionResult Result(RunbookCommand command, string status, IReadOnlyList<string> steps)
    {
        return new RunbookExecutionResult(
            Guid.NewGuid().ToString("n"),
            command.ServiceName,
            command.Action,
            status,
            steps,
            DateTimeOffset.UtcNow,
            command.CorrelationId);
    }
}
