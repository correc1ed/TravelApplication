using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelApplication.Domain.Entities.Abstractions;

namespace TravelApplication.Domain.Entities;

/// <summary>
/// Место
/// </summary>
public class Place : BaseEntity
{
    /// <summary>
    /// Название места
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Описание места
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// Адрес
    /// </summary>
    public string Address { get; set; }

    /// <summary>
    /// Координаты
    /// </summary>
    public Coordinate Coordinate { get; set; }

    /// <summary>
    /// Id пользователя
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// Пользователь
    /// </summary>
    public User User { get; set; }
}
