using Rogue.Common.Enums;
using Rogue.Domain.Entities;
using Rogue.Domain.Entities.Fighter;
using Rogue.Domain.Entities.Fighter.Enemy;
using Rogue.Domain.Options.Enums;
using Rogue.Domain.Services.MapService;

namespace Rogue.Domain.Services.MovementService.MovementStrategy.Impl;

public class BaseMovementStrategy(IMapService mapService) : IMovementStrategy
{
    private readonly IMapService _mapService = mapService;
    protected static readonly MapSymbol[] CommonBlockingSymbols = [MapSymbol.HorWall, MapSymbol.VerWall, MapSymbol.Corner, MapSymbol.Empty];
    protected static readonly MapSymbol[] BlockingSymbolsForEnemy = [MapSymbol.Door, MapSymbol.Exit, MapSymbol.Zombie, MapSymbol.Vampire, MapSymbol.Ghost, MapSymbol.Ogre, MapSymbol.SnakeMage];


    protected static readonly Dictionary<Direction, (int dy, int dx)> Directions = new()
    {
        { Direction.Top,         (-1,  0) }, // вверх
        { Direction.Right,       ( 0,  1) },  // вправо
        { Direction.Bottom,      ( 1,  0) },   // вниз
        { Direction.Left,        ( 0, -1) } // влево
    };

    protected static readonly Dictionary<Direction, (int dy, int dx)> Diagonals = new()
    {
        { Direction.TopRight,    (-1,  1) }, // вверх-вправо
        { Direction.BottomRight, ( 1,  1) }, // вниз-вправо
        { Direction.BottomLeft,  ( 1, -1) }, // вниз-влево
        { Direction.TopLeft,     (-1, -1) } // вверх-влево
    };


    public virtual Point Move(Fighter fighter, Point topLeft, Point botRight, Point target)
    {
        if (fighter is not Enemy enemy) return fighter.Point;

        var currentPosition = enemy.Point;
        bool isChasing = CalculateDistance(currentPosition, target) <= enemy.AggroRange;

        if (isChasing)
        {
            var newPosition = ChasingMovement(currentPosition, target);
            if (newPosition != currentPosition)
            {
                return newPosition;
            }
        }
        return MoveInRandomDirection(currentPosition);

    }


    protected static int CalculateDistance(Point a, Point b) => Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);


    protected bool IsMoveAllowed(Point pos)
    {
        var symbol = _mapService.GetMapSymbol(pos);
        return !CommonBlockingSymbols.Contains(symbol)
            && !BlockingSymbolsForEnemy.Contains(symbol);
    }


    protected Point MoveInRandomDirection(Point currentPosition)
    {
        foreach (var (dy, dx) in Directions.Values.OrderBy(_ => Randomizer.Next()))
        {
            var newPosition = new Point(currentPosition.Y + dy, currentPosition.X + dx);
            if (IsMoveAllowed(newPosition))
            {
                return newPosition;
            }
        }
        return currentPosition;
    }

    protected Point ChasingMovement(Point currentPosition, Point target)
    {
        var path = FindPath(currentPosition, target);
        return path.Count > 1 ? path[1] : currentPosition;
    }

    private class PathNode
    {
        public Point Position { get; set; } = Point.Base;
        public int GCost { get; set; }
        public int HCost { get; set; }
        public int FCost => GCost + HCost;
        public PathNode? Parent { get; set; }
    }

    private List<Point> FindPath(Point currentPosition, Point target)
    {
        var openSet = new List<PathNode>();
        var closedSet = new HashSet<Point>();

        openSet.Add(new PathNode
        {
            Position = currentPosition,
            GCost = 0,
            HCost = CalculateDistance(currentPosition, target)
        });

        while (openSet.Count > 0)
        {
            var currentNode = openSet.OrderBy(node => node.FCost).First();
            openSet.Remove(currentNode);
            closedSet.Add(currentNode.Position);

            if (currentNode.Position == target)
            {
                return ReconstructPath(currentNode);
            }

            foreach (var (dy, dx) in Directions.Values)
            {
                var neighborPos = new Point(
                    currentNode.Position.Y + dy,
                    currentNode.Position.X + dx
                );

                var symbol = _mapService.GetMapSymbol(neighborPos);
                if (CommonBlockingSymbols.Contains(symbol)
                    || BlockingSymbolsForEnemy.Contains(symbol)
                    || closedSet.Contains(neighborPos))
                {
                    continue;
                }

                int newGCost = currentNode.GCost + 1;

                var neighborNode = openSet.FirstOrDefault(x => x.Position.Equals(neighborPos));

                if (neighborNode == null || newGCost < neighborNode.GCost)
                {
                    if (neighborNode == null)
                    {
                        neighborNode = new PathNode { Position = neighborPos };
                        openSet.Add(neighborNode);
                    }

                    neighborNode.Parent = currentNode;
                    neighborNode.GCost = newGCost;
                    neighborNode.HCost = CalculateDistance(neighborPos, target);
                }
            }
        }

        return [];
    }

    private static List<Point> ReconstructPath(PathNode endNode)
    {
        var path = new List<Point>();
        var currentNode = endNode;

        while (currentNode != null)
        {
            path.Add(currentNode.Position);
            currentNode = currentNode.Parent;
        }

        path.Reverse();
        return path;
    }
}
