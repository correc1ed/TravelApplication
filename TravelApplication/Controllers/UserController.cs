using Microsoft.AspNetCore.Mvc;
using TravelApplication.Application.Features.Users.Requests;
using TravelApplication.Application.Features.Users.Responses;
using TravelApplication.Application.Interfaces.Services;
using TravelApplication.Controllers.Base;

namespace TravelApplication.Controllers;

/// <summary>
/// Контроллер пользователя
/// </summary>
public class UserController : BaseController
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>
    /// Получение данных пользователя по Id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<GetProfileByIdResponse>> GetProfileByIdAsync([FromRoute] Guid id)
    {
        var result = await _userService.GetProfileByIdAsync(id);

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
    /// Получение данных пользователя по Id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpGet]
    public async Task<ActionResult<GetAllUsersResponse>> GetAllUsersAsync()
    {
        var result = await _userService.GetAllUsersAsync();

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
    /// Регистрация пользователя
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<IActionResult> PostUserRegisterAsync([FromBody] PostUserRegisterRequest request)
    {
        var result = await _userService.PostUserRegisterAsync(request);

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
    /// Аутентификация пользователя
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<ActionResult> PostUserLoginAsync([FromBody] PostUserLoginRequest request)
    {
        var result = await _userService.PostUserLoginAsync(request);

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
    /// Выход пользователя из аккаунта
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<ActionResult> PostUserLogoutAsync()
    {
        var result = await _userService.PostUserLogoutAsync();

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
