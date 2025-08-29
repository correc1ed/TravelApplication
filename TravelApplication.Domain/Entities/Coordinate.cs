using TravelApplication.Domain.Entities.Abstractions;

namespace TravelApplication.Domain.Entities;

public class Coordinate : BaseEntity
{
    /// <summary>
    /// Координата X
    /// </summary>
    public int X { get; set; }

    /// <summary>
    /// Координата Y
    /// </summary>
    public int Y { get; set; }

    /// <summary>
    /// Id места
    /// </summary>
    public Guid PlaceId { get; set; }

    /// <summary>
    /// Место
    /// </summary>
    public Place Place { get; set; }
}
