using AccessManagement.API.DTOs;
using AccessManagement.API.Models;

namespace AccessManagement.API.Interfaces;

public interface IAssetService
{
    Task<(Asset? Asset, string? Error)> CreateAssetAsync(
        CreateAssetRequest request);
}