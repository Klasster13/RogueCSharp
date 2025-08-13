using Rogue.Domain.Entities;

namespace Rogue.DataLayer.Models;

public class MapData
{
    public int Width { get; set; }
    public int Height { get; set; }
    public required List<Point> Cells { get; set; }
}