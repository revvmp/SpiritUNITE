using System.Globalization;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace SpiritUnite.Servers.Http;

public static class CloudControlEndpoints
{
    public const string GetConfigPath = "/cfgpush/getConfig";
    public const string CloseEmulatorForbidKey = "CloseEmulatorForbid";

    private const long GameId = 669535640;
    private const int Succeeded = 0;
    private const int OfficialNextGapSeconds = 3600;
    private const int OfficialRuleId = 122;
    private const string EnabledValue = "1";

    public static void Map(WebApplication app) => app.MapGet(GetConfigPath, GetConfig);

    private static IResult GetConfig(HttpRequest request, IOptionsMonitor<CloudControlOptions> options, ILoggerFactory loggers)
    {
        var settings = options.CurrentValue;
        var projectVars = new Dictionary<string, string>();
        if (settings.CloseEmulatorForbid)
        {
            projectVars[CloseEmulatorForbidKey] = EnabledValue;
        }

        loggers.CreateLogger(typeof(CloudControlEndpoints)).LogInformation(
            "Cloud control config for {Address}: {Count} project variables, CloseEmulatorForbid {CloseEmulatorForbid}",
            request.HttpContext.Connection.RemoteIpAddress, projectVars.Count, settings.CloseEmulatorForbid);
        return Results.Json(new CloudConfigReply
        {
            Ret = Succeeded,
            NextGap = OfficialNextGapSeconds,
            BizData = new CloudBizData
            {
                MergedCfg = new Dictionary<string, Dictionary<string, string>>
                {
                    [GameId.ToString(CultureInfo.InvariantCulture)] = projectVars,
                },
                RuleId = OfficialRuleId,
            },
        });
    }

    private sealed class CloudConfigReply
    {
        [JsonPropertyName("ret")]
        public required int Ret { get; init; }

        [JsonPropertyName("next_gap")]
        public required int NextGap { get; init; }

        [JsonPropertyName("biz_data")]
        public required CloudBizData BizData { get; init; }
    }

    private sealed class CloudBizData
    {
        [JsonPropertyName("merged_cfg")]
        public required Dictionary<string, Dictionary<string, string>> MergedCfg { get; init; }

        [JsonPropertyName("rule_id")]
        public required int RuleId { get; init; }
    }
}
