using TravelApplication.Application.Features.Common;
using TravelApplication.Application.Features.Users.Requests;
using TravelApplication.Application.Features.Users.Responses;
using TravelApplication.Application.Interfaces.Services;

namespace TravelApplication.Infrastructure.Services;

public class UserService : IUserService
{
    public ExecutionResult<GetAllUsersResponse> GetAllUsersAsync()
    {
        throw new NotImplementedException();
    }

    public ExecutionResult<GetProfileByIdResponse> GetProfileByIdAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public ExecutionResult PostUserLoginAsync(PostUserLoginRequest request)
    {
        throw new NotImplementedException();
    }

    public ExecutionResult PostUserLogoutAsync()
    {
        throw new NotImplementedException();
    }

    public ExecutionResult PostUserRegisterAsync(PostUserRegisterRequest request)
    {
        throw new NotImplementedException();
    }
}
