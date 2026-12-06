using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<MediaKind>))]
public sealed class MediaKind : OpenStringEnum<MediaKind>
{
    private MediaKind(string value) : base(value)
    {
    }

    public static readonly MediaKind None = new("none");

    public static readonly MediaKind Image = new("image");

    public static readonly MediaKind Video = new("video");

    public static readonly MediaKind Carousel = new("carousel");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onImage,
        Func<TResult> onVideo,
        Func<TResult> onCarousel,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Image => onImage(),
            _ when this == Video => onVideo(),
            _ when this == Carousel => onCarousel(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onImage, Action onVideo, Action onCarousel, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Image) onImage();
        else if (this == Video) onVideo();
        else if (this == Carousel) onCarousel();
        else otherwise(Value);
    }
}
