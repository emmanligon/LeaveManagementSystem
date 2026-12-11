using LeaveManagementSystem.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace LeaveManagementSystem.Web.Controllers;

public class PricingController : Controller
{
    public IActionResult Index()
    {
        var tiers = new List<PricingTier>
        {
            new(
                "Starter",
                "The essentials for small teams getting organized.",
                "$0",
                "free forever",
                "Get started free",
                false,
                new[]
                {
                    "Up to 5 team members",
                    "Leave requests and approvals",
                    "Shared team calendar",
                    "Email notifications"
                }),
            new(
                "Team",
                "More visibility and control as your team grows.",
                "$5",
                "per user / month",
                "Choose Team",
                true,
                new[]
                {
                    "Everything in Starter",
                    "Unlimited team members",
                    "Custom leave policies",
                    "Leave balance tracking",
                    "Team reports and exports"
                }),
            new(
                "Business",
                "Advanced tools for growing, multi-team organizations.",
                "$10",
                "per user / month",
                "Choose Business",
                false,
                new[]
                {
                    "Everything in Team",
                    "Multiple departments and approvers",
                    "Advanced reporting",
                    "Priority support",
                    "Dedicated onboarding"
                })
        };

        return View(tiers);
    }
}
