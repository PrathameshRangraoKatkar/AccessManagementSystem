namespace AccessManagement.API.Models;

public class UserAssetAccess
{
    
    public int AccessId { get; set; }
    public int UserId { get; set; }
    public int AssetId { get; set; }
    public int GrantedByUserId { get; set; }
    public DateTime GrantedOn { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;

    public User? User { get; set; }
    public Asset? Asset { get; set; }
}
