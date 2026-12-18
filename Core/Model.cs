using System;
using System.Linq;
using System.Collections.Generic;
using System.Xml.Serialization;
namespace FlowersVsMushrooms.Core
{
public enum Team
{
    Flowers,
    Mushrooms
}
public enum Result
{
    Playing,
    Flowers,
    Mushrooms,
    Draw
}
public struct Position
{
    public int X, Y;
    public Position(int x, int y)
    {
        X = x;
        Y = y;
    }
    public int Distance(Position p)
    {
        return Math.Abs(X - p.X) + Math.Abs(Y - p.Y);
    }
    public bool Near(Position p)
    {
        return Math.Abs(X - p.X) <= 1 && Math.Abs(Y - p.Y) <= 1 && Distance(p) > 0;
    }
    public override string ToString()
    {
        return ((char)(65 + X)).ToString() + (Y + 1);
    }
}
public abstract class GameObject
{
    public Position At;
    public abstract Team Side { get; }
}
public class Flag : GameObject
{
    public Team Owner;
    public override Team Side
    {
        get {
            return Owner;
        }
    }
}
[XmlInclude(typeof(FlowerUnit)), XmlInclude(typeof(MushroomUnit))]
public abstract class Unit : GameObject
{
    public int Id, Style;
    public static Unit Create(Team team, int id, Position at)
    {
        Unit u = team == Team.Flowers ? (Unit) new FlowerUnit() : new MushroomUnit();
        u.Id = id;
        u.At = at;
        u.Style = id % 5;
        return u;
    }
    public Unit Copy()
    {
        return (Unit)MemberwiseClone();
    }
}
public class FlowerUnit : Unit
{
    public override Team Side
    {
        get {
            return Team.Flowers;
        }
    }
}
public class MushroomUnit : Unit
{
    public override Team Side
    {
        get {
            return Team.Mushrooms;
        }
    }
}
public struct Move
{
    public int Id;
    public Position From, To;
    public Move(Unit u, Position p)
    {
        Id = u.Id;
        From = u.At;
        To = p;
    }
}
public class GameRules
{
    public int Size = 15, Count = 15, N = 2, M = 2, Level = 1, Mode;
    public Team Human;
    public bool Valid()
    {
        return (Size == 12 || Size == 15 || Size == 18) && Count >= 11 && Count <= 20 && N >= 0 && N <= 7 && M >= 0 &&
               M <= 7 && Level >= 0 && Level <= 2 && Mode >= 0 && Mode <= 2 && (int)Human >= 0 && (int)Human <= 1;
    }
    public GameRules Copy()
    {
        return (GameRules)MemberwiseClone();
    }
}
public class Board
{
    public List<Unit> Units = new List<Unit>();
    public Flag[] Flags = new Flag[0];
    public int Size;
    public bool Inside(Position p)
    {
        return p.X >= 0 && p.X < Size && p.Y >= 0 && p.Y < Size;
    }
    public bool Free(Position p)
    {
        return Inside(p) && !Flags.Any(f => f.At.Equals(p)) && !Units.Any(u => u.At.Equals(p));
    }
    public int Enemies(GameObject obj)
    {
        int count = 0;
        foreach (Unit u in Units)
            if (u.Side != obj.Side && obj.At.Near(u.At))
                count++;
        return count;
    }
    public Board Copy()
    {
        return new Board { Size = Size, Flags = Flags.Select(f => new Flag { Owner = f.Owner, At = f.At }).ToArray(),
                           Units = Units.Select(u => u.Copy()).ToList() };
    }
    public IEnumerable<Move> Moves(Team team)
    {
        foreach (Unit u in Units.Where(v => v.Side == team))
            foreach (Position p in new[] { new Position(u.At.X + 1, u.At.Y), new Position(u.At.X - 1, u.At.Y),
                                           new Position(u.At.X, u.At.Y + 1), new Position(u.At.X, u.At.Y - 1) })
                if (Free(p))
                    yield return new Move(u, p);
    }
}
public static class PlacementService
{
    static readonly Random Dice = new Random();
    public static bool Zone(Position p, int size, Team team)
    {
        return team == Team.Flowers ? p.X < 4 : p.X >= size - 4;
    }
    public static Board Create(GameRules r)
    {
        if (!r.Valid())
            throw new ArgumentException("Недопустимые правила");
        int s = r.Size;
        Board b = new Board { Size = s,
                              Flags = new[] { new Flag { At = new Position(1, s / 2) },
                                              new Flag { Owner = Team.Mushrooms, At = new Position(s - 2, s / 2) } } };
        foreach (Flag f in b.Flags)
        {
            var cells = from x in Enumerable.Range(0, s) from y in Enumerable.Range(0, s) let p = new Position(x, y)
                where Zone(p,
  s, f.Side) && b.Free(p) orderby r.Mode == 1
  ? Dice.Next() : ((x == 0 || x == s - 1 ? 3 : x == 1 || x == s - 2 ? 2 : x == 2 || x == s - 3
                  ? 1 : 0) + 4 * (y % 2) + Math.Abs(y - s / 2) * 0.45) select p;
            foreach (Position p in cells.Take(r.Count).ToList())
                b.Units.Add(Unit.Create(f.Side, b.Units.Count, p));
        }
        return b;
    }
    public static bool Valid(Board b, GameRules r, bool start)
    {
        if (b == null || !r.Valid() || b.Size != r.Size || b.Flags == null || b.Flags.Length != 2 ||
            b.Units.Count != 2 * r.Count)
            return false;
        var occupied = new HashSet<Position>();
        var ids = new HashSet<int>();
        for (int i = 0; i < 2; i++)
        {
            Flag f = b.Flags[i];
            if (f == null || (int)f.Side != i || f.At.X != (i == 0 ? 1 : b.Size - 2) || f.At.Y != b.Size / 2 ||
                !occupied.Add(f.At))
                return false;
            if (start && b.Units.Count(u => u != null && u.Side == f.Side) != r.Count)
                return false;
        }
        return b.Units.All(u => u != null && u.Id >= 0 && u.Id < 2 * r.Count && ids.Add(u.Id) && u.Style >= 0 &&
                                u.Style < 5 && b.Inside(u.At) && occupied.Add(u.At) &&
                                (!start || Zone(u.At, b.Size, u.Side)));
    }
}
public class GameState
{
    public int Version;
    public GameRules Rules;
    public Board Initial, Field;
    public Team Turn;
    public Result Outcome;
    public int Turns, Converted, Captured;
    public double Seconds;
    public Move Last;
    public string Reason = "";
    public List<string> Log = new List<string>();
    public static GameState Start(Board b, GameRules r)
    {
        if (!PlacementService.Valid(b, r, true))
            throw new ArgumentException("Проверьте расстановку");
        return new GameState { Version = 1, Rules = r.Copy(), Initial = b.Copy(), Field = b.Copy() };
    }
    public GameState Branch()
    {
        GameState s = (GameState)MemberwiseClone();
        s.Field = Field.Copy();
        s.Log = new List<string>();
        return s;
    }
    public bool Valid()
    {
        return Version == 1 && Rules != null && Rules.Valid() && PlacementService.Valid(Initial, Rules, true) &&
               PlacementService.Valid(Field, Rules, false) &&
               (Turns == 0 || Field.Inside(Last.From) && Field.Inside(Last.To) && Last.From.Distance(Last.To) == 1) &&
               Turns >= 0 && Seconds >= 0 && Seconds < 1e9 && Enum.IsDefined(typeof(Team), Turn) &&
               Enum.IsDefined(typeof(Result), Outcome) && Converted >= 0 && Captured >= 0 && Captured <= 2 &&
               (Outcome != Result.Playing || Captured == 0 && !Field.Flags.Any(f => Field.Enemies(f) > Rules.M)) &&
               Log.All(x => x != null && x.Length < 256);
    }
}
}
