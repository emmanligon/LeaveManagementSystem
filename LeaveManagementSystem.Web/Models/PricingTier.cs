namespace LeaveManagementSystem.Web.Models;

public sealed record PricingTier(
    string Name,
    string Description,
    string Price,
    string BillingPeriod,
    string CallToAction,
    bool IsFeatured,
    IReadOnlyList<string> Features);
