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
    // Проверка обработчиков формы с отдельным хранилищем в режиме --capture.
    void Press(int x, int y)
    {
        Refresh();
        OnMouseDown(new MouseEventArgs(MouseButtons.Left, 1, (int)(dx + x * scale), (int)(dy + y * scale), 0));
    }
    void VerifyFlow()
    {
        Navigate("menu");
        Press(700, 266);
        Press(900, 300);
        Press(710, 630);
        Press(700, 634);
        if (page != "place" || S.Rules.Human != Team.Mushrooms)
            throw new Exception("team");
        Press(1130, 330);
        if (S.Field.Units.Count != 15)
            throw new Exception("clear");
        Press(1150, 400);
        Press(1150, 525);
        Press(1150, 580);
        Press(1150, 660);
        if (page != "game" || S.Field.Units.Count != 30)
            throw new Exception("layout");
        Think();
        Escape();
        Application.DoEvents();
        if (!engine.Paused || S.Turns != 0)
            throw new Exception("pause");
        Press(700, 264);
        Think();
        var timeout = System.Diagnostics.Stopwatch.StartNew();
        while (busy && timeout.ElapsedMilliseconds < 5000)
        {
            Application.DoEvents();
            System.Threading.Thread.Sleep(5);
        }
        if (S.Turns != 1 || S.Turn != Team.Mushrooms)
            throw new Exception("computer");
        Press(555, 780);
        Press(685, 260);
        if (store.Read<GameState>("slot1").Turns != 1)
            throw new Exception("save");
        Press(345, 780);
        Press(520, 434);
        if (S.Turns != 0)
            throw new Exception("restart");
        Press(800, 780);
        Press(685, 260);
        if (S.Turns != 1)
            throw new Exception("load");
        Press(1040, 780);
        Press(915, 538);
        Press(487, 198);
        Press(670, 405);
        foreach (char ch in "Проверка")
            OnKeyPress(new KeyPressEventArgs(ch));
        Press(727, 500);
        Press(510, 198);
        Press(540, 583);
        if (opt.View.Coordinates)
            throw new Exception("filter");
        Press(815, 592);
        if (profiles.Items.Count != 0)
            throw new Exception("delete");
        File.WriteAllText(
            "docs/ui-test.txt",
            "OK: menu, mushrooms, setup, clear, fill, layout XML, cancel AI, pause, resume, AI response, slot, restart, load, filter name, apply, delete.");
    }
}
}
