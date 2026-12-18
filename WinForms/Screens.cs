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
    void Box(string title, int width = 840)
    {
        Panel(720 - width / 2, 43, width, 724);
        Label(title, 730 - width / 2, 62, width - 20, 72, 37, true);
    }
    void Return()
    {
        Btn("Назад", 565, 688, 310, Escape);
    }
    void Row(string title, string value, int x, int y, int w, Action action)
    {
        Label(title, x, y, w / 2, 48, 19);
        Btn(value, x + w / 2, y, w / 2, action, false, 46, 19);
    }
    void Toggle(string title, bool value, int x, int y, Action action)
    {
        Btn(title + "    " + (value ? "✓" : "—"), x, y, 350,
            () =>
            {
                action();
                SaveOptions();
            },
            value, 46, 19);
    }
    void RulesRows(GameRules r, int x, int y, int w)
    {
        Action save = () =>
        {
            if (page == "settings")
                SaveOptions();
        };
        Row("Поле", r.Size + " × " + r.Size, x, y, w,
            () =>
            {
                r.Size = r.Size == 18 ? 12 : r.Size + 3;
                save();
            });
        Row("Фигур", r.Count.ToString(), x, y + 61, w,
            () =>
            {
                r.Count = r.Count == 20 ? 11 : r.Count + 1;
                save();
            });
        Row("Сложность", levels[r.Level], x, y + 122, w,
            () =>
            {
                r.Level = (r.Level + 1) % 3;
                save();
            });
        Row("Превращение", "n = " + r.N, x, y + 183, w,
            () =>
            {
                r.N = (r.N + 1) % 8;
                save();
            });
        Row("Захват", "m = " + r.M, x, y + 244, w,
            () =>
            {
                r.M = (r.M + 1) % 8;
                save();
            });
        Row("Расстановка", modes[r.Mode], x, y + 305, w,
            () =>
            {
                r.Mode = (r.Mode + 1) % 3;
                save();
            });
    }
    void SaveFilter()
    {
        string name = input.Trim();
        if (name == "")
        {
            Notice("Введите название");
            return;
        }
        opt.View.Name = name;
        profiles.Items.RemoveAll(v => v.Name == name);
        profiles.Items.Add(opt.View);
        Guard(() =>
              {
                  store.Write("filters", profiles);
                  profiles = store.Read<Profiles>("filters");
                  profile = profiles.Items.Count - 1;
                  SaveOptions();
                  Navigate("filters");
              });
    }
    void Settings()
    {
        var v = opt.View;
        if (page == "name")
        {
            Box("Название профиля");
            Label("Введите до 18 символов. Совпадающее имя заменит профиль.", 320, 220, 800, 80, 21);
            Panel(465, 330, 510, 70);
            Label(input + "│", 470, 330, 500, 70, 26, true);
            Btn("Сохранить", 565, 475, 310, SaveFilter, true);
            Return();
            return;
        }
        if (page == "filters")
        {
            Box("Фильтры поля");
            Toggle("Координаты", v.Coordinates, 350, 175, () => v.Coordinates = !v.Coordinates);
            Toggle("Допустимые ходы", v.Moves, 740, 175, () => v.Moves = !v.Moves);
            Toggle("Последний ход", v.Last, 350, 240, () => v.Last = !v.Last);
            Toggle("Угрозы", v.Danger, 740, 240, () => v.Danger = !v.Danger);
            Toggle("Область флага", v.Area, 350, 305, () => v.Area = !v.Area);
            Toggle("Светлячки и частицы", v.Effects, 740, 305, () => v.Effects = !v.Effects);
            Btn("Сохранить как…", 525, 388, 390,
                () =>
                {
                    input = "";
                    Navigate("name");
                },
                true);
            var list = profiles.Items;
            if (list.Count > 0)
            {
                profile = Math.Min(profile, list.Count - 1);
                Btn("‹", 400, 489, 80, () => profile = (profile + list.Count - 1) % list.Count);
                Label(list[profile].Name + "   " + (profile + 1) + " / " + list.Count, 480, 489, 480, 49, 22, true);
                Btn("›", 960, 489, 80, () => profile = (profile + 1) % list.Count);
                Btn("Применить", 400, 570, 300,
                    () =>
                    {
                        opt.View = list[profile];
                        profiles = store.Read<Profiles>("filters");
                        SaveOptions();
                        Notice("Профиль применён");
                    });
                Btn("Удалить", 740, 570, 300,
                    () =>
                    {
                        list.RemoveAt(profile);
                        Guard(() => store.Write("filters", profiles));
                    });
            }
            else
                Label("Сохранённых профилей пока нет", 320, 500, 800, 60, 21);
            Return();
            return;
        }
        Box("Настройки", 1040);
        Label("Для новых партий", 235, 134, 441, 43, 22, true);
        RulesRows(opt.Rules, 230, 190, 441);
        Row("Команда", GameEngine.Name(opt.Rules.Human), 230, 556, 441,
            () =>
            {
                opt.Rules.Human = GameEngine.Other(opt.Rules.Human);
                SaveOptions();
            });
        Toggle("Музыка", opt.Music, 782, 146,
               () =>
               {
                   opt.Music = !opt.Music;
                   audio.Music(false, opt);
               });
        Row("Громкость", opt.MusicVolume + " %", 738, 205, 436,
            () =>
            {
                opt.MusicVolume = (opt.MusicVolume + 10) % 110;
                audio.Music(false, opt);
                SaveOptions();
            });
        Toggle("Звуки", opt.Sound, 782, 266, () => opt.Sound = !opt.Sound);
        Row("Громкость", opt.SoundVolume + " %", 738, 327, 436,
            () =>
            {
                opt.SoundVolume = (opt.SoundVolume + 10) % 110;
                SaveOptions();
                audio.Play("step", opt);
            });
        Toggle("Анимации", opt.Animation, 782, 388, () => opt.Animation = !opt.Animation);
        Toggle("На весь экран", opt.Full, 782, 449,
               () =>
               {
                   opt.Full = !opt.Full;
                   WindowMode();
               });
        Btn("Фильтры поля", 782, 518, 350, () => Navigate("filters"), true);
        Btn("Вернуть исходные настройки", 782, 582, 350,
            () =>
            {
                opt = new GameSettings { Introduced = true };
                WindowMode();
                audio.Music(false, opt);
                SaveOptions();
            },
            false, 48, 19);
        Return();
    }
    void NewGame()
    {
        rules = opt.Rules.Copy();
        Navigate("team");
    }
    void Screens()
    {
        switch (page)
        {
        case "menu":
            Panel(445, 37, 550, 179);
            Label("ЦВЕТЫ", 445, 37, 550, 76, 58, true);
            Label("◆    П Р О Т И В    ◆", 445, 106, 550, 34, 19);
            Label("ГРИБОВ", 445, 131, 550, 78, 58, true);
            string[] labels = { "Новая игра",   "Продолжить игру", "Загрузить игру", "Настройки",
                                "Правила игры", "Статистика",      "Об авторе",      "Выход" };
            Action[] menu = { NewGame,
                              () => LoadGame(store, "auto"),
                              () => Open("load"),
                              () => Open("settings"),
                              () => Open("rules"),
                              () => Open("stats"),
                              () => Open("about"),
                              Close };
            for (int i = 0; i < 8; i++)
                Btn(labels[i], 530, 244 + 65 * i, 380, menu[i], i == 0, 52, 23);
            break;
        case "welcome":
            Box("Добро пожаловать на поляну", 800);
            Sprite(0, 510, 163, 190);
            Sprite(5, 740, 163, 190);
            Label("Захватите флаг соперника.\nХотите потренироваться перед первой партией?", 340, 366, 760, 100, 24);
            Btn("Пройти обучение", 520, 510, 400,
                () =>
                {
                    opt.Introduced = true;
                    SaveOptions();
                    StartTutorial();
                },
                true);
            Btn("Перейти в меню", 520, 580, 400,
                () =>
                {
                    opt.Introduced = true;
                    SaveOptions();
                    Navigate("menu");
                });
            break;
        case "team":
            Box("Выберите королевство");
            for (int i = 0; i < 2; i++)
            {
                Team team = (Team)i;
                int x = 362 + 380 * i;
                Btn("", x, 176, 336, () => rules.Human = team, rules.Human == team, 347);
                Sprite(5 * i, x + 48, 199, 240);
                Label(GameEngine.Name(team), x, 445, 336, 57, 31, true);
            }
            Label("Цветы начинают партию", 330, 537, 780, 50, 21);
            Btn("Далее", 565, 608, 310, () => Navigate("config"), true);
            Return();
            break;
        case "config":
            Box("Новая партия   •   " + GameEngine.Name(rules.Human));
            RulesRows(rules, 401, 155, 638);
            Label(
                "Нажимайте на значения для смены параметров.\nНужно больше n соседей для превращения и больше m для захвата.",
                320, 521, 800, 72, 20);
            Btn("К расстановке", 565, 610, 310,
                () =>
                {
                    Attach(GameState.Start(PlacementService.Create(rules), rules));
                    if (rules.Mode == 2)
                        S.Field.Units.RemoveAll(u => u.Side == rules.Human);
                    Navigate("place");
                },
                true);
            Return();
            break;
        case "settings":
        case "filters":
        case "name":
            Settings();
            break;
        case "pause":
            using (var shade = new SolidBrush(Color.FromArgb(118, 0, 14, 9))) g.FillRectangle(shade, 0, 0, 1440, 810);
            Panel(465, 121, 510, 564);
            Label("Пауза", 465, 146, 510, 72, 39, true);
            string[] names = { "Продолжить",    "Сохранить игру", "Загрузить игру",
                               "Перезапустить", "Настройки",      "Главное меню" };
            Action[] acts = { Escape,
                              () => Open("save"),
                              () => Open("load"),
                              () => Navigate("restart"),
                              () => Open("settings"),
                              () => Navigate("menu") };
            for (int i = 0; i < 6; i++)
                Btn(names[i], 535, 237 + 70 * i, 370, acts[i], i == 0);
            break;
        case "restart":
            Panel(356, 247, 728, 315);
            Label("Вернуться к исходной расстановке?", 366, 281, 708, 75, 29, true);
            Btn("Заново", 416, 416, 288,
                () =>
                {
                    engine.Restart();
                    selected = null;
                    changed.Clear();
                    moved = -5;
                    Guard(() => store.Write("auto", S));
                    Navigate("game");
                });
            Btn("Отмена", 736, 416, 288, Escape, true);
            break;
        case "save":
        case "load":
        case "demos":
            Slots();
            break;
        case "rules":
            Box("Правила игры", 940);
            Label(
                "Выберите королевство и расставьте бойцов в своей зоне.\nЩёлкните по своему бойцу, затем по свободной клетке на один шаг\nвверх, вниз, вправо или влево. Затем ходит компьютер.\nФлаги неподвижны. Прыгать и занимать чужую клетку нельзя.",
                270, 143, 900, 144, 22);
            for (int j = 0; j < 2; j++)
            {
                int x = 393 + j * 410;
                Sprite(j == 0 ? 5 : 11, x + 60, 350, 66);
                for (int k = 0; k < 3; k++)
                    Sprite(k, x + k * 61, 290, 62);
            }
            Label("Больше n врагов рядом\nБоец меняет команду", 282, 432, 450, 72, 21, true);
            Label("Больше m врагов рядом\nФлаг захвачен", 710, 432, 450, 72, 21, true);
            Label(
                "Считаются все 8 соседей. При n = m = 2 достаточно трёх.\nСначала все превращения, затем проверка флагов. Два захвата — ничья.\nEsc открывает паузу. Сохраняйтесь в слот или загрузите автосохранение.",
                263, 511, 914, 105, 20);
            Btn("Обучение", 565, 623, 310, StartTutorial, true);
            Return();
            break;
        case "about":
            Box("Об авторе", 980);
            Sprite(0, 655, 141, 130);
            Label("Баркетов Родион Кириллович", 255, 277, 930, 54, 30, true);
            Label(
                "Северо-Кавказский федеральный университет\nИнститут перспективной инженерии\nДепартамент цифровых, робототехнических систем и электроники\n09.03.02 «Информационные системы и технологии»\nДисциплина «Объектно-ориентированное программирование»\n\nКурсовая работа «Разработка приложения „Игра «Цветы против грибов»“»\nРуководитель Николаев Е.И.\n2026 год",
                250, 337, 940, 316, 22);
            Return();
            break;
        case "stats":
            Statistics();
            break;
        case "result":
            bool draw = S.Outcome == Result.Draw;
            Box(draw ? "Ничья" : Won() ? "Победа!" : "Поражение");
            if (Won() && opt.Animation && opt.View.Effects)
                for (int i = 0; i < 66; i++)
                {
                    float px = 337 + (i * 137) % 761, py = 80 + (float)((now * 68 + i * 93) % 574);
                    if (px < 475 || px > 962)
                        g.FillEllipse(i % 2 == 0 ? Brushes.Gold : Brushes.LightGreen, px, py, 6, 9);
                }
            Sprite(draw ? 10 : S.Outcome == Result.Flowers ? 0 : 5, 626, 136, 188);
            Label(draw ? S.Reason : "Победители   •   " + GameEngine.Name((Team)((int)S.Outcome - 1)) + "\n" + S.Reason,
                  320, 333, 800, 78, 24, true);
            Label("Ходов   " + S.Turns + "      Время   " + Time(S.Seconds) + "      Превращений   " + S.Converted +
                      "\nЦветы   " + S.Field.Units.Count(u => u.Side == Team.Flowers) + "       Грибы   " +
                      S.Field.Units.Count(u => u.Side == Team.Mushrooms),
                  320, 426, 800, 100, 23);
            Btn("Новая партия", 565, 560, 310, NewGame, true);
            Btn("В меню", 565, 634, 310, () => Navigate("menu"));
            break;
        }
    }
    void StartTutorial()
    {
        var r = new GameRules { Size = 12, Count = 11 };
        Attach(GameState.Start(PlacementService.Create(r), r));
        tutorial = true;
        Navigate("game");
    }
    Dictionary<string, string> slots = new Dictionary<string, string>();
    void Slots()
    {
        bool saving = page == "save", demo = page == "demos";
        Box(saving ? "Сохранить партию" : demo ? "Примеры позиций" : "Загрузить партию", 1010);
        string[] titles = {
            "Цветок станет грибом", "Гриб станет цветком", "Захват флага", "Победа", "Поражение", "Ничья"
        };
        for (int i = saving ? 1 : 0; i < (demo ? 6 : 5); i++)
        {
            string key = demo ? "demo" + i : i == 0 ? "auto" : "slot" + i;
            string title = demo ? titles[i] : i == 0 ? "Автосохранение" : "Слот " + i;
            if (!slots.ContainsKey(key))
            {
                var src = demo ? examples : store;
                var game = src.Read<GameState>(key);
                slots[key] = game == null ? File.Exists(src.PathOf(key)) ? "Ошибка чтения" : "Пусто"
                             : demo       ? game.Log.LastOrDefault()
                                          : File.GetLastWriteTime(src.PathOf(key)).ToString("dd.MM.yy HH:mm") + "    " +
                                          GameEngine.Name(game.Rules.Human) + "    Ход " + game.Turns + "    " +
                                          levels[game.Rules.Level];
            }
            Btn(title + "      •      " + slots[key], 269, 150 + 85 * i, 902,
                () =>
                {
                    if (saving)
                        Guard(() =>
                              {
                                  store.Write(key, S);
                                  slots.Clear();
                                  Navigate(back);
                                  Notice("Партия сохранена");
                              });
                    else
                        LoadGame(demo ? examples : store, key);
                },
                false, 66, 21);
        }
        if (!demo && !saving)
            Btn("Демонстрационные позиции", 492, 593, 456, () => Navigate("demos"), true);
        Return();
    }
    void Statistics()
    {
        var a = history.Games;
        int n = a.Count, w = a.Count(t => t.Won()), d = a.Count(t => t.Outcome == Result.Draw),
            flowers = a.Count(t => t.Human == Team.Flowers);
        Box("Статистика");
        Label("Партий   " + n + "      Побед   " + w + "      Поражений   " + (n - w - d) + "      Ничьих   " + d +
                  "\nДоля побед   " + (n == 0 ? 0 : 100 * w / n) + " %      Среднее время   " +
                  Time(n == 0 ? 0 : a.Average(t => t.Seconds)) + "\nЗа цветы   " + flowers + "      За грибы   " +
                  (n - flowers) + "\nПревращений   " + a.Sum(t => t.Converted) + "      Захватов   " +
                  a.Sum(t => t.Captured),
              320, 135, 800, 159, 22);
        Label("Последние партии", 320, 315, 800, 57, 25, true);
        if (n == 0)
            Label("Завершите первую партию", 320, 412, 800, 60, 21);
        int row = 0;
        foreach (var t in a.AsEnumerable().Reverse().Take(5))
            Label(t.Date.ToString("dd.MM.yy  HH:mm") + "      " + GameEngine.Name(t.Human) + "      " +
                      (t.Won()                    ? "Победа"
                       : t.Outcome == Result.Draw ? "Ничья"
                                                  : "Поражение") +
                      "      " + Time(t.Seconds),
                  320, 375 + row++ * 40, 800, 39, 20);
        Btn("Экспорт CSV", 565, 610, 310,
            () => Guard(() =>
                        {
                            store.Export(history);
                            Notice("Файл в %AppData%\\FlowersVsMushrooms\\results.csv");
                        }),
            true);
        Return();
    }
}
}
