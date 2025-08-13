using Rogue.Domain.Entities;
using Rogue.Domain.Options.Enums;
using Rogue.Domain.Entities.LevelComponents;
using Rogue.Common.Enums;

namespace Rogue.Common.Handlers
{
    //public static class MapSymbolHandler
    //{
    //    private static readonly Dictionary<ItemType, MapSymbol> _itemSymbolHandler = new()
    //    {
    //        { ItemType.Food, MapSymbol.Food },
    //        { ItemType.Potion, MapSymbol.Potion },
    //        { ItemType.Scroll, MapSymbol.Scroll },
    //        { ItemType.Weapon, MapSymbol.Weapon },
    //        { ItemType.Key, MapSymbol.Key },
    //        { ItemType.Treasure, MapSymbol.Treasure }
    //    };

    //    private static readonly Dictionary<EnemyType, MapSymbol> _enemySymbolHandler = new()
    //    {
    //        { EnemyType.Zombie, MapSymbol.Zombie },
    //        { EnemyType.Vampire, MapSymbol.Vampire },
    //        { EnemyType.Ghost, MapSymbol.Ghost },
    //        { EnemyType.Ogre, MapSymbol.Ogre },
    //        { EnemyType.SnakeMage, MapSymbol.SnakeMage },
    //        { EnemyType.Mimic, MapSymbol.Mimic }
    //    };


    //    public static MapSymbol GetMapSymbol(Level level, Point pos)
    //    {
    //        int outsideRoom = 0;

    //        if (level.Exit!.Point == pos) { return level.Exit!.Symbol; }

    //        foreach (var enemy in level.Enemies)
    //        {
    //            if (enemy.Point == pos)
    //            {
    //                return enemy.Symbol;
    //            }
    //        }
    //        foreach (var room in level.Sequence)
    //        {
    //            if (pos.Y <= room.TopLeft.Y || pos.Y >= room.BotRight.Y || pos.X <= room.TopLeft.X || pos.X >= room.BotRight.X)
    //            {
    //                outsideRoom++;
    //                continue;
    //            }
    //            foreach (var door in room.Doors.Values)
    //            {
    //                if (door.Point == pos)
    //                {
    //                    return door.Symbol;
    //                }
    //            }
    //            foreach (var item in room.Items)
    //            {
    //                if (item.Point == pos)
    //                {
    //                    return item.Symbol;
    //                }
    //            }
    //        }

    //        return (outsideRoom == level.Sequence.Count) ? MapSymbol.Corridor : MapSymbol.RoomFloor;
    //    }


    //public static MapSymbol GetMapSymbol(Domain.Entities.Entity obj)
    //{
    //    return obj switch
    //    {
    //        Hero => MapSymbol.Hero,
    //        Door => MapSymbol.Door,
    //        Enemy enemy => _enemySymbolHandler.GetValueOrDefault(enemy.EnemyType, MapSymbol.Unknown),
    //        Item item => _itemSymbolHandler.GetValueOrDefault(item.ItemType, MapSymbol.Unknown),
    //        Exit => MapSymbol.Exit,
    //        _ => throw new NotImplementedException("Achtung! Object without MapSymbol.")
    //    };
    //}
    //}
}
