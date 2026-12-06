using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Models;

namespace AidellyAi.Models;

public record AiCreditBalance
{
    /// <summary>
    /// Whether credit enforcement is active for this workspace.
    /// </summary>
    [JsonPropertyName("enforced")]
    public required bool Enforced { get; init; }

    /// <summary>
    /// Workspace ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workspace_id")]
    public Guid? WorkspaceId { get; init; }

    /// <summary>
    /// Total spendable credits (trial + included + purchased).
    /// </summary>
    [JsonPropertyName("balance")]
    public required int Balance { get; init; }

    /// <summary>
    /// Monthly included credits from the plan (0 if trialing).
    /// </summary>
    [JsonPropertyName("plan_credits")]
    public required int PlanCredits { get; init; }

    /// <summary>
    /// Current plan tier (free, launch, scale, agency).
    /// </summary>
    [JsonPropertyName("plan_id")]
    public required string PlanId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Billing cycle (monthly, annual).
    /// </summary>
    [JsonPropertyName("billing_cycle")]
    public required string BillingCycle
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Account status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    /// ISO 8601 timestamp when trial ends (null if not trialing).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trial_ends_at")]
    public DateTimeOffset? TrialEndsAt { get; init; }

    /// <summary>
    /// True if the account is currently in trial.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("is_trialing")]
    public bool? IsTrialing { get; init; }

    /// <summary>
    /// True if the trial has expired.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("is_expired_trial")]
    public bool? IsExpiredTrial { get; init; }

    /// <summary>
    /// True if the plan is active and not past due.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("is_plan_active")]
    public bool? IsPlanActive { get; init; }

    /// <summary>
    /// True if pay-as-you-go (overage) is enabled.
    /// </summary>
    [JsonPropertyName("payg_enabled")]
    public required bool PaygEnabled { get; init; }

    /// <summary>
    /// USD cost per credit for overage charges.
    /// </summary>
    [JsonPropertyName("payg_rate_usd_per_credit")]
    public required double PaygRateUsdPerCredit { get; init; }

    /// <summary>
    /// PAYG credits metered (charged) this month.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("overage_metered_this_month")]
    public int? OverageMeteredThisMonth { get; init; }

    /// <summary>
    /// Stripe customer ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stripe_customer_id")]
    public string? StripeCustomerId { get; init; }

    /// <summary>
    /// Stripe subscription ID (for PAYG, not base plan).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stripe_subscription_id")]
    public string? StripeSubscriptionId { get; init; }

    /// <summary>
    /// Spendable trial grant credits.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trial_balance")]
    public int? TrialBalance { get; init; }

    /// <summary>
    /// Spendable included (plan) credits for current month.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("included_balance")]
    public int? IncludedBalance { get; init; }

    /// <summary>
    /// Spendable purchased add-on credits.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("purchased_balance")]
    public int? PurchasedBalance { get; init; }

    /// <summary>
    /// Total purchased credits (including spent).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("purchased_total")]
    public int? PurchasedTotal { get; init; }

    /// <summary>
    /// Total trial grant credits (including spent/expired).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trial_total")]
    public int? TrialTotal { get; init; }

    /// <summary>
    /// Total included credits for current month.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("included_total")]
    public int? IncludedTotal { get; init; }

    /// <summary>
    /// Total spendable pool at start of period.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("credit_pool_total")]
    public int? CreditPoolTotal { get; init; }

    /// <summary>
    /// ISO 8601 timestamp for next monthly reset (null if no included credits).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("next_reset_at")]
    public DateTimeOffset? NextResetAt { get; init; }

    /// <summary>
    /// Internal ledger version for debugging.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ledger_version")]
    public int? LedgerVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
