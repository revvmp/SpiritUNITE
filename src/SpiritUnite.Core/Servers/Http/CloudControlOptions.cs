namespace SpiritUnite.Servers.Http;

public sealed class CloudControlOptions
{
    public const string SectionName = "CloudControl";

    public bool CloseEmulatorForbid { get; init; } = true;
}
