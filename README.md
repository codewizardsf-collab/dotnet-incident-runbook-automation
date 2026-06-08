# .NET Incident Runbook Automation

A C# runbook automation domain for controlled incident remediation workflows such as queue replay, cache flush, feature rollback, health checks, and log archival.

## Stack

.NET 8, C#, incident response, runbook automation

## Problem

Manual incident response is slow and inconsistent. This project turns operational runbooks into auditable commands with approval gates for risky actions.

## Architecture

- RunbookCommand captures action, service, requester, risk level, and correlation ID.
- RunbookApprovalPolicy blocks risky operations until approved.
- RunbookExecutor produces structured execution results for audit logging.

## Implemented Production Readiness

- CI runs the C# test runner on every push.
- High-risk commands require explicit approval.
- Execution results carry correlation IDs and step-level detail.

## Run And Test

```powershell
dotnet run --project tests\RunbookAutomation.Tests.csproj
```

## Quality Gates

- Project-specific GitHub Actions workflow included under .github/workflows/ci.yml.
- Generated build outputs and dependency folders are excluded through .gitignore.
- Tests and validation commands are intentionally small enough to run during code review.

## Production Extension Points

- Add ASP.NET Core endpoints.
- Persist executions to SQL Server.
- Add Slack or Teams trigger adapters.

## Repository Hygiene

This repository contains original portfolio code only. It does not include employer source code, private resumes, generated binaries, local credentials, or large media files.

