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
public class AudioManager : IDisposable
{
    [System.Runtime.InteropServices.DllImport("winmm.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
    static extern int mciSendString(string command, IntPtr output, int count, IntPtr handle);
    static void Send(string command)
    {
        mciSendString(command, IntPtr.Zero, 0, IntPtr.Zero);
    }
    void Start(string alias, string key, int volume, bool loop)
    {
        Send("close " + alias);
        string file =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets/Audio", loop ? "Music" : "SFX", key + ".wav");
        Send("open \"" + file + "\" type mpegvideo alias " + alias);
        Send("setaudio " + alias + " volume to " + volume * 10);
        Send("play " + alias + (loop ? " repeat" : ""));
    }
    public void Music(bool game, GameSettings options)
    {
        Send("close background");
        if (options.Music)
            Start("background", game ? "play" : "menu", options.MusicVolume, true);
    }
    public void Play(string key, GameSettings options)
    {
        if (options.Sound)
            Start("effect", key, options.SoundVolume, false);
    }
    public void Dispose()
    {
        Send("close background");
        Send("close effect");
    }
}
}
