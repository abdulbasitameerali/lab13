namespace CloudAudit.Lab13;

sealed record CloudAccount(string Name, bool HasReadAccess, bool AllowsPublicStorage);
sealed record ScanResult(bool Succeeded, string Message);

sealed class CloudAuthService
{
    public bool Authenticate(CloudAccount account) => account.HasReadAccess;
}

sealed class RuleEvaluationEngine
{
    public string[] Evaluate(CloudAccount account) =>
        account.AllowsPublicStorage ? ["Public storage access is enabled."] : [];
}

sealed class ReportGenerator
{
    public string Generate(CloudAccount account, string ruleset, string[] findings)
    {
        string summary = findings.Length == 0 ? "No findings." : string.Join(" ", findings);
        return $"{account.Name} ({ruleset}): {summary}";
    }
}

sealed class CloudScanFacade(Action<string> trace)
{
    private readonly CloudAuthService auth = new();
    private readonly RuleEvaluationEngine rules = new();
    private readonly ReportGenerator reports = new();

    public ScanResult Scan(CloudAccount account)
    {
        trace("CloudAuthService");
        if (!auth.Authenticate(account))
        {
            return new(false, $"Authentication failed for {account.Name}: read access is required.");
        }

        trace("RuleEvaluationEngine");
        string[] findings = rules.Evaluate(account);
        trace("ReportGenerator");
        string report = reports.Generate(account, ScannerConfigManager.Instance.Ruleset, findings);
        return new(true, report);
    }
}
