using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<RepurposeMedium>))]
public sealed class RepurposeMedium : OpenStringEnum<RepurposeMedium>
{
    private RepurposeMedium(string value) : base(value)
    {
    }

    public static readonly RepurposeMedium Twitter = new("twitter");

    public static readonly RepurposeMedium Instagram = new("instagram");

    public static readonly RepurposeMedium Linkedin = new("linkedin");

    public static readonly RepurposeMedium Tiktok = new("tiktok");

    public static readonly RepurposeMedium Youtube = new("youtube");

    public static readonly RepurposeMedium Pinterest = new("pinterest");

    public static readonly RepurposeMedium Threads = new("threads");

    public static readonly RepurposeMedium Facebook = new("facebook");

    public static readonly RepurposeMedium SubstackNewsletter = new("substack_newsletter");

    public static readonly RepurposeMedium SubstackNote = new("substack_note");

    public static readonly RepurposeMedium RedditThread = new("reddit_thread");

    public static readonly RepurposeMedium Newsletter = new("newsletter");

    public static readonly RepurposeMedium Email = new("email");

    public static readonly RepurposeMedium Podcast = new("podcast");

    public static readonly RepurposeMedium LeadResource = new("lead_resource");

    public static readonly RepurposeMedium CaseStudy = new("case_study");

    public static readonly RepurposeMedium Bluesky = new("bluesky");

    public static readonly RepurposeMedium Mastodon = new("mastodon");

    public static readonly RepurposeMedium GoogleBusiness = new("google_business");

    public TResult Match<TResult>(Func<TResult> onTwitter,
        Func<TResult> onInstagram,
        Func<TResult> onLinkedin,
        Func<TResult> onTiktok,
        Func<TResult> onYoutube,
        Func<TResult> onPinterest,
        Func<TResult> onThreads,
        Func<TResult> onFacebook,
        Func<TResult> onSubstackNewsletter,
        Func<TResult> onSubstackNote,
        Func<TResult> onRedditThread,
        Func<TResult> onNewsletter,
        Func<TResult> onEmail,
        Func<TResult> onPodcast,
        Func<TResult> onLeadResource,
        Func<TResult> onCaseStudy,
        Func<TResult> onBluesky,
        Func<TResult> onMastodon,
        Func<TResult> onGoogleBusiness,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Twitter => onTwitter(),
            _ when this == Instagram => onInstagram(),
            _ when this == Linkedin => onLinkedin(),
            _ when this == Tiktok => onTiktok(),
            _ when this == Youtube => onYoutube(),
            _ when this == Pinterest => onPinterest(),
            _ when this == Threads => onThreads(),
            _ when this == Facebook => onFacebook(),
            _ when this == SubstackNewsletter => onSubstackNewsletter(),
            _ when this == SubstackNote => onSubstackNote(),
            _ when this == RedditThread => onRedditThread(),
            _ when this == Newsletter => onNewsletter(),
            _ when this == Email => onEmail(),
            _ when this == Podcast => onPodcast(),
            _ when this == LeadResource => onLeadResource(),
            _ when this == CaseStudy => onCaseStudy(),
            _ when this == Bluesky => onBluesky(),
            _ when this == Mastodon => onMastodon(),
            _ when this == GoogleBusiness => onGoogleBusiness(),
            _ => otherwise(Value)
        };

    public void Match(Action onTwitter,
        Action onInstagram,
        Action onLinkedin,
        Action onTiktok,
        Action onYoutube,
        Action onPinterest,
        Action onThreads,
        Action onFacebook,
        Action onSubstackNewsletter,
        Action onSubstackNote,
        Action onRedditThread,
        Action onNewsletter,
        Action onEmail,
        Action onPodcast,
        Action onLeadResource,
        Action onCaseStudy,
        Action onBluesky,
        Action onMastodon,
        Action onGoogleBusiness,
        Action<string> otherwise)
    {
        if (this == Twitter) onTwitter();
        else if (this == Instagram) onInstagram();
        else if (this == Linkedin) onLinkedin();
        else if (this == Tiktok) onTiktok();
        else if (this == Youtube) onYoutube();
        else if (this == Pinterest) onPinterest();
        else if (this == Threads) onThreads();
        else if (this == Facebook) onFacebook();
        else if (this == SubstackNewsletter) onSubstackNewsletter();
        else if (this == SubstackNote) onSubstackNote();
        else if (this == RedditThread) onRedditThread();
        else if (this == Newsletter) onNewsletter();
        else if (this == Email) onEmail();
        else if (this == Podcast) onPodcast();
        else if (this == LeadResource) onLeadResource();
        else if (this == CaseStudy) onCaseStudy();
        else if (this == Bluesky) onBluesky();
        else if (this == Mastodon) onMastodon();
        else if (this == GoogleBusiness) onGoogleBusiness();
        else otherwise(Value);
    }
}
