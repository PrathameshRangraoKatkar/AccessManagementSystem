using System.ComponentModel.DataAnnotations;

namespace AccessManagement.API.DTOs;

public class CreateAssetRequest
{
    [Required, MaxLength(150)]
    public string AssetName { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string AssetType { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int FirstApproverId { get; set; }

    [Range(1, int.MaxValue)]
    public int SecondApproverId { get; set; }
}
