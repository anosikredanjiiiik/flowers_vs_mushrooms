using System;
using System.Linq;
using System.Collections.Generic;
namespace FlowersVsMushrooms.Core
{
public static class ConversionService
{
    public static List<int> Apply(GameState s)
    {
        // Сначала читаем неизменяемый снимок, затем заменяем объекты по индексам.
        Board snapshot = s.Field.Copy();
        var changed = new List<int>();
        for (int i = 0; i < snapshot.Units.Count; i++)
        {
            Unit u = snapshot.Units[i];
            if (snapshot.Enemies(u) <= s.Rules.N)
                continue;
            Unit v = Unit.Create(GameEngine.Other(u.Side), u.Id, u.At);
            v.Style = u.Style;
            s.Field.Units[i] = v;
            changed.Add(u.Id);
            s.Log.Add(u.At + " → " + GameEngine.Name(v.Side));
        }
        s.Converted += changed.Count;
        return changed;
    }
}
public static class FlagCaptureService
{
    public static void Check(GameState s)
    {
        var lost = s.Field.Flags.Where(f => s.Field.Enemies(f) > s.Rules.M).ToArray();
        s.Captured = lost.Length;
        if (lost.Length == 0)
            return;
        s.Outcome = lost.Length == 2 ? Result.Draw : lost[0].Side == Team.Flowers ? Result.Mushrooms : Result.Flowers;
        s.Reason =
            lost.Length == 2 ? "Оба флага захвачены" : "Захвачен флаг команды «" + GameEngine.Name(lost[0].Side) + "»";
        s.Log.Add(s.Reason);
    }
}
public class GameEngine
{
    public GameState State { get; private set; }
    public int Revision { get; private set; }
    public bool Paused { get; private set; }
    public event Action<List<int>> Moved;
    public GameEngine(GameState state)
    {
        State = state;
    }
    public static Team Other(Team team)
    {
        return team == Team.Flowers ? Team.Mushrooms : Team.Flowers;
    }
    public static string Name(Team team)
    {
        return team == Team.Flowers ? "Цветы" : "Грибы";
    }
    public void Pause(bool value)
    {
        Paused = value;
        Revision++;
    }
    public void Restart()
    {
        State = GameState.Start(State.Initial, State.Rules);
        Pause(false);
    }
    public void CheckPass()
    {
        if (State.Outcome != Result.Playing || State.Field.Moves(State.Turn).Any())
            return;
        State.Log.Add(Name(State.Turn) + " пропускают ход");
        State.Turn = Other(State.Turn);
        if (!State.Field.Moves(State.Turn).Any())
        {
            State.Outcome = Result.Draw;
            State.Reason = "У обеих команд нет ходов";
        }
    }
    public bool Play(Move move, int revision)
    {
        if (revision != Revision || Paused || State.Outcome != Result.Playing ||
            !State.Field.Moves(State.Turn).Contains(move))
            return false;
        Revision++;
        State.Turns++;
        State.Last = move;
        State.Field.Units.First(u => u.Id == move.Id).At = move.To;
        State.Log.Add(State.Turns + ". " + Name(State.Turn) + "   " + move.From + " → " + move.To);
        List<int> changes = ConversionService.Apply(State);
        FlagCaptureService.Check(State);
        if (State.Outcome == Result.Playing)
        {
            State.Turn = Other(State.Turn);
            CheckPass();
        }
        if (Moved != null)
            Moved(changes);
        return true;
    }
}
}
