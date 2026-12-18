using CampusFlow.Api.DTOs;
using System.ComponentModel.DataAnnotations;
namespace CampusFlow.Api.DTOs;

public class CreateBookingRequest
{
    [Required]
    public string ResourceId { get; set; } = string.Empty;

    [Required]
    public string StudentId { get; set; } = string.Empty;
}
