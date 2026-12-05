namespace Fluxer.Net;

/// <inheritdoc />
public class Instance : Entity, IInstance
{
    /// <inheritdoc />
    public int ApiVersion { get; private set; }

    /// <inheritdoc />
    public InstanceEndpoints Endpoints { get; private set; }

    /// <inheritdoc />
    public InstanceCaptcha Captcha { get; private set; }

    /// <inheritdoc />
    public InstanceFeatures Features { get; private set; }

    /// <inheritdoc />
    public InstanceGifs Gifs { get; private set; }

    /// <inheritdoc />
    public InstanceSSO SSO { get; private set; }

    /// <inheritdoc />
    public InstanceRegistration Registration { get; private set; }

    /// <inheritdoc />
    public InstanceCommunity Community { get; private set; }

    /// <inheritdoc />
    public InstanceServices Services { get; private set; }

    /// <inheritdoc />
    public InstanceLimits Limits { get; private set; }

    /// <inheritdoc />
    public InstancePush Push { get; private set; }

    /// <inheritdoc />
    public InstanceApp App { get; private set; }

    IInstanceEndpoints IInstance.Endpoints => Endpoints;

    IInstanceCaptcha IInstance.Captcha => Captcha;

    IInstanceFeatures IInstance.Features => Features;

    IInstanceGifs IInstance.Gifs => Gifs;

    IInstanceSSO IInstance.SSO => SSO;

    IInstanceRegistration IInstance.Registration => Registration;

    IInstanceCommunity IInstance.Community => Community;

    IInstanceServices IInstance.Services => Services;

    IInstanceLimits IInstance.Limits => Limits;

    IInstancePush IInstance.Push => Push;

    IInstanceApp IInstance.App => App;

    internal Instance(FluxerBaseClient client) : base(client)
    {

    }

