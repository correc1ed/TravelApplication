using Microsoft.EntityFrameworkCore;
using System.Reflection;
using TravelApplication.Domain.Entities;

namespace TravelApplication.Infrastructure.DataAccess;

/// <summary>
/// Контекст базы данных
/// </summary>
public class DataContext : DbContext
{
    /// <summary>
    /// Базовый конструктор
    /// </summary>
    /// <param name="options"></param>
    public DataContext(DbContextOptions<DataContext> options) : base(options) { }
    
    /// <summary>
    /// Пользователи
    /// </summary>
    public DbSet<User> Users { get; set; }

    /// <summary>
    /// Места
    /// </summary>
    public DbSet<Place> Places { get; set; }

    /// <summary>
    /// Координаты
    /// </summary>
    public DbSet<Coordinate> Coordinates { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        Assembly assemblyWithConfigurations = GetType().Assembly;
        modelBuilder.ApplyConfigurationsFromAssembly(assemblyWithConfigurations);
    }
}
