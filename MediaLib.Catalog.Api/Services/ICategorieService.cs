using MediaLib.Shared.Catalog;

namespace MediaLib.Catalog.Api.Services;

public interface ICategorieService
{
    Task<List<CategorieDto>> ListerAsync();
    Task<CategorieDto?> ObtenirAsync(int id);
    Task<ServiceResult<CategorieDto>> CreerAsync(CategorieCreateDto dto);
    Task<ServiceResult<CategorieDto>> ModifierAsync(int id, CategorieCreateDto dto);
    Task<ServiceResult<bool>> SupprimerAsync(int id);
}