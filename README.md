# CloudAudit Lab 13 — Singleton and Facade

Requires the .NET 8 SDK. Run from this folder:

```sh
dotnet run
```

The driver checks that both singletons initialize only on first access and return a shared instance across parallel requests. It also verifies that the facade authenticates, evaluates rules, and generates a report in order, and stops immediately when authentication fails.

The demo uses local sample data and console output. It requires no cloud credentials or external services. A failed verification exits with an error.
