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
    void Shot(string name)
    {
        Refresh();
        using (var bmp = new Bitmap(Width, Height))
        {
            DrawToBitmap(bmp, new Rectangle(0, 0, Width, Height));
            bmp.Save(Path.Combine("docs/screenshots", name + ".png"), System.Drawing.Imaging.ImageFormat.Png);
        }
    }
    void CaptureAll()
    {
        try
        {
            opt.Sound = opt.Music = false;
            Shot("01-main-menu");
            NewGame();
            Shot("02-team-selection");
            Navigate("config");
            Shot("03-game-configuration");
            Attach(GameState.Start(PlacementService.Create(rules), rules));
            Navigate("place");
            Shot("05-auto-placement");
            S.Rules.Mode = 2;
            ClickCell(S.Field.Units[0].At);
            ClickCell(new Position(0, 1));
            Shot("04-manual-placement");
            Attach(GameState.Start(S.Field, S.Rules));
            Navigate("game");
            Shot("06-game-start");
            ClickCell(S.Field.Units[1].At);
            Shot("07-available-moves");
            Shot("26-full-gameplay");
            var log = new List<string>();
            var initial = ClientSize;
            foreach (Size target in new[] { new Size(1366, 768), new Size(1920, 1080), new Size(2560, 1440) })
            {
                ClientSize = target;
                Refresh();
                int cells = 0;
                for (int y = 0; y < 15; y++)
                    for (int x = 0; x < 15; x++)
                    {
                        var mousePoint =
                            Virtual(new Point((int)(dx + (341 + 42 * x) * scale), (int)(dy + (111 + 42 * y) * scale)));
                        if (board.Cell(mousePoint.X, mousePoint.Y).Equals(new Position(x, y)))
                            cells++;
                    }
                if (cells != 225)
                    throw new Exception("Mouse mapping");
                log.Add(ClientSize + "   " + cells + " / 225");
            }
            ClientSize = initial;
            Refresh();
            var proc = System.Diagnostics.Process.GetCurrentProcess();
            var cpu = proc.TotalProcessorTime;
            var watch = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; i < 60; i++)
                Refresh();
            proc.Refresh();
            log.Add("60 Refresh(), ms = " + watch.ElapsedMilliseconds +
                    "; CPU ms = " + (proc.TotalProcessorTime - cpu).TotalMilliseconds +
                    "; WorkingSet bytes = " + proc.WorkingSet64 + "; logical CPUs = " + Environment.ProcessorCount);
            File.WriteAllLines("docs/render-test.txt", log);
            Navigate("pause");
            Shot("11-pause");
            Open("settings");
            Shot("12-settings");
            Navigate("filters");
            Shot("24-display-filters");
            store.Write("slot1", S);
            Navigate("save");
            Shot("13-save-game");
            Navigate("load");
            Shot("14-load-game");
            for (int k = 1; k <= 4; k++)
            {
                if (k == 3)
                    continue;
                LoadGame(examples, "demo" + k);
                var move = S.Field.Moves(S.Turn).First(m => m.Id == 0 && m.To.Y == m.From.Y + 1);
                engine.Play(move, engine.Revision);
                now += .53;
                if (k == 1)
                {
                    Shot("08-unit-conversion");
                    now += .5;
                    Shot("09-ai-turn");
                }
                else
                {
                    if (k == 2)
                        Shot("10-flag-capture");
                    Navigate("result");
                    Shot(k == 2 ? "15-victory" : "16-defeat");
                }
            }
            Navigate("stats");
            Shot("17-statistics");
            Navigate("rules");
            Shot("18-game-rules");
            Navigate("about");
            Shot("19-about");
            StartTutorial();
            Shot("25-tutorial");
            VerifyFlow();
        }
        catch (Exception ex)
        {
            File.WriteAllText("capture-error.log", ex.ToString());
        }
        Close();
    }
}
}
