using CloudAudit.Lab13;

if (ScannerConfigManager.IsInitialized || DatabaseConnection.IsInitialized)
    throw new InvalidOperationException("Singletons must start uninitialized.");

var configs = new ScannerConfigManager[64];
var databases = new DatabaseConnection[64];
Parallel.For(0, configs.Length, index =>
{
    configs[index] = ScannerConfigManager.Instance;
    databases[index] = DatabaseConnection.Instance;
});

if (!ScannerConfigManager.IsInitialized || !DatabaseConnection.IsInitialized ||
    configs.Any(config => !ReferenceEquals(config, configs[0])) ||
    databases.Any(database => !ReferenceEquals(database, databases[0])))
{
    throw new InvalidOperationException("Parallel requests did not share both singleton instances.");
}

Console.WriteLine($"Lazy singletons verified: {configs[0].Ruleset}, {databases[0].DataSource}");

var steps = new List<string>();
var facade = new CloudScanFacade(step =>
{
    steps.Add(step);
    Console.WriteLine($"  {step}");
});

ScanResult accepted = facade.Scan(new("demo-aws", HasReadAccess: true, AllowsPublicStorage: true));
if (!accepted.Succeeded || !accepted.Message.Contains("Public storage access") ||
    !steps.SequenceEqual(new[] { "CloudAuthService", "RuleEvaluationEngine", "ReportGenerator" }))
{
    throw new InvalidOperationException("The facade did not produce the expected report.");
}
Console.WriteLine(accepted.Message);

steps.Clear();
ScanResult denied = facade.Scan(new("restricted-aws", HasReadAccess: false, AllowsPublicStorage: true));
if (denied.Succeeded || !denied.Message.Contains("read access") ||
    !steps.SequenceEqual(new[] { "CloudAuthService" }))
{
    throw new InvalidOperationException("The facade must stop after an authentication failure.");
}
Console.WriteLine(denied.Message);