    /// <summary>
    /// Creates an instance from JSON.
    /// </summary>
    public static Instance Create(FluxerBaseClient client, InstanceJson json)
    {
        Instance data = new Instance(client)
        {
            ApiVersion = json.ApiVersion,
            Captcha = new InstanceCaptcha
            {
                HCaptchaSiteKey = json.Captcha.HCaptchaSiteKey,
                Provider = json.Captcha.Provider,
                TurnstileSiteKey = json.Captcha.TurnstileSiteKey
            },
            Community = new InstanceCommunity
            {
                IsDirectMessagesDisabled = json.Community.IsDirectMessagesDisabled,
                IsSingleCommunity = json.Community.IsSingleCommunity,
                SingleCommunityGuildId = json.Community.SingleCommunityGuildId,
                IsFriendsDisabled = json.Community.IsFriendsDisabled,
                IsPersonalNotesEnabled = json.Community.IsPersonalNotesEnabled,
                IsGuildCreationEnabled = json.Community.IsGuildCreationEnabled,
            },
            Endpoints = new InstanceEndpoints
            {
                Admin = json.Endpoints.Admin,
                Api = json.Endpoints.Api,
                ApiClient = json.Endpoints.ApiClient,
                ApiPublic = json.Endpoints.ApiPublic,
                WebApp = json.Endpoints.WebApp,
                Static = json.Endpoints.Static,
                UploadRelay = json.Endpoints.UploadRelay,
                Gateway = json.Endpoints.Gateway,
                Gift = json.Endpoints.Gift,
                Invite = json.Endpoints.Invite,
                Marketing = json.Endpoints.Marketing,
                Media = json.Endpoints.Media,
                Docs = json.Endpoints.Docs,
            },
            Features = new InstanceFeatures
            {
                IsVoiceEnabled = json.Features.IsVoiceEnabled,
                IsStripeEnabled = json.Features.IsStripeEnabled,
                IsPremiumEnabled = json.Features.IsPremiumEnabled,
                IsSelfHosted = json.Features.IsSelfHosted,
                IsPresignedAttachmentUploads = json.Features.IsPresignedAttachmentUploads,
                IsProxyAttachments = json.Features.IsProxyAttachments,
                IsEmailsEnabled = json.Features.IsEmailsEnabled,
                IsPhoneVerificationEnabled = json.Features.IsPhoneVerificationEnabled,
                IsDiscoveryEnabled = json.Features.IsDiscoveryEnabled,
                AccountIdentity = json.Features.AccountIdentity,
                TagStyle = json.Features.TagStyle,
                IsDesktopModulesEnabled = json.Features.IsDesktopModulesEnabled,
                AccountDeletionGracePeriodHours = json.Features.AccountDeletionGracePeriodHours,
                IsIdentifierFirst = json.Features.IsIdentifierFirst,
                IsInstanceAccountsEnabled = json.Features.IsInstanceAccountsEnabled,
                IsEmailCodesEnabled = json.Features.IsEmailCodesEnabled,
                IsDateOfBirthStepEnabled = json.Features.IsDateOfBirthStepEnabled,
                InstanceAccountAvailability = json.Features.InstanceAccountAvailability,
                InteractionTier = json.Features.InteractionTier,
                GuildJoinGate = json.Features.GuildJoinGate,
                EmailDeliveryState = json.Features.EmailDeliveryState,
                VerificationBasis = json.Features.VerificationBasis,
            },
            Gifs = new InstanceGifs
            {
                IsAttributionRequired = json.Gifs.IsAttributionRequired,
                DisplayName = json.Gifs.DisplayName,
                Provider = json.Gifs.Provider,
            },
            Limits = new InstanceLimits
            {
                Traits = json.Limits.Traits,
                Version = json.Limits.Version,
                Rules = json.Limits.Rules.Select(x => new InstanceRule
                {
                    Id = x.Id,
                    Overrides = x.Overrides
                }).ToArray()
            },
            Push = new InstancePush
            {
                PublicVapidKey = json.Push.PublicVapidKey,
            },
            Registration = new InstanceRegistration
            {
                IsAdminRegistrationEnabled = json.Registration.IsAdminRegistrationEnabled,
                Mode = json.Registration.Mode,
            },
            Services = new InstanceServices
            {
                IsBlueSkyEnabled = json.Services.IsBlueSkyEnabled,
                IsGifEnabled = json.Services.IsGifEnabled,
                IsYouTubeEnabled = json.Services.IsYouTubeEnabled,
                ConnectionProviders = json.Services.ConnectionProviders != null ? json.Services.ConnectionProviders.Select(x => new InstanceConnection
                {
                    Id = x.Id,
                    Name = x.Name,
                    IconUrl = x.IconUrl,
                }).ToArray() : Array.Empty<InstanceConnection>()
            },
            SSO = new InstanceSSO
            {
                DisplayName = json.SSO.DisplayName,
                IsEnabled = json.SSO.IsEnabled,
                IsEnforced = json.SSO.IsEnforced,
                RedirectUrl = json.SSO.RedirectUrl,
            },
            App = new InstanceApp
            {
                Setup = new InstanceAppSetup
                {
                    AdminUrl = json.App.Setup.AdminUrl,
                    IsConfigured = json.App.Setup.IsConfigured,
                },
                Branding = new InstanceAppBranding
                {
                    FaviconUrl = json.App.Branding.FaviconUrl,
                    IconUrl = json.App.Branding.IconUrl,
                    SymbolUrl = json.App.Branding.SymbolUrl,
                    LogoUrl = json.App.Branding.LogoUrl,
                    ProductName = json.App.Branding.ProductName,
                    ThemeColor = json.App.Branding.ThemeColor,
                    WordmarkUrl = json.App.Branding.WordmarkUrl,
                }
            }
        };
        return data;
    }
}

/// <inheritdoc />
public class InstanceEndpoints : IInstanceEndpoints
{
    internal InstanceEndpoints() { }

    /// <inheritdoc />
    public string Api { get; internal set; }

    /// <inheritdoc />
    public string ApiClient { get; internal set; }

    /// <inheritdoc />
    public string ApiPublic { get; internal set; }

    /// <inheritdoc />
    public string Gateway { get; internal set; }

    /// <inheritdoc />
    public string Media { get; internal set; }

    /// <inheritdoc />
    public string? UploadRelay { get; internal set; }

    /// <inheritdoc />
    public string Static { get; internal set; }

    /// <inheritdoc />
    public string Marketing { get; internal set; }

    /// <inheritdoc />
    public string Admin { get; internal set; }

    /// <inheritdoc />
    public string Invite { get; internal set; }

    /// <inheritdoc />
    public string Gift { get; internal set; }

