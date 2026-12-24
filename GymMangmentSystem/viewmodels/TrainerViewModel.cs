using System.ComponentModel.DataAnnotations;
using GymMangmentSystem.Models.Entities.Enums;

namespace GymMangmentSystem.ViewModels;

// Index
public class TrainerViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Phone { get; set; } = default!;
    public string Specialization { get; set; } = default!;
    public string Address { get; set; } = default!;
}

// Details
public class TrainerDetailsViewModel : TrainerViewModel
{
    public string Gender { get; set; } = default!;
    public DateTime DateOfBirth { get; set; }
    public DateTime HireDate { get; set; }
}

// Shared fields between Create and Edit
public class TrainerFormViewModel
{
    [Required, EmailAddress, StringLength(100)]
    public string Email { get; set; } = default!;

    [Required, RegularExpression(@"^01[0125]\d{8}$", ErrorMessage = "Invalid Egyptian phone number")]
    public string Phone { get; set; } = default!;

    [Required(ErrorMessage = "Choose a specialty")]
    public Specialities? Specialties { get; set; }

    [Required, Range(1, 9000)]
    public int? BuildingNumber { get; set; }

    [Required, RegularExpression(@"^[a-zA-Z0-9 ]+$", ErrorMessage = "Letters, numbers and spaces only")]
    public string Street { get; set; } = default!;

    [Required, RegularExpression(@"^[a-zA-Z0-9 ]+$", ErrorMessage = "Letters, numbers and spaces only")]
    public string City { get; set; } = default!;
}

public class CreateTrainerViewModel : TrainerFormViewModel
{
    [Required, StringLength(50)]
    public string Name { get; set; } = default!;

    [Required, DataType(DataType.Date)]
    public DateTime? DateOfBirth { get; set; }

    [Required]
    public Gender? Gender { get; set; }
}

public class EditTrainerViewModel : TrainerFormViewModel
{
    // Display only, never updated
    public string? Name { get; set; }
}