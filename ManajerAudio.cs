using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace FlappyBirdPBO;

public class ManajerAudio : IDisposable
{
    [DllImport("winmm.dll")]
    private static extern long mciSendString(string command, StringBuilder? ret, int retLen, IntPtr cb);

    private readonly int[] _levelVolume = { 100, 75, 50, 25, 0 };
    private int _idxVolBgm;
    private int _idxVolSfx;

    public int VolumeBgm => _levelVolume[_idxVolBgm];
    public int VolumeSfx => _levelVolume[_idxVolSfx];

    public ManajerAudio()
    {
        string folder = Path.Combine(AppContext.BaseDirectory, "sounds");
        BukaAudio("bgm", Path.Combine(folder, "bgm.mp3"));
        BukaAudio("jump", Path.Combine(folder, "jump.wav"));
        BukaAudio("score", Path.Combine(folder, "score.wav"));
        BukaAudio("coin", Path.Combine(folder, "coin.wav"));
        BukaAudio("gameover", Path.Combine(folder, "gameover.wav"));

        TerapkanVolumeBgm();
        TerapkanVolumeSfx();
    }

    private void BukaAudio(string alias, string path)
    {
        if (!File.Exists(path)) return;
        mciSendString($"close {alias}", null, 0, IntPtr.Zero);
        mciSendString($"open \"{path}\" type mpegvideo alias {alias}", null, 0, IntPtr.Zero);
    }

    private void TerapkanVolumeBgm()
    {
        mciSendString($"setaudio bgm volume to {VolumeBgm * 10}", null, 0, IntPtr.Zero);
    }

    private void TerapkanVolumeSfx()
    {
        int mciVol = VolumeSfx * 10;
        string[] sfxAliases = { "jump", "score", "coin", "gameover" };
        foreach (var alias in sfxAliases)
        {
            mciSendString($"setaudio {alias} volume to {mciVol}", null, 0, IntPtr.Zero);
        }
    }

    public void GantiVolumeBgm()
    {
        _idxVolBgm = (_idxVolBgm + 1) % _levelVolume.Length;
        TerapkanVolumeBgm();
    }

    public void GantiVolumeSfx()
    {
        _idxVolSfx = (_idxVolSfx + 1) % _levelVolume.Length;
        TerapkanVolumeSfx();
        PutarSuara("coin");
    }

    public void MulaiMusik()
    {
        mciSendString("play bgm from 0 repeat", null, 0, IntPtr.Zero);
        TerapkanVolumeBgm();
    }

    public void HentikanMusik()
    {
        mciSendString("stop bgm", null, 0, IntPtr.Zero);
    }

    public void PutarSuara(string alias)
    {
        if (VolumeSfx == 0) return;
        mciSendString($"play {alias} from 0", null, 0, IntPtr.Zero);
    }

    public void Dispose()
    {
        string[] aliases = { "bgm", "jump", "score", "coin", "gameover" };
        foreach (var alias in aliases)
        {
            mciSendString($"close {alias}", null, 0, IntPtr.Zero);
        }
    }
}