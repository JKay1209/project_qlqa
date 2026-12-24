using Shared.DTOs.Menu;
namespace Client.Services;

internal sealed class CatalogService : ApiService
{
    public Task<MenuDto> LoadAsync() => GetAsync<MenuDto>("api/menu?onlyAvailable=true");
}
