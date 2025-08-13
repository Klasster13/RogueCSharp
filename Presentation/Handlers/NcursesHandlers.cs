using Mindmagma.Curses;
using Rogue.Common.Enums;
using Rogue.Common.Handlers;
using Rogue.Domain.Options;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace Rogue.Presentation.Handlers;

public static class NcursesHandlers
{
    private static readonly Dictionary<(MapColor, MapColor), short> _colorPairHandler = [];
    private static readonly Dictionary<MapColor, short> _mapColorHandler = new()
    {
        { MapColor.Black, CursesColor.BLACK },
        { MapColor.Red, CursesColor.RED },
        { MapColor.Green, CursesColor.GREEN },
        { MapColor.Yellow, CursesColor.YELLOW },
        { MapColor.Blue, CursesColor.BLUE },
        { MapColor.Magenta, CursesColor.MAGENTA },
        { MapColor.Cyan, CursesColor.CYAN },
        { MapColor.White, CursesColor.WHITE },
        { MapColor.Grey, CursesColor.WHITE }
    };

    public static nint InitNcurses()
    {
        var screen = NCurses.InitScreen();
        try
        {
            NCurses.SetCursor(CursesCursorState.INVISIBLE);
        }
        catch
        {
            NCurses.MoveAddString(0, 0, "Changing cursor visibility is not supported. Press any key to continue.");
            NCurses.GetChar();
        }

        NCurses.ResizeTerminal(LevelOptions.Height + 2, LevelOptions.Width);
        NCurses.Clear();
        NCurses.NoEcho();
        NCurses.CBreak();
        NCurses.Keypad(screen, true);

        if (NCurses.HasColors())
        {
            NCurses.StartColor();
        }

        return screen;
    }

    public static void DisableNcurses() => NCurses.EndWin();

    public static int InitColorPair(MapColor fontColor = MapColor.White, MapColor backgroundColor = MapColor.Black)
    {
        if (!NCurses.HasColors()) return 0;

        if (_colorPairHandler.TryGetValue((fontColor, backgroundColor), out short existingPair))
        {
            return existingPair;
        }

        if (!_mapColorHandler.TryGetValue(fontColor, out short foregroundColor))
        {
            foregroundColor = CursesColor.WHITE;
        }

        if (!_mapColorHandler.TryGetValue(backgroundColor, out short backgroundColorValue))
        {
            backgroundColorValue = CursesColor.BLACK;
        }

        short newPairNumber = (short)(_colorPairHandler.Count + 1);
        NCurses.InitPair(newPairNumber, foregroundColor, backgroundColorValue);
        _colorPairHandler.Add((fontColor, backgroundColor), newPairNumber);

        return newPairNumber;
    }

    public static int GetCenteredX(string text) => LevelOptions.Width / 2 - text.Length / 2;

    public static void HighlightMenu(int textY, int textX, int textLength, bool DeleteHighlight = false)
    {
        int space = 1;
        int startX = textX - space - 1;
        int endX = textX + textLength + space;
        int startY = textY - space;
        int endY = textY + 1;

        int pairNumber = InitColorPair(MapColor.Cyan);
        NCurses.AttributeOn(NCurses.ColorPair(pairNumber));
        DrawRect(startX, startY, endX, endY, !DeleteHighlight);
        NCurses.AttributeOff(NCurses.ColorPair(pairNumber));
    }


    public static void DrawRect(int startX, int startY, int endX, int endY, bool mode = true)
    {
        int width = endX - startX;
        int height = endY - startY;

        uint symbol = mode ? CursesLineAcs.HLINE : ' ';
        for (int x = startX; x < startX + width; x++)
        {
            NCurses.MoveAddChar(startY, x, symbol);
            NCurses.MoveAddChar(endY, x, symbol);
        }

        symbol = mode ? CursesLineAcs.VLINE : ' ';
        for (int y = startY; y < startY + height; y++)
        {
            NCurses.MoveAddChar(y, startX, symbol);
            NCurses.MoveAddChar(y, endX, symbol);
        }

        symbol = mode ? '+' : ' ';
        NCurses.MoveAddChar(startY, startX, symbol);
        NCurses.MoveAddChar(startY, endX, symbol);
        NCurses.MoveAddChar(endY, startX, symbol);
        NCurses.MoveAddChar(endY, endX, symbol);
    }

    public static string GetString(int startY, int startX, int maxLength = 10, int minLength = 3, string errorMessage = "")
    {
        string empty = new(' ', errorMessage.Length);

        try { NCurses.SetCursor(1); } catch { }

        NCurses.Echo();
        StringBuilder playerName = new();

        while (true)
        {
            NCurses.Move(startY, startX);

            NCurses.GetString(playerName, maxLength);
            if (playerName.Length >= minLength && playerName.Length <= maxLength)
            {
                break;
            }
            NCurses.MoveAddString(startY + 1, startX, errorMessage);
            NCurses.Refresh();
            Task.Delay(1500).Wait();
            NCurses.MoveAddString(startY, startX, empty);
            NCurses.MoveAddString(startY + 1, startX, empty);
            playerName.Clear();
            NCurses.Refresh();
        }

        try { NCurses.SetCursor(0); } catch { }

        NCurses.NoEcho();
        return playerName.ToString();
    }

    public static void PrintInfo(string title, string anyButton)
    {

        int titleX = GetCenteredX(title);
        int titleY = 0;
        int anyButtonX = GetCenteredX(anyButton);
        int anyButtonY = LevelOptions.Height - 1;

        NCurses.Clear();
        DrawRect(0, 0, LevelOptions.Width - 1, LevelOptions.Height - 1);
        NCurses.MoveAddString(titleY, titleX, " " + title + " ");
        NCurses.MoveAddString(anyButtonY, anyButtonX, " " + anyButton + " ");
    }

    public static void PrintStats((string, bool)[] stats, int startNumber)
    {
        int startY = 2;
        int startX = 2;
        int space = 1;

        int winnerColor = InitColorPair(MapColor.Green, MapColor.Black);
        int looserColor = InitColorPair(MapColor.Red, MapColor.Black);

        foreach (var (line, state) in stats)
        {
            var pairNumber = state ? winnerColor : looserColor;
            NCurses.AttributeOn(NCurses.ColorPair(pairNumber));
            NCurses.MoveAddString(startY, startX, $"{startNumber,-3}");
            NCurses.AttributeOff(NCurses.ColorPair(pairNumber));
            NCurses.AddString(line);
            startY += space;
            startNumber++;
        }
    }
}
