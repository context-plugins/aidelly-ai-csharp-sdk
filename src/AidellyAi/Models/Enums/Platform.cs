using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

/// <summary>
/// Supported platform identifier. <c>twitter</c> and <c>x</c> map to the same surface;
/// responses always normalize to <c>twitter</c>. <c>google_business</c> posts target
/// a single Google Business Profile location identified by
/// <c>platform_specific.locationName</c>. <c>mastodon</c> accounts are per-instance —
/// the connected account carries its own <c>instance_url</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Platform>))]
public sealed class Platform : OpenStringEnum<Platform>
{
    private Platform(string value) : base(value)
    {
    }

    public static readonly Platform Facebook = new("facebook");

    public static readonly Platform Instagram = new("instagram");

    public static readonly Platform Linkedin = new("linkedin");

    public static readonly Platform Twitter = new("twitter");

    public static readonly Platform Bluesky = new("bluesky");

    public static readonly Platform Threads = new("threads");

    public static readonly Platform Pinterest = new("pinterest");

    public static readonly Platform Youtube = new("youtube");

    public static readonly Platform Tiktok = new("tiktok");

    public static readonly Platform GoogleBusiness = new("google_business");

    public static readonly Platform Mastodon = new("mastodon");

    public TResult Match<TResult>(Func<TResult> onFacebook,
        Func<TResult> onInstagram,
        Func<TResult> onLinkedin,
        Func<TResult> onTwitter,
        Func<TResult> onBluesky,
        Func<TResult> onThreads,
        Func<TResult> onPinterest,
        Func<TResult> onYoutube,
        Func<TResult> onTiktok,
        Func<TResult> onGoogleBusiness,
        Func<TResult> onMastodon,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Facebook => onFacebook(),
            _ when this == Instagram => onInstagram(),
            _ when this == Linkedin => onLinkedin(),
            _ when this == Twitter => onTwitter(),
            _ when this == Bluesky => onBluesky(),
            _ when this == Threads => onThreads(),
            _ when this == Pinterest => onPinterest(),
            _ when this == Youtube => onYoutube(),
            _ when this == Tiktok => onTiktok(),
            _ when this == GoogleBusiness => onGoogleBusiness(),
            _ when this == Mastodon => onMastodon(),
            _ => otherwise(Value)
        };

    public void Match(Action onFacebook,
        Action onInstagram,
        Action onLinkedin,
        Action onTwitter,
        Action onBluesky,
        Action onThreads,
        Action onPinterest,
        Action onYoutube,
        Action onTiktok,
        Action onGoogleBusiness,
        Action onMastodon,
        Action<string> otherwise)
    {
        if (this == Facebook) onFacebook();
        else if (this == Instagram) onInstagram();
        else if (this == Linkedin) onLinkedin();
        else if (this == Twitter) onTwitter();
        else if (this == Bluesky) onBluesky();
        else if (this == Threads) onThreads();
        else if (this == Pinterest) onPinterest();
        else if (this == Youtube) onYoutube();
        else if (this == Tiktok) onTiktok();
        else if (this == GoogleBusiness) onGoogleBusiness();
        else if (this == Mastodon) onMastodon();
        else otherwise(Value);
    }
}
