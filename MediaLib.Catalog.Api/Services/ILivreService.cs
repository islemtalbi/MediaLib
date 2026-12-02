using MediaLib.Shared.Catalog;

namespace MediaLib.Catalog.Api.Services;

public enum ResultStatus { Ok, NotFound, Conflict }

public record ServiceResult<T>(ResultStatus Status, T? Value = default, string? Error = null);

public interface ILivreService
{
    Task<PagedResult<LivreDto>> ListerAsync(string? recherche, int? categorieId, string? tri, int page, int pageSize);
    Task<LivreDto?> ObtenirAsync(int id);
    Task<ServiceResult<LivreDto>> CreerAsync(LivreCreateDto dto);
    Task<ServiceResult<LivreDto>> ModifierAsync(int id, LivreCreateDto dto);
    Task<ServiceResult<bool>> SupprimerAsync(int id);
    Task<ServiceResult<LivreDto>> ReserverAsync(int id);
    Task<ServiceResult<bool>> LibererAsync(int id);
}