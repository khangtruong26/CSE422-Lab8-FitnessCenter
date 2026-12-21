using System.ComponentModel.DataAnnotations;
using FitnessCenter.Core.Domain;

namespace FitnessCenter.Web.Models;

public sealed class CreateMemberViewModel
{
    [Required, StringLength(20)]
    public string Code { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, Phone]
    public string Phone { get; set; } = string.Empty;

    [Required]
    public PlanType PlanType { get; set; } = PlanType.Basic;

    [Range(1, 36)]
    public int Months { get; set; } = 1;
}

public sealed class EditMemberViewModel
{
    public Guid Id { get; set; }

    [Required, StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, Phone]
    public string Phone { get; set; } = string.Empty;

    [Required]
    public PlanType PlanType { get; set; }
}

public sealed class ClassFormViewModel
{
    public Guid Id { get; set; }

    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string TrainerName { get; set; } = string.Empty;

    [Required]
    public DateTime StartTime { get; set; } = DateTime.Today.AddDays(1).AddHours(9);

    [Required]
    public DateTime EndTime { get; set; } = DateTime.Today.AddDays(1).AddHours(10);

    [Range(1, 100)]
    public int Capacity { get; set; } = 15;
}

public sealed class BookClassViewModel
{
    [Required]
    public Guid MemberId { get; set; }

    [Required]
    public Guid ClassId { get; set; }
}
