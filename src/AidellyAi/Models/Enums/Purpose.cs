using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Purpose>))]
public sealed class Purpose : OpenStringEnum<Purpose>
{
    private Purpose(string value) : base(value)
    {
    }

    public static readonly Purpose Caption = new("caption");

    public static readonly Purpose Rewrite = new("rewrite");

    public static readonly Purpose Adapt = new("adapt");

    public static readonly Purpose Repurpose = new("repurpose");

    public static readonly Purpose Thread = new("thread");

    public static readonly Purpose Comment = new("comment");

    public static readonly Purpose Hashtags = new("hashtags");

    public static readonly Purpose Chat = new("chat");

    public static readonly Purpose DmReply = new("dm_reply");

    public static readonly Purpose Idea = new("idea");

    public static readonly Purpose BulkFill = new("bulk_fill");

    public static readonly Purpose Qc = new("qc");

    public static readonly Purpose Mcp = new("mcp");

    public static readonly Purpose Generic = new("generic");

    public TResult Match<TResult>(Func<TResult> onCaption,
        Func<TResult> onRewrite,
        Func<TResult> onAdapt,
        Func<TResult> onRepurpose,
        Func<TResult> onThread,
        Func<TResult> onComment,
        Func<TResult> onHashtags,
        Func<TResult> onChat,
        Func<TResult> onDmReply,
        Func<TResult> onIdea,
        Func<TResult> onBulkFill,
        Func<TResult> onQc,
        Func<TResult> onMcp,
        Func<TResult> onGeneric,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Caption => onCaption(),
            _ when this == Rewrite => onRewrite(),
            _ when this == Adapt => onAdapt(),
            _ when this == Repurpose => onRepurpose(),
            _ when this == Thread => onThread(),
            _ when this == Comment => onComment(),
            _ when this == Hashtags => onHashtags(),
            _ when this == Chat => onChat(),
            _ when this == DmReply => onDmReply(),
            _ when this == Idea => onIdea(),
            _ when this == BulkFill => onBulkFill(),
            _ when this == Qc => onQc(),
            _ when this == Mcp => onMcp(),
            _ when this == Generic => onGeneric(),
            _ => otherwise(Value)
        };

    public void Match(Action onCaption,
        Action onRewrite,
        Action onAdapt,
        Action onRepurpose,
        Action onThread,
        Action onComment,
        Action onHashtags,
        Action onChat,
        Action onDmReply,
        Action onIdea,
        Action onBulkFill,
        Action onQc,
        Action onMcp,
        Action onGeneric,
        Action<string> otherwise)
    {
        if (this == Caption) onCaption();
        else if (this == Rewrite) onRewrite();
        else if (this == Adapt) onAdapt();
        else if (this == Repurpose) onRepurpose();
        else if (this == Thread) onThread();
        else if (this == Comment) onComment();
        else if (this == Hashtags) onHashtags();
        else if (this == Chat) onChat();
        else if (this == DmReply) onDmReply();
        else if (this == Idea) onIdea();
        else if (this == BulkFill) onBulkFill();
        else if (this == Qc) onQc();
        else if (this == Mcp) onMcp();
        else if (this == Generic) onGeneric();
        else otherwise(Value);
    }
}
