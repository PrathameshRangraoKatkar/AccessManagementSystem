using System.ComponentModel.DataAnnotations;

namespace AccessManagement.API.DTOs;

public class ApprovalRequest
{
    [Range(1, int.MaxValue)]
    public int ApproverUserId { get; set; }
}
