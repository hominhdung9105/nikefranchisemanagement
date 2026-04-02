using System.ComponentModel.DataAnnotations;
using Shift.Domain.Entities;

namespace Shift.Application.Features.Shifts;

public class CreateShiftRequest
{
    [Required]
    public Guid StaffUserId { get; set; }

    [Required]
    public DateTime StartAt { get; set; }

    [Required]
    public DateTime EndAt { get; set; }

    [MaxLength(1000)]
    public string? Note { get; set; }
}

public class UpdateShiftRequest
{
    [Required]
    public Guid StaffUserId { get; set; }

    [Required]
    public DateTime StartAt { get; set; }

    [Required]
    public DateTime EndAt { get; set; }

    [MaxLength(1000)]
    public string? Note { get; set; }
}

public class ShiftResponse
{
    public Guid Id { get; set; }
    public Guid StoreId { get; set; }
    public Guid StaffUserId { get; set; }
    public DateTime StartAt { get; set; }
    public DateTime EndAt { get; set; }
    public string? Note { get; set; }
    public Guid CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid? UpdatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public static class ShiftMappingExtensions
{
    public static ShiftResponse ToResponse(this WorkShift shift) => new()
    {
        Id = shift.Id,
        StoreId = shift.StoreId,
        StaffUserId = shift.StaffUserId,
        StartAt = shift.StartAt,
        EndAt = shift.EndAt,
        Note = shift.Note,
        CreatedBy = shift.CreatedBy,
        CreatedAt = shift.CreatedAt,
        UpdatedBy = shift.UpdatedBy,
        UpdatedAt = shift.UpdatedAt
    };
}
