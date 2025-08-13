using Rogue.Domain.Entities;
using Rogue.Domain.Options.Enums;

namespace Rogue.DataLayer.Models;

/// <summary>
/// Data Transfer Object for saving/loading corridor information.
/// </summary>
public class CorridorData
{
    public CorridorType Type { get; set; }
    // Store the sequence of points defining the corridor path
    public required List<Point> Points { get; set; }
}