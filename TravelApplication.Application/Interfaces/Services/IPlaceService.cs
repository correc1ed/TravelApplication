using TravelApplication.Application.Features.Carts.Requests;
using TravelApplication.Application.Features.Carts.Responses;
using TravelApplication.Application.Features.Common;

namespace TravelApplication.Application.Interfaces.Services;

/// <summary>
/// Сервис для взаимодействия с местами
/// </summary>
public interface IPlaceService
{
    /// <summary>
    /// Получение места по названию
    /// </summary>
    /// <param name="name"></param>
    /// <returns></returns>
    public ExecutionResult<GetPlaceResponse> GetPlaceByNameAsync(string name);

    /// <summary>
    /// Получение места по адресу
    /// </summary>
    /// <param name="address"></param>
    /// <returns></returns>
    public ExecutionResult<GetPlaceResponse> GetPlaceByAddressAsync(string address);

    /// <summary>
    /// Получение места по координате
    /// </summary>
    /// <param name="coordinate"></param>
    /// <returns></returns>
    public ExecutionResult<GetPlaceResponse> GetPlaceByCoordinateAsync(GetPlaceByCoordinateRequest coordinate);

    /// <summary>
    /// Добавление места
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    public ExecutionResult PostCreatePlaceAsync(PostPlaceRequest request);

    /// <summary>
    /// Удаление места
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public ExecutionResult DeletePlaceByIdAsync(Guid id);

    /// <summary>
    /// Изменение данных места
    /// </summary>
    /// <param name="id"></param>
    /// <param name="request"></param>
    /// <returns></returns>
    public ExecutionResult PutPlaceByIdAsync(Guid id, PutPlaceRequest request);
}
