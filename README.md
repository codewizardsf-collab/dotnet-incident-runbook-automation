# .NET Incident Runbook Automation

ASP.NET/C# project for the .NET resume track. It models runbook-as-code workflows for common production incidents: queue replay, cache flush, feature rollback, log archive cleanup, and service health checks.

## Resume Fit

- Hangfire/Azure Functions style incident automation.
- On-call remediation workflows and auditability.
- Platform reliability ownership for internal engineering teams.

## Current Scope

- C# domain commands for runbook execution.
- Approval rules before risky remediation steps.
- Structured execution result model for audit logs.

## Production Next Steps

- Add ASP.NET Core API endpoints.
- Persist executions to SQL Server.
- Add Slack or Teams trigger adapters.
- Add Azure Function timer/manual triggers.