    /// <inheritdoc />
    public string WebApp { get; internal set; }

    /// <inheritdoc />
    public string? Docs { get; internal set; }
}

/// <inheritdoc />
public class InstanceCaptcha : IInstanceCaptcha
{
    internal InstanceCaptcha() { }

    /// <inheritdoc />
    public string? Provider { get; internal set; }

    /// <inheritdoc />
    public string? HCaptchaSiteKey { get; internal set; }

    /// <inheritdoc />
    public string? TurnstileSiteKey { get; internal set; }
}

/// <inheritdoc />
public class InstanceFeatures : IInstanceFeatures
{
    internal InstanceFeatures() { }

    /// <inheritdoc />
    public bool IsVoiceEnabled { get; internal set; }

    /// <inheritdoc />
    public bool IsStripeEnabled { get; internal set; }

    /// <inheritdoc />
    public bool IsPremiumEnabled { get; internal set; }

    /// <inheritdoc />
    public bool IsSelfHosted { get; internal set; }

    /// <inheritdoc />
    public bool IsPresignedAttachmentUploads { get; internal set; }

    /// <inheritdoc />
    public bool IsProxyAttachments { get; internal set; }

    /// <inheritdoc />
    public bool IsEmailsEnabled { get; internal set; }

    /// <inheritdoc />
    public bool IsPhoneVerificationEnabled { get; internal set; }

    /// <inheritdoc />
    public bool IsDiscoveryEnabled { get; internal set; }

    /// <inheritdoc />
    public string AccountIdentity { get; internal set; }

    /// <inheritdoc />
    public string TagStyle { get; internal set; }

    /// <inheritdoc />
    public bool IsDesktopModulesEnabled { get; internal set; }

    /// <inheritdoc />
    public int AccountDeletionGracePeriodHours { get; internal set; }

    /// <inheritdoc />
    public bool IsIdentifierFirst { get; internal set; }

    /// <inheritdoc />
    public bool IsInstanceAccountsEnabled { get; internal set; }

    /// <inheritdoc />
    public bool IsEmailCodesEnabled { get; internal set; }

    /// <inheritdoc />
    public bool IsDateOfBirthStepEnabled { get; internal set; }

    /// <inheritdoc />
    public string InstanceAccountAvailability { get; internal set; }

    /// <inheritdoc />
    public string InteractionTier { get; internal set; }

    /// <inheritdoc />
    public string GuildJoinGate { get; internal set; }

    /// <inheritdoc />
    public string EmailDeliveryState { get; internal set; }

    /// <inheritdoc />
    public string VerificationBasis { get; internal set; }
}

/// <inheritdoc />
public class InstanceGifs : IInstanceGifs
{
    internal InstanceGifs() { }

    /// <inheritdoc />
    public string? Provider { get; internal set; }

    /// <inheritdoc />
    public string? DisplayName { get; internal set; }

    /// <inheritdoc />
    public bool IsAttributionRequired { get; internal set; }
}


/// <inheritdoc />
public class InstanceSSO : IInstanceSSO
{
    internal InstanceSSO() { }

    /// <inheritdoc />
    public bool IsEnabled { get; internal set; }

    /// <inheritdoc />
    public bool IsEnforced { get; internal set; }

    /// <inheritdoc />
    public string? DisplayName { get; internal set; }

    /// <inheritdoc />
    public string RedirectUrl { get; internal set; }
}

/// <inheritdoc />
public class InstanceRegistration : IInstanceRegistration
{
    internal InstanceRegistration() { }

    /// <inheritdoc />
    public string Mode { get; internal set; }

    /// <inheritdoc />
    public bool IsAdminRegistrationEnabled { get; internal set; }
}

/// <inheritdoc />
public class InstanceCommunity : IInstanceCommunity
{
    internal InstanceCommunity() { }

    /// <inheritdoc />
    public bool IsSingleCommunity { get; internal set; }

    /// <inheritdoc />
    public ulong? SingleCommunityGuildId { get; internal set; }

    /// <inheritdoc />
    public bool IsDirectMessagesDisabled { get; internal set; }

    /// <inheritdoc />
    public bool IsFriendsDisabled { get; internal set; }

    /// <inheritdoc />
    public bool IsPersonalNotesEnabled { get; internal set; }

