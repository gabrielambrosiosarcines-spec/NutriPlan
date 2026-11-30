namespace NutriPlan.Api.Auth;

public sealed class GoogleAuthenticationOptions
{
    public const string SectionName = "Authentication:Google";
    public const string Scheme = "Google";
    public const string ExternalCookieScheme = "NutriPlan.External";
    public const string ProviderName = "Google";

    public string ClientId { get; set; } = string.Empty;

    public string ClientSecret { get; set; } = string.Empty;

    public string FrontendUrl { get; set; } = string.Empty;

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(ClientId) &&
        !string.IsNullOrWhiteSpace(ClientSecret) &&
        !string.IsNullOrWhiteSpace(FrontendUrl);
}
