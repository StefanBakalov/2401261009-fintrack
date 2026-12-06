using FinTrack.Web.Models.ViewModels;
using FinTrack.Web.Services.Ai;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinTrack.Web.Controllers;

[Authorize(Roles = "1,2")]
public class AiController : Controller
{
    private readonly GeminiClient _geminiClient;
    private readonly FinancialSnapshotBuilder _snapshotBuilder;

    public AiController(GeminiClient geminiClient, FinancialSnapshotBuilder snapshotBuilder)
    {
        _geminiClient = geminiClient;
        _snapshotBuilder = snapshotBuilder;
    }

    [HttpGet]
    public IActionResult Goal()
    {
        return View(new GoalRequestViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Goal(GoalRequestViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        long userId = long.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        var (netWorth, freeLiquidity, monthlySavings) = await _snapshotBuilder.BuildAsync(userId);

        var monthsToGoal = model.TargetAmount <= freeLiquidity
            ? 0
            : (int)Math.Ceiling((model.TargetAmount - freeLiquidity) / (monthlySavings == 0 ? 1 : monthlySavings));

        var resultVm = new GoalResultViewModel
        {
            Request = model,
            NetWorth = netWorth, // <-- ADDED THIS
            FreeLiquidity = freeLiquidity,
            MonthlySavingCapacity = monthlySavings,
            MonthsToGoal = monthsToGoal
        };

        var aiResponse = await _geminiClient.GetGoalAdviceAsync(resultVm);

        if (aiResponse == null)
        {
            resultVm.ErrorMessage = "The AI service is currently unavailable or the quota is exhausted. Please try again later.";
        }
        else
        {
            resultVm.AiResult = aiResponse;
        }

        return View("GoalResult", resultVm);
    }
}