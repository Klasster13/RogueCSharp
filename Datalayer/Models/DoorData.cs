using Rogue.Common.Enums;
using Rogue.Domain.Entities;

namespace Rogue.DataLayer.Models;

public class DoorData
{
    public required Point Position { get; set; }
    public bool IsOpened { get; set; }
    public required MapColor Color { get; set; }
}