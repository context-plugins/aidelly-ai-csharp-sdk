using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<EcommerceProvider>))]
public sealed class EcommerceProvider : OpenStringEnum<EcommerceProvider>
{
    private EcommerceProvider(string value) : base(value)
    {
    }

    public static readonly EcommerceProvider Shopify = new("shopify");

    public static readonly EcommerceProvider Woocommerce = new("woocommerce");

    public static readonly EcommerceProvider Etsy = new("etsy");

    public static readonly EcommerceProvider Wix = new("wix");

    public TResult Match<TResult>(Func<TResult> onShopify,
        Func<TResult> onWoocommerce,
        Func<TResult> onEtsy,
        Func<TResult> onWix,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Shopify => onShopify(),
            _ when this == Woocommerce => onWoocommerce(),
            _ when this == Etsy => onEtsy(),
            _ when this == Wix => onWix(),
            _ => otherwise(Value)
        };

    public void Match(Action onShopify, Action onWoocommerce, Action onEtsy, Action onWix, Action<string> otherwise)
    {
        if (this == Shopify) onShopify();
        else if (this == Woocommerce) onWoocommerce();
        else if (this == Etsy) onEtsy();
        else if (this == Wix) onWix();
        else otherwise(Value);
    }
}
