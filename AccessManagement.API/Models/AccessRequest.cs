using System.ComponentModel.DataAnnotations;

namespace AccessManagement.API.Models;

using AccessManagement.API.Constants;
public class AccessRequest
{
    [Key]
    public int RequestId { get; set; }
    public int UserId { get; set; }
    public int AssetId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string RequestStatus { get; set; } =
    AccessManagement.API.Constants.RequestStatus.Pending;

    // Approver IDs are copied from the asset when the request is created.
    public int FirstApproverId { get; set; }
    public string FirstApprovalStatus { get; set; } =
     AccessManagement.API.Constants.RequestStatus.Pending;
    public DateTime? FirstApprovedOn { get; set; }

    public int SecondApproverId { get; set; }

    public string SecondApprovalStatus { get; set; } =
        AccessManagement.API.Constants.RequestStatus.Pending;
    public DateTime? SecondApprovedOn { get; set; }

    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

    public User? Requester { get; set; }
    public Asset? Asset { get; set; }
}
