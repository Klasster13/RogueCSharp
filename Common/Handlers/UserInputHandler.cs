using Mindmagma.Curses;
using Rogue.Common.Enums;

namespace Rogue.Common.Handlers;

internal class UserInputHandler
{
    private static readonly Dictionary<UserAction, List<int>> typeHandler;

    static UserInputHandler()
    {
        typeHandler = CreateTypeHandler();
    }

    public static UserAction GetUserAction(int keyPressed)
    {
        if (keyPressed >= 'A' && keyPressed <= 'Z')
        {
            keyPressed += 32;
        }

        foreach (var input in typeHandler)
        {
            if (input.Value.Contains(keyPressed))
            {
                return input.Key;
            }
        }
        return UserAction.None;
    }

    private static Dictionary<UserAction, List<int>> CreateTypeHandler()
    {
        Dictionary<UserAction, List<int>> typeHandler = new()
        {
            { UserAction.None, [0]},
            { UserAction.Zero, ['0']},
            { UserAction.One, ['1']},
            { UserAction.Two, ['2']},
            { UserAction.Three, ['3']},
            { UserAction.Four, ['4']},
            { UserAction.Five, ['5']},
            { UserAction.Six, ['6']},
            { UserAction.Seven,  ['7']},
            { UserAction.Eight, ['8']},
            { UserAction.Nine, ['9']},
            { UserAction.Up, ['w', CursesKey.UP] },
            { UserAction.Left, ['a', CursesKey.LEFT] },
            { UserAction.Right, ['d', CursesKey.RIGHT] },
            { UserAction.Down, ['s', CursesKey.DOWN] },
            { UserAction.Weapon, ['h'] },
            { UserAction.Food, ['j'] },
            { UserAction.Potion, ['k'] },
            { UserAction.Scroll, ['e'] },
            { UserAction.Key, ['l'] },
            { UserAction.Next, [' '] },
            { UserAction.Exit, [CursesKey.ESC] },
            { UserAction.Start, ['\n'] },
            { UserAction.CurrentStats, [ CursesKey.KEY_F(2)] }
        };

        return typeHandler;
    }

    public static int GetNumberFromUserAction(UserAction action)
    {
        return action switch
        {
            UserAction.Zero => 0,
            UserAction.One => 1,
            UserAction.Two => 2,
            UserAction.Three => 3,
            UserAction.Four => 4,
            UserAction.Five => 5,
            UserAction.Six => 6,
            UserAction.Seven => 7,
            UserAction.Eight => 8,
            UserAction.Nine => 9,
            _ => -1
        };
    }

    public static void WaitUntilUserAction(UserAction expectedAction)
    {
        while (UserInputHandler.GetUserAction(NCurses.GetChar()) != expectedAction) ;
    }
}