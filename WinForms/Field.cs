using System;
using System.Linq;
using System.Collections.Generic;
using FlowersVsMushrooms.Core;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.IO;
using FlowersVsMushrooms.Persistence;
using FlowersVsMushrooms.AI;
namespace FlowersVsMushrooms.WinForms
{
public partial class MainForm
{
    static string Time(double seconds)
    {
        return ((int)seconds / 60).ToString("00") + ":" + ((int)seconds % 60).ToString("00");
    }
    void Mark(Position p, Color color, int width = 0)
    {
        float d = 630f / S.Field.Size, x = 320 + p.X * d, y = 90 + p.Y * d;
        if (width == 0)
        {
            using (var b = new SolidBrush(color)) g.FillRectangle(b, x, y, d, d);
        }
        else
            using (var pen = new Pen(color, width)) g.DrawRectangle(pen, x + 2, y + 2, d - 4, d - 4);
    }
    void DrawGame()
    {
        bool placing = page == "place";
        Board b = S.Field;
        var r = S.Rules;
        var filter = opt.View;
        float d = 630f / b.Size;
        Panel(44, 12, 1352, 55);
        Sprite(0, 63, 14, 51);
        Sprite(5, 265, 14, 51);
        Label("Цветы  " + b.Units.Count(u => u.Side == Team.Flowers), 115, 12, 137, 55, 22);
        Label("Грибы  " + b.Units.Count(u => u.Side == Team.Mushrooms), 316, 12, 140, 55, 22);
        Label(placing    ? "Расстановка"
              : tutorial ? "Обучение"
              : page == "ending"
                  ? S.Reason
                  : (S.Turn == r.Human ? "Ваш ход" : "Ход компьютера") + "   •   " + GameEngine.Name(S.Turn),
              463, 12, 510, 55, 25, true);
        Label("Раунд  " + (1 + S.Turns / 2) + "      •      " + Time(S.Seconds), 1010, 12, 350, 55, 23);
        Panel(289, 73, 675, 679);
        Meadow(b.Size);
        if (filter.Coordinates)
            for (int i = 0; i < b.Size; i++)
            {
                Label((i + 1).ToString(), 290, (int)(90 + i * d), 30, (int)d, 16);
                Label(((char)(65 + i)).ToString(), (int)(320 + i * d), 719, (int)d, 30, 17);
            }
        if (placing)
            for (int x = 0; x < b.Size; x++)
                for (int y = 0; y < b.Size; y++)
                {
                    Position p = new Position(x, y);
                    if (PlacementService.Zone(p, b.Size, r.Human))
                        Mark(p, Color.FromArgb(78, 255, 255, 126));
                }
        if (filter.Last && S.Turns > 0)
        {
            Mark(S.Last.From, Color.Khaki, 3);
            Mark(S.Last.To, Color.Khaki, 3);
        }
        foreach (Flag f in b.Flags)
        {
            if (filter.Area)
                for (int x = -1; x <= 1; x++)
                    for (int y = -1; y <= 1; y++)
                        Mark(new Position(f.At.X + x, f.At.Y + y),
                             Color.FromArgb(58, f.Side == Team.Flowers ? Color.Yellow : Color.Red));
            Sprite(10 + (int)f.Side, 320 + f.At.X * d, 90 + f.At.Y * d, d);
            if (page == "ending" && b.Enemies(f) > r.M)
            {
                Mark(f.At, Color.Gold, 6);
                if (opt.Animation && filter.Effects)
                    for (int k = 0; k < 18; k++)
                    {
                        float distance = (float)(18 + 44 * (now - entered));
                        g.FillEllipse(Brushes.Gold, 316 + (f.At.X + .5f) * d + distance * (float)Math.Cos(k * 2.444),
                                      86 + (f.At.Y + .5f) * d + distance * (float)Math.Sin(k * 2.444), 8, 8);
                    }
            }
        }
        if (selected != null)
        {
            Mark(selected.At, Color.White, 4);
            if (!placing && (filter.Moves || tutorial))
                foreach (var m in b.Moves(S.Turn).Where(v => v.Id == selected.Id))
                {
                    Mark(m.To, Color.FromArgb(115, 0, 85, 54));
                    g.FillEllipse(Brushes.LightYellow, 314 + (m.To.X + .5f) * d, 84 + (m.To.Y + .5f) * d, 12, 12);
                }
        }
        foreach (Unit u in b.Units)
        {
            float x = 320 + u.At.X * d, y = 90 + u.At.Y * d;
            if (filter.Danger && b.Enemies(u) > 0 && b.Enemies(u) >= r.N)
                Mark(u.At, Color.OrangeRed, 3);
            double age = now - moved;
            if (opt.Animation && S.Turns > 0 && S.Last.Id == u.Id && age < .28)
            {
                float k = (float)(.5 + .5 * Math.Cos(age * Math.PI / .28));
                x += (S.Last.From.X - u.At.X) * d * k;
                y += (S.Last.From.Y - u.At.Y) * d * k;
            }
            int index = u.Style + 5 * (int)u.Side;
            float zoom = 1;
            if (opt.Animation && changed.Contains(u.Id) && age < .85)
            {
                if (age < .4)
                    index = u.Style + 5 * (int)GameEngine.Other(u.Side);
                zoom = (float)Math.Min(1, .15 + Math.Abs(age - .4) * 4);
                if (filter.Effects)
                    for (int k = 0; k < 12; k++)
                        g.FillEllipse(Brushes.LightYellow, x + d * (float)(.5 + age * Math.Sin(k * 3.1)),
                                      y + d * (float)(.5 + age * Math.Cos(k * 3.1)), 6, 6);
            }
            Sprite(index, x + d * (1 - zoom) / 2, y + d * (1 - zoom) / 2, d * zoom);
        }
        Panel(23, 148, 245, 446);
        Label("Ваша команда", 23, 164, 245, 38, 21, true);
        Sprite(5 * (int)r.Human, 75, 211, 140);
        Label(GameEngine.Name(r.Human), 23, 354, 245, 39, 28);
        Label(levels[r.Level] + " ИИ", 23, 402, 245, 34, 19, true);
        Label("Для превращения\n" + (r.N + 1) + " рядом с фигурой\n\nДля захвата\n" + (r.M + 1) + " рядом с флагом", 27,
              445, 237, 134, 18);
        Panel(988, 95, 420, 627);
        if (placing)
        {
            Label("Стартовая зона", 999, 110, 398, 50, 28, true);
            Label("Нажмите на фигуру и свободную\nклетку в выделенной зоне.\nПосле очистки ставьте по одной.", 997, 161,
                  402, 92, 19);
            Label("Размещено   " + b.Units.Count(u => u.Side == r.Human) + " / " + r.Count, 1000, 254, 396, 47, 22,
                  true);
            Btn("Очистить зону", 1027, 310, 340,
                () =>
                {
                    selected = null;
                    b.Units.RemoveAll(u => u.Side == r.Human);
                });
            Btn("Заполнить", 1027, 373, 340,
                () =>
                {
                    selected = null;
                    foreach (Unit u in PlacementService.Create(r).Units.Where(v => v.Side == r.Human))
                    {
                        if (b.Units.Count >= 2 * r.Count)
                            break;
                        if (b.Free(u.At))
                            ClickCell(u.At);
                    }
                    for (int i = 0; i < b.Size * b.Size && b.Units.Count < 2 * r.Count; i++)
                    {
                        Position p = new Position(i % b.Size, i / b.Size);
                        if (b.Free(p) && PlacementService.Zone(p, b.Size, r.Human))
                            ClickCell(p);
                    }
                });
            Btn("Сбросить", 1027, 436, 340,
                () =>
                {
                    selected = null;
                    S.Field = S.Initial.Copy();
                });
            Btn("Сохранить расстановку", 1027, 499, 340,
                () =>
                {
                    if (!PlacementService.Valid(b, r, true))
                    {
                        Notice("Расставьте все фигуры");
                        return;
                    }
                    Guard(() =>
                          {
                              store.Write("layout", b);
                              Notice("Расстановка сохранена");
                          });
                });
            Btn("Загрузить расстановку", 1027, 562, 340,
                () =>
                {
                    var layout = store.Read<Board>("layout");
                    if (PlacementService.Valid(layout, r, true))
                    {
                        selected = null;
                        S.Field = layout;
                    }
                    else
                        Notice("Нет расстановки для этих параметров");
                });
            Btn("Начать партию", 1027, 640, 340,
                () =>
                {
                    if (!PlacementService.Valid(b, r, true))
                    {
                        Notice("Расставьте все фигуры");
                        return;
                    }
                    Attach(GameState.Start(b, r));
                    Guard(() => store.Write("auto", S));
                    Navigate("game");
                },
                true);
            Btn("Назад", 44, 642, 206, Escape);
            return;
        }
        Label(tutorial ? "Первый ход" : "На поляне", 998, 112, 400, 48, 28, true);
        if (selected == null)
            Label("Выберите свою фигуру, затем\nсоседнюю клетку по прямой.\nДиагонали — только для окружения.", 996,
                  166, 404, 120, 19);
        else
        {
            Sprite(selected.Style + 5 * (int)selected.Side, 1007, 167, 96);
            Label(GameEngine.Name(selected.Side) + "   •   " + selected.At + "\nВрагов рядом   " + b.Enemies(selected) +
                      "\n" + (b.Enemies(selected) >= r.N ? "Под угрозой" : "В безопасности"),
                  1104, 158, 285, 130, 21);
        }
        Label("Журнал ходов", 998, 310, 400, 50, 25, true);
        int line = 0;
        foreach (string entry in S.Log.Skip(Math.Max(0, S.Log.Count - 7)))
            Label(entry, 996, 370 + line++ * 39, 404, 38, 19);
        if (line == 0)
            Label("Партия началась", 999, 374, 398, 40, 19);
        Label(tutorial ? "Сделайте ход, чтобы открыть правила" : "Красная рамка — угроза", 992, 655, 412, 51, 18, true);
        if (page != "game")
            return;
        if (tutorial)
        {
            Btn("Завершить обучение", 550, 755, 340, Escape);
            return;
        }
        Action[] actions = { () => Navigate("pause"), () => Navigate("restart"), () => Open("save"),
                             () => Open("load"),      () => Open("settings"),    () => Navigate("menu") };
        string[] names = { "Пауза", "Заново", "Сохранить", "Загрузить", "Настройки", "В меню" };
        for (int i = 0; i < 6; i++)
            Btn(names[i], 45 + i * 226, 756, 214, actions[i], false, 44);
    }
}
}
