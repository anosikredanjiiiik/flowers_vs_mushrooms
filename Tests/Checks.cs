using System;
using System.Linq;
using System.Collections.Generic;
using FlowersVsMushrooms.Core;
using FlowersVsMushrooms.Persistence;
using FlowersVsMushrooms.AI;
using System.IO;
using System.Threading;
namespace FlowersVsMushrooms.Tests
{
class Checks
{
    static int count;
    static List<string> report =
        new List<string> { "# Проверка сборки", "", "|№|Функция|Вход|Ожидание|Получено|Статус|",
                           "|---|---|---|---|---|---|" };
    static void Test(string title, string data, object expected, object actual)
    {
        bool ok = object.Equals(expected, actual);
        report.Add("|" + (++count) + "|" + title + "|" + data + "|" + expected + "|" + actual + "|" +
                   (ok ? "OK" : "Ошибка") + "|");
        Console.WriteLine(count + " " + title + " " + actual);
        if (!ok)
            throw new Exception(title);
    }
    static GameState Fresh()
    {
        var r = new GameRules { Size = 12, Count = 11 };
        return GameState.Start(PlacementService.Create(r), r);
    }
    static GameState Demo(int k)
    {
        var s = Fresh();
        s.Field.Units.Clear();
        Team us = k == 0 || k == 3 ? Team.Mushrooms : Team.Flowers;
        s.Rules.Human = s.Turn = us;
        Action<Team, int, int> add = (team, x, y) =>
            s.Field.Units.Add(Unit.Create(team, s.Field.Units.Count, new Position(x, y)));
        if (k < 2)
        {
            add(us, 5, 3);
            add(us, 4, 5);
            add(us, 6, 5);
            add(GameEngine.Other(us), 5, 5);
            s.Log.Add("F4 → F5");
        }
        else
        {
            int x = us == Team.Flowers ? 9 : 2;
            add(us, x, 4);
            add(us, x, 6);
            add(us, x, 7);
            if (k >= 4)
            {
                s.Rules.N = 1;
                add(Team.Mushrooms, 2, 6);
                add(Team.Mushrooms, 2, 7);
                add(Team.Mushrooms, 3, 5);
                add(Team.Flowers, 2, 5);
                if (k == 4)
                    s.Field.Units[2].At = new Position(8, 9);
            }
            s.Log.Add(x == 9 ? "J5 → J6" : "C5 → C6");
        }
        foreach (Team t in new[] { Team.Flowers, Team.Mushrooms })
            for (int i = 0; s.Field.Units.Count(u => u.Side == t) < 11; i++)
                add(t, i, t == Team.Flowers ? 0 : 11);
        return s;
    }
    static Move First(GameState s)
    {
        return s.Field.Moves(s.Turn).First(m => m.Id == 0 && m.To.Y == m.From.Y + 1);
    }
    static void Main()
    {
        var db = new Storage(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString()));
        var examples = new Storage(Path.GetFullPath("Examples"));
        var s = Fresh();
        Board b = s.Field;
        GameEngine e = new GameEngine(s);
        Test("Поле", "12 × 12", 144, b.Size * b.Size);
        Test("Размер", "10", false, new GameRules { Size = 10 }.Valid());
        Test("Расстановка", "12,15,18 × 11–20 × три режима", true,
             new[] { 12, 15, 18 }.All(size => Enumerable.Range(11, 10).All(
                                          n => Enumerable.Range(0, 3).All(
                                              mode =>
                                              {
                                                  var r = new GameRules { Size = size, Count = n, Mode = mode };
                                                  return PlacementService.Valid(PlacementService.Create(r), r, true);
                                              }))));
        Test("Состав", "11 + 11", 22, b.Units.Count);
        Move legal = b.Moves(s.Turn).First();
        var unit = b.Units.First(u => u.Id == legal.Id);
        Test("Граница", "X = -1", false, e.Play(new Move(unit, new Position(-1, 1)), 0));
        Test("Занятая клетка", "Позиция союзника", false, e.Play(new Move(unit, b.Units[1].At), 0));
        Test("Флаг", "Клетка флага", false, b.Free(b.Flags[0].At));
        Test("Чужая фигура", "Грибы начинают", false, e.Play(b.Moves(Team.Mushrooms).First(), 0));
        e.Pause(true);
        Test("Пауза", "Ход при паузе", false, e.Play(legal, e.Revision));
        e.Pause(false);
        Test("Устаревший ответ", "Ревизия 0", false, e.Play(legal, 0));
        Test("Продолжение и движение", legal.To.ToString(), true, e.Play(legal, e.Revision));
        Test("Очередь", "После цветов", Team.Mushrooms, s.Turn);
        db.Write("slot", s);
        Test("Запись", "slot.xml", true, File.Exists(db.PathOf("slot")));
        Test("Загрузка", "Счётчик хода", 1, db.Read<GameState>("slot").Turns);
        e.Restart();
        Test("Перезапуск", "Исходная клетка", legal.From, e.State.Field.Units.First(u => u.Id == legal.Id).At);
        for (int i = 0; i < 6; i++)
        {
            s = Demo(i);
            examples.Write("demo" + i, s);
            s = examples.Read<GameState>("demo" + i);
            e = new GameEngine(s);
            e.Play(First(s), 0);
            if (i < 2)
                Test("Превращение", i == 0 ? "Цветок" : "Гриб", s.Rules.Human, s.Field.Units[3].Side);
            else
                Test("Флаги", s.Log[0],
                     new[] { Result.Flowers, Result.Mushrooms, Result.Mushrooms, Result.Draw }[i - 2], s.Outcome);
        }
        Test("Конец", "Ход после ничьей", false, e.Play(s.Last, e.Revision));
        Test("Одновременность", "Две смены при n=0", 2,
             ConversionService
                 .Apply(new GameState { Rules = new GameRules { N = 0 },
                                        Field = new Board { Units = { Unit.Create(0, 0, new Position(1, 1)),
                                                                      Unit.Create(Team.Mushrooms, 1,
                                                                                  new Position(2, 2)) } } })
                 .Count);
        s = Demo(1);
        Test("Строго больше n", "2 рядом, n=2", 0, ConversionService.Apply(s).Count);
        s = Demo(2);
        FlagCaptureService.Check(s);
        Test("Строго больше m", "2 рядом, m=2", Result.Playing, s.Outcome);
        foreach (var ai in new IComputerPlayer[] { new EasyAI(), new MediumAI(), new HardAI() })
            Test(ai.GetType().Name, "Допустимость", true,
                 s.Field.Moves(s.Turn).Contains(ai.Choose(s, CancellationToken.None)));
        s.Field.Units.RemoveAll(u => u.Side == Team.Flowers);
        e = new GameEngine(s);
        e.CheckPass();
        Test("Пропуск", "Нет цветов", Team.Mushrooms, s.Turn);
        s.Field.Units.Clear();
        e.CheckPass();
        Test("Нет ходов", "Пустая доска", Result.Draw, s.Outcome);
        db.Write("options", new GameSettings { SoundVolume = 40 });
        Test("Настройки", "Громкость", 40, db.Read<GameSettings>("options").SoundVolume);
        File.WriteAllText(db.PathOf("slot"), "<");
        Test("Повреждение", "Обрыв XML", true, db.Read<GameState>("slot") == null);
        db.Write("layout", b);
        Test("Запись расстановки", "layout", true, File.Exists(db.PathOf("layout")));
        Test("Чтение расстановки", "layout", 22, db.Read<Board>("layout").Units.Count);
        db.Write("filter", new DisplayFilter { Name = "Лес", Moves = false });
        Test("Запись фильтра", "Лес", true, File.Exists(db.PathOf("filter")));
        Test("Чтение фильтра", "Ходы скрыты", false, db.Read<DisplayFilter>("filter").Moves);
        History h = new History();
        h.Add(s);
        h.Add(Fresh());
        Test("Статистика", "Ничья и активная игра", 1, h.Games.Count);
        db.Export(h);
        Test("Экспорт", "Строки CSV", 2, File.ReadAllLines(Path.Combine(db.Root, "results.csv")).Length);
        Console.WriteLine("OK " + count);
        File.WriteAllLines("docs/08_testing.md", report);
    }
}
}
