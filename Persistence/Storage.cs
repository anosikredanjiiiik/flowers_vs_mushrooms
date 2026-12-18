using System;
using System.Linq;
using System.Collections.Generic;
using FlowersVsMushrooms.Core;
using System.IO;
using System.Xml.Serialization;
using System.Text;
namespace FlowersVsMushrooms.Persistence
{
public class DisplayFilter
{
    public string Name = "Основной";
    public bool Coordinates = true, Moves = true, Last = true, Danger = true, Area = true, Effects = true;
}
public class GameSettings
{
    public GameRules Rules = new GameRules();
    public DisplayFilter View = new DisplayFilter();
    public bool Full, Music = true, Sound = true, Animation = true, Introduced;
    public int MusicVolume = 30, SoundVolume = 60;
    public bool Valid()
    {
        return Rules != null && Rules.Valid() && View != null && MusicVolume >= 0 && MusicVolume <= 100 &&
               SoundVolume >= 0 && SoundVolume <= 100;
    }
}
public class Record
{
    public DateTime Date;
    public Team Human;
    public Result Outcome;
    public int Converted, Captured, Turns;
    public double Seconds;
    public bool Won()
    {
        return (int)Human + 1 == (int)Outcome;
    }
}
public class History
{
    public List<Record> Games = new List<Record>();
    public void Add(GameState s)
    {
        if (s.Outcome != Result.Playing)
            Games.Add(new Record { Date = DateTime.Now, Human = s.Rules.Human, Outcome = s.Outcome,
                                   Converted = s.Converted, Captured = s.Captured, Turns = s.Turns,
                                   Seconds = s.Seconds });
    }
    public string Csv()
    {
        return "Дата;Команда;Результат;Ходы;Секунды;Превращения;Флаги" + Environment.NewLine +
               string.Join(Environment.NewLine,
                           Games.Select(r => string.Join(";", r.Date, GameEngine.Name(r.Human),
                                                         r.Outcome == Result.Draw ? "Ничья"
                                                         : r.Won()                ? "Победа"
                                                                                  : "Поражение",
                                                         r.Turns, (int)r.Seconds, r.Converted, r.Captured)));
    }
}
public class Profiles
{
    public List<DisplayFilter> Items = new List<DisplayFilter>();
}
public class Storage
{
    public readonly string Root;
    public Storage(string root)
    {
        Root = root;
    }
    public string PathOf(string key)
    {
        return Path.Combine(Root, key + ".xml");
    }
    public T Read<T>(string key)
        where T : class
    {
        try
        {
            string path = PathOf(key);
            if (!File.Exists(path) || new FileInfo(path).Length > 16000000)
                return null;
            using (var file = File.OpenRead(path))
            {
                var value = (T) new XmlSerializer(typeof(T)).Deserialize(file);
                var game = value as GameState;
                if (game != null && !game.Valid())
                    return null;
                var settings = value as GameSettings;
                if (settings != null && !settings.Valid())
                    return null;
                return value;
            }
        }
        catch (Exception)
        {
            return null;
        }
    }
    public void Write<T>(string key, T value)
    {
        Directory.CreateDirectory(Root);
        string path = PathOf(key), tmp = path + ".tmp";
        using (var file = File.Create(tmp)) new XmlSerializer(typeof(T)).Serialize(file, value);
        // Замена только после успешной записи всего документа.
        if (File.Exists(path))
            File.Replace(tmp, path, null);
        else
            File.Move(tmp, path);
    }
    public void Export(History history)
    {
        Directory.CreateDirectory(Root);
        File.WriteAllText(Path.Combine(Root, "results.csv"), history.Csv(), Encoding.UTF8);
    }
}
}
