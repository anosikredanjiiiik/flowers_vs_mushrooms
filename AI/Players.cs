using System;
using System.Linq;
using System.Collections.Generic;
using FlowersVsMushrooms.Core;
using System.Threading;
namespace FlowersVsMushrooms.AI
{
public interface IComputerPlayer
{
    Move Choose(GameState s, CancellationToken cancel);
}
public class EasyAI : IComputerPlayer
{
    public Move Choose(GameState s, CancellationToken cancel)
    {
        cancel.ThrowIfCancellationRequested();
        var choices = s.Field.Moves(s.Turn).ToArray();
        return choices[new Random().Next(choices.Length)];
    }
}
public class MediumAI : IComputerPlayer
{
    protected GameState After(GameState s, Move move)
    {
        var next = s.Branch();
        new GameEngine(next).Play(move, 0);
        return next;
    }
    protected int Score(GameState s, Team us)
    {
        if (s.Outcome == Result.Draw)
            return 0;
        if (s.Outcome != Result.Playing)
            return (int)s.Outcome == (int)us + 1 ? 100000 : -100000;
        Board b = s.Field;
        int value = 0;
        foreach (Unit u in b.Units)
        {
            int distance = u.At.Distance(b.Flags[(int)GameEngine.Other(u.Side)].At);
            int risk = b.Enemies(u);
            value += (u.Side == us ? 1 : -1) * (150 - 4 * distance - 3 * risk - (risk > s.Rules.N ? 120 : 0));
        }
        foreach (Flag f in b.Flags)
        {
            int enemies = b.Enemies(f);
            value += (f.Side == us ? -1 : 1) * (65 * enemies + (enemies == s.Rules.M ? 50 : 0));
        }
        return value;
    }
    protected virtual int Evaluate(GameState next, Team us, CancellationToken cancel)
    {
        return Score(next, us);
    }
    public Move Choose(GameState s, CancellationToken cancel)
    {
        int best = int.MinValue;
        Move answer = new Move();
        var random = new Random();
        foreach (Move move in s.Field.Moves(s.Turn))
        {
            cancel.ThrowIfCancellationRequested();
            int score = Evaluate(After(s, move), s.Turn, cancel);
            if (score > best || score == best && random.Next(3) == 0)
            {
                best = score;
                answer = move;
            }
        }
        return answer;
    }
}
public class HardAI : MediumAI
{
    // Второй уровень дерева выбирает худший для компьютера ответ.
    protected override int Evaluate(GameState next, Team us, CancellationToken cancel)
    {
        if (next.Outcome != Result.Playing || next.Turn == us)
            return Score(next, us);
        int worst = int.MaxValue;
        foreach (Move reply in next.Field.Moves(next.Turn))
        {
            cancel.ThrowIfCancellationRequested();
            worst = Math.Min(worst, Score(After(next, reply), us));
        }
        return worst;
    }
}
}
