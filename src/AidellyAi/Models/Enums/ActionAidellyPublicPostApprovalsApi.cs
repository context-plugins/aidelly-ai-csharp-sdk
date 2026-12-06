using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ActionAidellyPublicPostApprovalsApi>))]
public sealed class ActionAidellyPublicPostApprovalsApi : OpenStringEnum<ActionAidellyPublicPostApprovalsApi>
{
    private ActionAidellyPublicPostApprovalsApi(string value) : base(value)
    {
    }

    public static readonly ActionAidellyPublicPostApprovalsApi Approve = new("approve");

    public static readonly ActionAidellyPublicPostApprovalsApi Reject = new("reject");

    public static readonly ActionAidellyPublicPostApprovalsApi ReturnToDraft = new("return_to_draft");

    public static readonly ActionAidellyPublicPostApprovalsApi Comment = new("comment");

    public TResult Match<TResult>(Func<TResult> onApprove,
        Func<TResult> onReject,
        Func<TResult> onReturnToDraft,
        Func<TResult> onComment,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Approve => onApprove(),
            _ when this == Reject => onReject(),
            _ when this == ReturnToDraft => onReturnToDraft(),
            _ when this == Comment => onComment(),
            _ => otherwise(Value)
        };

    public void Match(Action onApprove,
        Action onReject,
        Action onReturnToDraft,
        Action onComment,
        Action<string> otherwise)
    {
        if (this == Approve) onApprove();
        else if (this == Reject) onReject();
        else if (this == ReturnToDraft) onReturnToDraft();
        else if (this == Comment) onComment();
        else otherwise(Value);
    }
}
