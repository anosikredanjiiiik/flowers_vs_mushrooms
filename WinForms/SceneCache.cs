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
    // Повторное масштабирование фона нужно только при изменении размеров окна.
    Bitmap scenery, grass;
    int cachedSize;
    void Layer(ref Bitmap cache, Image source, int x, int y, int w, int h)
    {
        int width = Math.Max(1, (int)Math.Round(w * scale)), height = Math.Max(1, (int)Math.Round(h * scale));
        if (cache == null || cache.Width != width || cache.Height != height)
        {
            if (cache != null)
                cache.Dispose();
            cache = new Bitmap(width, height, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
            using (var target = Graphics.FromImage(cache))
            {
                target.InterpolationMode = InterpolationMode.HighQualityBicubic;
                target.DrawImage(source, 0, 0, width, height);
            }
        }
        var saved = g.Save();
        g.ResetTransform();
        g.DrawImageUnscaled(cache, (int)Math.Round(dx + x * scale), (int)Math.Round(dy + y * scale));
        g.Restore(saved);
    }
    void Meadow(int size)
    {
        if (cachedSize != size && grass != null)
        {
            grass.Dispose();
            grass = null;
        }
        cachedSize = size;
        Layer(ref grass, board.Terrain(size), 320, 90, 630, 630);
    }
}
}
