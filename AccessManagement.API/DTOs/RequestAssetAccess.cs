using System.ComponentModel.DataAnnotations;

namespace AccessManagement.API.DTOs;

public class RequestAssetAccess
{
    [Range(1, int.MaxValue)]
    public int UserId { get; set; }

    [Range(1, int.MaxValue)]
    public int AssetId { get; set; }

    [Required, MaxLength(500)]
    public string Reason { get; set; } = string.Empty;
}
