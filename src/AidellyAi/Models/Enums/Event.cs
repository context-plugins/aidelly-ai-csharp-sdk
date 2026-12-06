using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Event>))]
public sealed class Event : OpenStringEnum<Event>
{
    private Event(string value) : base(value)
    {
    }

    public static readonly Event PostCreated = new("post.created");

    public static readonly Event PostScheduled = new("post.scheduled");

    public static readonly Event PostPublished = new("post.published");

    public static readonly Event PostFailed = new("post.failed");

    public static readonly Event PostCanceled = new("post.canceled");

    public static readonly Event InboxItemCreated = new("inbox.item.created");

    public static readonly Event InboxLeadCaptured = new("inbox.lead.captured");

    public TResult Match<TResult>(Func<TResult> onPostCreated,
        Func<TResult> onPostScheduled,
        Func<TResult> onPostPublished,
        Func<TResult> onPostFailed,
        Func<TResult> onPostCanceled,
        Func<TResult> onInboxItemCreated,
        Func<TResult> onInboxLeadCaptured,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PostCreated => onPostCreated(),
            _ when this == PostScheduled => onPostScheduled(),
            _ when this == PostPublished => onPostPublished(),
            _ when this == PostFailed => onPostFailed(),
            _ when this == PostCanceled => onPostCanceled(),
            _ when this == InboxItemCreated => onInboxItemCreated(),
            _ when this == InboxLeadCaptured => onInboxLeadCaptured(),
            _ => otherwise(Value)
        };

    public void Match(Action onPostCreated,
        Action onPostScheduled,
        Action onPostPublished,
        Action onPostFailed,
        Action onPostCanceled,
        Action onInboxItemCreated,
        Action onInboxLeadCaptured,
        Action<string> otherwise)
    {
        if (this == PostCreated) onPostCreated();
        else if (this == PostScheduled) onPostScheduled();
        else if (this == PostPublished) onPostPublished();
        else if (this == PostFailed) onPostFailed();
        else if (this == PostCanceled) onPostCanceled();
        else if (this == InboxItemCreated) onInboxItemCreated();
        else if (this == InboxLeadCaptured) onInboxLeadCaptured();
        else otherwise(Value);
    }
}
