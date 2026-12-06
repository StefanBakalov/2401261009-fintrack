using System.ComponentModel.DataAnnotations;

namespace FinTrack.Web.Models.ViewModels;

public class GoalRequestViewModel
{
    [Required]
    public string GoalName { get; set; } = string.Empty;

    [Required]
    [Range(1, 100000000)]
    public decimal TargetAmount { get; set; }

    [Required]
    [Range(1, 50)]
    public int TimeframeYears { get; set; }

    [Required]
    public string Strategy { get; set; } = "BALANCED";
}

public class AiResponse
{
    public string Summary { get; set; } = string.Empty;
    public List<AiOffer> Offers { get; set; } = new();
    public List<string> Warnings { get; set; } = new();
}

public class AiOffer
{
    public string Label { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<string> Highlights { get; set; } = new();
    public List<string> Risks { get; set; } = new();
}

public class GoalResultViewModel
{
    public GoalRequestViewModel Request { get; set; } = new();

    public decimal NetWorth { get; set; }

    public decimal MonthlySavingCapacity { get; set; }
    public decimal FreeLiquidity { get; set; }
    public int MonthsToGoal { get; set; }
    public AiResponse? AiResult { get; set; }
    public string? ErrorMessage { get; set; }
}