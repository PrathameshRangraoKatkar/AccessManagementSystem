namespace AccessManagement.API.Models;

public class Asset
{
    public int AssetId { get; set; }
    public string AssetName { get; set; } = string.Empty;
    public string AssetType { get; set; } = string.Empty;
    public int FirstApproverId { get; set; }
    public int SecondApproverId { get; set; }
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

    public User? FirstApprover { get; set; }
    public User? SecondApprover { get; set; }
}
