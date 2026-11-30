namespace NutriPlan.Api.Auth;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Key { get; set; } = string.Empty;

    public string Issuer { get; set; } = "NutriPlan.Api";

    public string Audience { get; set; } = "NutriPlan.Client";

    public int ExpirationMinutes { get; set; } = 60;
}
