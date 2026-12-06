using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeMedium>))]
public sealed class TypeMedium : OpenStringEnum<TypeMedium>
{
    private TypeMedium(string value) : base(value)
    {
    }

    public static readonly TypeMedium Image = new("image");

    public static readonly TypeMedium Video = new("video");

    public static readonly TypeMedium Gif = new("gif");

    public static readonly TypeMedium Document = new("document");

    public TResult Match<TResult>(Func<TResult> onImage,
        Func<TResult> onVideo,
        Func<TResult> onGif,
        Func<TResult> onDocument,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Image => onImage(),
            _ when this == Video => onVideo(),
            _ when this == Gif => onGif(),
            _ when this == Document => onDocument(),
            _ => otherwise(Value)
        };

    public void Match(Action onImage, Action onVideo, Action onGif, Action onDocument, Action<string> otherwise)
    {
        if (this == Image) onImage();
        else if (this == Video) onVideo();
        else if (this == Gif) onGif();
        else if (this == Document) onDocument();
        else otherwise(Value);
    }
}
