using System.ComponentModel.DataAnnotations;

public class PlanViewModel
{
    public int Id { get; set; }

    [Display(Name = "Plan Name")]
    public string Name { get; set; } = null!;

    [Display(Name = "Description")]
    public string Description { get; set; } = null!;

    [Display(Name = "Duration (Days)")]
    public int DurationDays { get; set; }

    [Display(Name = "Price")]
    public decimal Price { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; }
}