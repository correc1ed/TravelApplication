using Microsoft.AspNetCore.Mvc;
using TravelApplication.Application.Features.Carts.Requests;
using TravelApplication.Application.Features.Carts.Responses;
using TravelApplication.Application.Interfaces.Services;
using TravelApplication.Controllers.Base;

namespace TravelApplication.Controllers;

/// <summary>
/// Контроллер места
/// </summary>
public class PlaceController : BaseController
{
    private readonly IPlaceService _placeService;

    public PlaceController(IPlaceService placeService)
    {
        _placeService = placeService;
    }

    /// <summary>
    /// Поиск места по названию
    /// </summary>
    /// <param name="name"></param>
    /// <returns></returns>
    [HttpGet("{name}")]
    public async Task<IActionResult<GetPlaceResponse>> GetPlaceByNameAsync(string name)
    {
        var result = await _placeService.GetPlaceByNameAsync(name);

        if (result.IsSuccess)
        {
            return Ok(result.Data);
        }
        else
        {
            return BadRequest(result);
        }
    }

    /// <summary>
    /// Поиск места по адресу
    /// </summary>
    /// <param name="address"></param>
    /// <returns></returns>
    [HttpGet("{address}")]
    public async Task<IActionResult<GetPlaceResponse>> GetPlaceByAddressAsync(string address)
    {
        var result = await _placeService.GetPlaceByAddressAsync(address);

        if (result.IsSuccess)
        {
            return Ok(result.Data);
        }
        else
        {
            return BadRequest(result);
        }
    }

    /// <summary>
    /// Поиск места по координатам
    /// </summary>
    /// <param name="coordinate"></param>
    /// <returns></returns>
    [HttpGet]
    public async Task<IActionResult<GetPlaceResponse>> GetPlaceByCoordinatesAsync([FromQuery] GetPlaceByCoordinateRequest coordinate)
    {
        var result = await _placeService.GetPlaceByCoordinateAsync(coordinate);

        if (result.IsSuccess)
        {
            return Ok(result.Data);
        }
        else
        {
            return BadRequest(result);
        }
    }

    /// <summary>
    /// Добавление нового места
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<IActionResult> PostPlaceAsync(PostPlaceRequest request)
    {
        var result = await _placeService.PostCreatePlaceAsync(request);

        if (result.IsSuccess)
        {
            return Ok();
        }
        else
        {
            return BadRequest(result);
        }
    }

    /// <summary>
    /// Удаление места по id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePlaceByIdAsync(Guid id)
    {
        var result = await _placeService.DeletePlaceByIdAsync(id);

        if (result.IsSuccess)
        {
            return Ok();
        }
        else
        {
            return BadRequest(result);
        }
    }
    
    /// <summary>
    /// Изменение данных места
    /// </summary>
    /// <param name="id"></param>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPut("{id}")]
    public async Task<IActionResult> PutPlaceByIdAsync(Guid id, PutPlaceRequest request)
    {
        var result = await _placeService.PutPlaceByIdAsync(id, request);

        if (result.IsSuccess)
        {
            return Ok();
        }
        else
        {
            return BadRequest(result);
        }
    }
}
