using RunbookAutomation;

var executor = new RunbookExecutor(new RunbookApprovalPolicy());

var blocked = executor.Execute(new RunbookCommand(
    RunbookAction.ReplayDeadLetters,
    "payments-consumer",
    "on-call",
    RiskLevel.High,
    "corr-1"));

AssertEqual("approval_required", blocked.Status, "high-risk replay should require approval");

var executed = executor.Execute(new RunbookCommand(
    RunbookAction.ReplayDeadLetters,
    "payments-consumer",
    "on-call",
    RiskLevel.High,
    "corr-2",
    Approved: true));

AssertEqual("executed", executed.Status, "approved replay should execute");
AssertTrue(executed.Steps.Contains("replayed messages in priority order"), "replay steps should be explicit");

Console.WriteLine("PASS runbook approval and execution behavior");

static void AssertTrue(bool condition, string message)
{
    if (!condition)
    {
        throw new InvalidOperationException(message);
    }
}

static void AssertEqual<T>(T expected, T actual, string message)
{
    if (!EqualityComparer<T>.Default.Equals(expected, actual))
    {
        throw new InvalidOperationException($"{message}. Expected {expected}, got {actual}.");
    }
}
