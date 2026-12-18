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
public sealed class SpriteRenderer : IDisposable
{
    public Bitmap[] Images = new Bitmap[12];
    public Image Forest =
        Image.FromFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets/Backgrounds/Forest.png"));
    public SpriteRenderer()
    {
        for (int i = 0; i < 12; i++)
        {
            Bitmap b = Images[i] = new Bitmap(160, 160);
            using (Graphics g = Graphics.FromImage(b))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.ScaleTransform(1.6f, 1.6f);
                using (var shadow = new SolidBrush(Color.FromArgb(85, 10, 26, 12)))
                    g.FillEllipse(shadow, 7, 78, 86, 20);
                if (i >= 10)
                {
                    Banner(g, i == 10);
                    continue;
                }
                if (i < 5)
                    Flower(g, i);
                else
                    Cap(g, i - 5);
                int y = i < 5 ? 41 : 64;
                foreach (int x in new[] { 39, 61 })
                {
                    g.FillEllipse(Brushes.SaddleBrown, x - 4, y - 6, 9, 13);
                    g.FillEllipse(Brushes.White, x - 2, y - 5, 4, 5);
                    g.FillEllipse(Brushes.Salmon, x + (x < 50 ? -10 : 3), y + 5, 9, 5);
                }
                using (var p = new Pen(Color.FromArgb(80, 34, 19), 2.6f)) g.DrawArc(p, 44, y + 2, 12, 10, 10, 160);
            }
        }
    }
    static void Oval(Graphics g, int x, int y, int w, int h, Color a, Color b)
    {
        using (var fill = new LinearGradientBrush(new Rectangle(x - 1, y - 1, w + 2, h + 2), a, b, 78)) using (
            var pen = new Pen(Color.FromArgb(77, 44, 21), 2.4f))
        {
            g.FillEllipse(fill, x, y, w, h);
            g.DrawEllipse(pen, x, y, w, h);
        }
    }
    static void Flower(Graphics g, int style)
    {
        Color c = new[] { Color.Gold, Color.Ivory, Color.LightSkyBlue, Color.LightPink, Color.Plum }[style];
        foreach (int sign in new[] { -1, 1 })
        {
            var state = g.Save();
            g.TranslateTransform(50, 91);
            g.RotateTransform(sign * 57);
            Oval(g, -11, -47, 22, 49, Color.GreenYellow, Color.SeaGreen);
            g.DrawLine(Pens.DarkGreen, 0, -38, 0, 0);
            g.Restore(state);
        }
        var t = g.Save();
        g.TranslateTransform(50, 42);
        for (int j = 0; j < 12; j++)
        {
            g.RotateTransform(30);
            Oval(g, -11, -40, 22, 34, c, style == 0 ? Color.DarkOrange : Color.RosyBrown);
        }
        g.Restore(t);
        Oval(g, 24, 17, 52, 52, Color.LemonChiffon, Color.Orange);
    }
    static void Cap(Graphics g, int style)
    {
        Color c = new[] { Color.Crimson, Color.Chocolate, Color.BlueViolet, Color.Teal, Color.OrangeRed }[style];
        Oval(g, 20, 33, 60, 58, Color.BurlyWood, Color.Cornsilk);
        using (var path = new GraphicsPath())
        {
            path.AddBezier(4, 44, 8, -9, 89, -10, 96, 44);
            path.AddBezier(96, 44, 97, 62, 3, 62, 4, 44);
            using (var fill = new LinearGradientBrush(new Rectangle(0, 0, 100, 60), ControlPaint.Light(c),
                                                      ControlPaint.Dark(c),
                                                      76)) using (var pen = new Pen(Color.FromArgb(78, 31, 16), 3))
            {
                g.FillPath(fill, path);
                g.DrawPath(pen, path);
            }
        }
        g.FillEllipse(Brushes.Cornsilk, 20, 23, 17, 13);
        g.FillEllipse(Brushes.White, 45, 10, 19, 12);
        g.FillEllipse(Brushes.AntiqueWhite, 64, 30, 20, 15);
        g.FillEllipse(Brushes.Cornsilk, 38, 39, 11, 9);
    }
    static void Banner(Graphics g, bool flower)
    {
        Oval(g, 12, 75, 72, 17, Color.Goldenrod, Color.SaddleBrown);
        using (var p = new Pen(Color.SaddleBrown, 8)) g.DrawLine(p, 26, 12, 26, 81);
        g.DrawLine(Pens.Gold, 24, 12, 24, 81);
        Point[] cloth = { new Point(27, 12), new Point(93, 20), new Point(79, 37), new Point(94, 59),
                          new Point(27, 52) };
        g.FillPolygon(flower ? Brushes.Gold : Brushes.Crimson, cloth);
        using (var p = new Pen(Color.FromArgb(75, 35, 17), 3)) g.DrawPolygon(p, cloth);
        Oval(g, 18, 3, 16, 16, Color.White, Color.Gold);
        if (flower)
        {
            for (int i = 0; i < 8; i++)
                g.FillEllipse(Brushes.White, 51 + (int)(9 * Math.Cos(i * .785)), 30 + (int)(9 * Math.Sin(i * .785)), 10,
                              10);
            g.FillEllipse(Brushes.OrangeRed, 50, 29, 12, 12);
        }
        else
        {
            g.FillPie(Brushes.White, 41, 23, 30, 25, 180, 180);
            g.FillEllipse(Brushes.White, 50, 30, 12, 16);
        }
    }
    public void Dispose()
    {
        Forest.Dispose();
        foreach (var b in Images)
            b.Dispose();
    }
}
public class BoardRenderer : IDisposable
{
    public const int X = 320, Y = 90, Width = 630;
    Bitmap ground;
    int size;
    public Position Cell(int x, int y)
    {
        return new Position((int)Math.Floor((x - X) * size / 630.0), (int)Math.Floor((y - Y) * size / 630.0));
    }
    public Bitmap Terrain(int n)
    {
        if (size == n)
            return ground;
        if (ground != null)
            ground.Dispose();
        size = n;
        ground = new Bitmap(1260, 1260);
        using (Graphics g = Graphics.FromImage(ground))
        {
            Random rand = new Random(31);
            var colors = new[] { 0x88af50, 0x93b958, 0x8db353, 0x99bc5d };
            float d = 1260f / n;
            using (var edge = new Pen(Color.FromArgb(110, 47, 83, 37), 2)) using (
                var blade = new Pen(Color.FromArgb(65, 49, 112, 23),
                                    2)) using (var light = new Pen(Color.FromArgb(80, 255, 255, 160), 2))
            {
                for (int i = 0; i < n; i++)
                    for (int j = 0; j < n; j++)
                    {
                        float x = i * d, y = j * d;
                        using (var b = new SolidBrush(Color.FromArgb(colors[2 * ((i + j) % 2) + rand.Next(2)] |
                                                                     unchecked((int)0xff000000))))
                            g.FillRectangle(b, x, y, d + 1, d + 1);
                        for (int t = 0; t < 45; t++)
                        {
                            float a = x + rand.Next((int)d), h = y + rand.Next((int)d);
                            g.DrawLine(t % 2 == 0 ? blade : light, a, h, a + rand.Next(-3, 4), h - rand.Next(2, 7));
                        }
                        g.DrawRectangle(edge, x, y, d, d);
                    }
            }
        }
        return ground;
    }
    public void Dispose()
    {
        if (ground != null)
            ground.Dispose();
    }
}
}
