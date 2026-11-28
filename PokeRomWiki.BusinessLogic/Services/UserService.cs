using Microsoft.EntityFrameworkCore;
using PokeRomWiki.BusinessLogic.Helpers.Constants;
using PokeRomWiki.BusinessLogic.Interfaces;
using PokeRomWiki.BusinessLogic.ViewModels;
using PokeRomWiki.DataAccess.Data;

namespace PokeRomWiki.BusinessLogic.Services
{
    public sealed class UserService(AppDbContext dbContext) : IUserService
    {
        public async Task<ResponseVM<UserVM>> GetUsersAsync(CancellationToken cancellationToken)
        {
            try
            {
                List<UserVM> users = await dbContext.Users
                    .AsNoTracking()
                    .Select(user => new UserVM
                    {
                        Id = user.Id,
                        Username = user.Username,
                        Role = user.Role,
                        Email = user.Email
                    })
                    .ToListAsync(cancellationToken);

                if (users.Count == 0)
                {
                    return new ResponseVM<UserVM>
                    {
                        Response = null,
                        ResponseCode = ResponseCode.NotFound,
                        Message = "No users found",
                        Code = Code.NotFound
                    };
                }

                return new ResponseVM<UserVM>
                {
                    Response = users,
                    ResponseCode = ResponseCode.Ok,
                    Message = "Users retrieved successfully",
                    Code = Code.Success
                };
            }
            catch (Exception ex)
            {
                return new ResponseVM<UserVM>
                {
                    Response = null,
                    ResponseCode = ResponseCode.InternalServerError,
                    Message = $"An error occurred while retrieving users: {ex.Message}",
                    Code = Code.Error
                };
            }
        }

        public async Task<ResponseVM<UserVM>> GetUserAsync(int id, CancellationToken cancellationToken)
        {
            try
            {
                UserVM? user = await dbContext.Users
                    .AsNoTracking()
                    .Where(user => user.Id == id)
                    .Select(user => new UserVM
                    {
                        Id = user.Id,
                        Username = user.Username,
                        Role = user.Role,
                        Email = user.Email
                    })
                    .FirstOrDefaultAsync(cancellationToken);

                if (user is null)
                {
                    return new ResponseVM<UserVM>
                    {
                        Response = null,
                        ResponseCode = ResponseCode.NotFound,
                        Message = $"User with id {id} was not found",
                        Code = Code.NotFound
                    };
                }

                return new ResponseVM<UserVM>
                {
                    Response = [user],
                    ResponseCode = ResponseCode.Ok,
                    Message = "User retrieved successfully",
                    Code = Code.Success
                };
            }
            catch (Exception ex)
            {
                return new ResponseVM<UserVM>
                {
                    Response = null,
                    ResponseCode = ResponseCode.InternalServerError,
                    Message = $"An error occurred while retrieving the user: {ex.Message}",
                    Code = Code.Error
                };
            }
        }
    }
}