    /// <inheritdoc />
    public bool IsGuildCreationEnabled { get; internal set; }
}

/// <inheritdoc />
public class InstanceServices : IInstanceServices
{
    internal InstanceServices() { }

    /// <inheritdoc />
    public bool IsGifEnabled { get; internal set; }

    /// <inheritdoc />
    public bool IsYouTubeEnabled { get; internal set; }

    /// <inheritdoc />
    public bool IsBlueSkyEnabled { get; internal set; }

    /// <inheritdoc />
    public InstanceConnection[] ConnectionProviders { get; internal set; } = Array.Empty<InstanceConnection>();

    IInstanceConnection[] IInstanceServices.ConnectionProviders => ConnectionProviders;
}

/// <inheritdoc />
public class InstanceConnection : IInstanceConnection
{
    internal InstanceConnection() { }

    /// <inheritdoc />
    public string Id { get; internal set; }

    /// <inheritdoc />
    public string Name { get; internal set; }

    /// <inheritdoc />
    public string? IconUrl { get; internal set; }
}

/// <inheritdoc />
public class InstanceLimits : IInstanceLimits
{
    internal InstanceLimits() { }

    /// <inheritdoc />
    public int Version { get; internal set; }

    /// <inheritdoc />
    public string[] Traits { get; internal set; }

    /// <inheritdoc />
    public InstanceRule[] Rules { get; internal set; }

    IInstanceRule[] IInstanceLimits.Rules => Rules;
}
/// <inheritdoc />
public class InstanceRule : IInstanceRule
{
    internal InstanceRule() { }

    /// <inheritdoc />
    public string Id { get; internal set; }

    /// <inheritdoc />
    public Dictionary<string, long> Overrides { get; internal set; }

    IDictionary<string, long> IInstanceRule.Overrides => Overrides;
}
/// <inheritdoc />
public class InstancePush : IInstancePush
{
    internal InstancePush() { }

    /// <inheritdoc />
    public string PublicVapidKey { get; internal set; }
}

/// <inheritdoc />
public class InstanceApp : IInstanceApp
{
    internal InstanceApp() { }

    /// <inheritdoc />
    public InstanceAppBranding Branding { get; internal set; }

    /// <inheritdoc />
    public InstanceAppSetup Setup { get; internal set; }

    /// <inheritdoc />
    public InstanceAppLegal Legal { get; internal set; }

    /// <inheritdoc />
    public InstanceAppRegistration Registration { get; internal set; }

    IInstanceAppBranding IInstanceApp.Branding => Branding;

    IInstanceAppSetup IInstanceApp.Setup => Setup;

    IInstanceAppLegal IInstanceApp.Legal => Legal;

    IInstanceAppRegistration IInstanceApp.Registration => Registration;
}

/// <inheritdoc />
public class InstanceAppBranding : IInstanceAppBranding
{
    internal InstanceAppBranding() { }

    /// <inheritdoc />
    public string ProductName { get; internal set; }

    /// <inheritdoc />
    public string? IconUrl { get; internal set; }

    /// <inheritdoc />
    public string? SymbolUrl { get; internal set; }

    /// <inheritdoc />
    public string? LogoUrl { get; internal set; }

    /// <inheritdoc />
    public string? WordmarkUrl { get; internal set; }

    /// <inheritdoc />
    public string? FaviconUrl { get; internal set; }

    /// <inheritdoc />
    public string ThemeColor { get; internal set; }
}


/// <inheritdoc />
public class InstanceAppSetup : IInstanceAppSetup
{
    internal InstanceAppSetup() { }

    /// <inheritdoc />
    public bool IsConfigured { get; internal set; }

    /// <inheritdoc />
    public string AdminUrl { get; internal set; }
}

/// <inheritdoc />
public class InstanceAppLegal : IInstanceAppLegal
{
    internal InstanceAppLegal() { }

    /// <inheritdoc />
    public string? TermsUrl { get; internal set; }

    /// <inheritdoc />
    public string? PrivacyUrl { get; internal set; }
}

/// <inheritdoc />
public class InstanceAppRegistration : IInstanceAppRegistration
{
    internal InstanceAppRegistration() { }

    /// <inheritdoc />
    public bool CollectDateOfBirth { get; internal set; }
}
