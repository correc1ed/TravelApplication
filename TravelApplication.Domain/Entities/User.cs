using System.ComponentModel.DataAnnotations;
using TravelApplication.Domain.Entities.Abstractions;

namespace TravelApplication.Domain.Entities;

/// <summary>
/// Пользователь
/// </summary>
public class User : BaseEntity
{
    /// <summary>
    /// Имя пользователя
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Почта
    /// </summary>
    [EmailAddress]
    public string Email { get; set; }

    /// <summary>
    /// Пароль
    /// </summary>
    public string Password { get; set; }

    /// <summary>
    /// Список мест
    /// </summary>
    public IEnumerable<Place> Places { get; set; } = new();
}
