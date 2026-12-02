using MediaLib.Shared.Catalog;

namespace MediaLib.Catalog.Api.Services;

public interface IAuteurService
{
    Task<List<AuteurDto>> ListerAsync();
    Task<AuteurDto?> ObtenirAsync(int id);
    Task<ServiceResult<AuteurDto>> CreerAsync(AuteurCreateDto dto);
    Task<ServiceResult<AuteurDto>> ModifierAsync(int id, AuteurCreateDto dto);
    Task<ServiceResult<bool>> SupprimerAsync(int id);
}