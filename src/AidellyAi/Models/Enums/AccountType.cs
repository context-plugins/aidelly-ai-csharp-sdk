using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

/// <summary>
/// <list type="bullet">
///   <item><description><c>personal</c> — personal user account (LinkedIn personal, TikTok, Twitter, YouTube, Bluesky, Threads, Pinterest)</description></item>
///   <item><description><c>page</c> — Facebook Page</description></item>
///   <item><description><c>business</c> — Instagram Business account</description></item>
///   <item><description><c>company</c> — LinkedIn Company page</description></item>
///   <item><description><c>organization</c> — Reserved for legacy LinkedIn organizations</description></item>
///   <item><description><c>location</c> — Google Business Profile location</description></item>
/// </list>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AccountType>))]
public sealed class AccountType : OpenStringEnum<AccountType>
{
    private AccountType(string value) : base(value)
    {
    }

    public static readonly AccountType Personal = new("personal");

    public static readonly AccountType Page = new("page");

    public static readonly AccountType Business = new("business");

    public static readonly AccountType Company = new("company");

    public static readonly AccountType Organization = new("organization");

    public static readonly AccountType Location = new("location");

    public TResult Match<TResult>(Func<TResult> onPersonal,
        Func<TResult> onPage,
        Func<TResult> onBusiness,
        Func<TResult> onCompany,
        Func<TResult> onOrganization,
        Func<TResult> onLocation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Personal => onPersonal(),
            _ when this == Page => onPage(),
            _ when this == Business => onBusiness(),
            _ when this == Company => onCompany(),
            _ when this == Organization => onOrganization(),
            _ when this == Location => onLocation(),
            _ => otherwise(Value)
        };

    public void Match(Action onPersonal,
        Action onPage,
        Action onBusiness,
        Action onCompany,
        Action onOrganization,
        Action onLocation,
        Action<string> otherwise)
    {
        if (this == Personal) onPersonal();
        else if (this == Page) onPage();
        else if (this == Business) onBusiness();
        else if (this == Company) onCompany();
        else if (this == Organization) onOrganization();
        else if (this == Location) onLocation();
        else otherwise(Value);
    }
}
