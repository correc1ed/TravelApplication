using TravelApplication.Application.Features.Common;
using TravelApplication.Application.Features.Users.Requests;
using TravelApplication.Application.Features.Users.Responses;

namespace TravelApplication.Application.Interfaces.Services;

/// <summary>
/// Сервис для взаимодействия с пользователями
/// </summary>
public interface IUserService
{
    /// <summary>
    /// Получение данных пользователя по id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public ExecutionResult<GetProfileByIdResponse> GetProfileByIdAsync(Guid id);

    /// <summary>
    /// Получение данных всех пользователей
    /// </summary>
    /// <returns></returns>
    public ExecutionResult<GetAllUsersResponse> GetAllUsersAsync();

    /// <summary>
    /// Регистрация пользователя
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    public ExecutionResult PostUserRegisterAsync(PostUserRegisterRequest request);

    /// <summary>
    /// Авторизация пользователя
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    public ExecutionResult PostUserLoginAsync(PostUserLoginRequest request);

    /// <summary>
    /// Выход из аккаунта пользователя
    /// </summary>
    /// <returns></returns>
    public ExecutionResult PostUserLogoutAsync();
}
