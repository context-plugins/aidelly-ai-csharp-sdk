using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Section>))]
public sealed class Section : OpenStringEnum<Section>
{
    private Section(string value) : base(value)
    {
    }

    public static readonly Section Summary = new("summary");

    public static readonly Section PlatformBreakdown = new("platform_breakdown");

    public static readonly Section TopPosts = new("top_posts");

    public static readonly Section PeriodComparison = new("period_comparison");

    public static readonly Section Insights = new("insights");

    public static readonly Section Commentary = new("commentary");

    public static readonly Section Trend = new("trend");

    public TResult Match<TResult>(Func<TResult> onSummary,
        Func<TResult> onPlatformBreakdown,
        Func<TResult> onTopPosts,
        Func<TResult> onPeriodComparison,
        Func<TResult> onInsights,
        Func<TResult> onCommentary,
        Func<TResult> onTrend,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Summary => onSummary(),
            _ when this == PlatformBreakdown => onPlatformBreakdown(),
            _ when this == TopPosts => onTopPosts(),
            _ when this == PeriodComparison => onPeriodComparison(),
            _ when this == Insights => onInsights(),
            _ when this == Commentary => onCommentary(),
            _ when this == Trend => onTrend(),
            _ => otherwise(Value)
        };

    public void Match(Action onSummary,
        Action onPlatformBreakdown,
        Action onTopPosts,
        Action onPeriodComparison,
        Action onInsights,
        Action onCommentary,
        Action onTrend,
        Action<string> otherwise)
    {
        if (this == Summary) onSummary();
        else if (this == PlatformBreakdown) onPlatformBreakdown();
        else if (this == TopPosts) onTopPosts();
        else if (this == PeriodComparison) onPeriodComparison();
        else if (this == Insights) onInsights();
        else if (this == Commentary) onCommentary();
        else if (this == Trend) onTrend();
        else otherwise(Value);
    }
}
