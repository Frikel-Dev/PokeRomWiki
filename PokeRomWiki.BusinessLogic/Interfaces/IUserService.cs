using PokeRomWiki.BusinessLogic.ViewModels;

namespace PokeRomWiki.BusinessLogic.Interfaces
{
    public interface IUserService
    {
        Task<ResponseVM<UserVM>> GetUsersAsync(CancellationToken cancellationToken);
        Task<ResponseVM<UserVM>> GetUserAsync(int id, CancellationToken cancellationToken);
    }
}
