using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace FlappyBirdPBO;

public partial class Form1 : Form
{
    private const int TinggiTanah = 60;
    private const int CelahPipa = 160;
    private const int IntervalSpawn = 85;
    private const int LebarPipa = 66;
    private const int UkuranKoin = 24;

    [DllImport("winmm.dll")]
    private static extern long mciSendString(string command, StringBuilder? ret, int retLen, IntPtr cb);

    private readonly Timer _timer = new();
    private readonly Random _rand = new();
    private readonly ManajerSkor _manajerSkor = new();
    private readonly List<ObjekGame> _semuaObjek = new();

    private Burung _burung = null!;
    private int _skinTerpilih;
    private bool _sudahMulai;
    private bool _gameOver;
    private int _penghitungSpawn;
    private float _offsetTanah;
    private float _offsetAwan;

    public Form1()
    {
        Text = "Flappy Bird PBO - Remidi";
        Size = new Size(500, 650);
        DoubleBuffered = true;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        _timer.Interval = 20;
        _timer.Tick += UpdateGame;
        KeyDown += OnKeyDown;

        SiapkanAudio();
        SiapkanGame();
    }

    private void SiapkanAudio()
    {
        string folder = Path.Combine(AppContext.BaseDirectory, "sounds");
        BukaAudio("bgm", Path.Combine(folder, "bgm.mp3"));
        BukaAudio("jump", Path.Combine(folder, "jump.wav"));
        BukaAudio("score", Path.Combine(folder, "score.wav"));
        BukaAudio("coin", Path.Combine(folder, "coin.wav"));
        BukaAudio("gameover", Path.Combine(folder, "gameover.wav"));
    }

    private void BukaAudio(string alias, string path)
    {
        if (!File.Exists(path)) return;
        mciSendString($"close {alias}", null, 0, IntPtr.Zero);
        mciSendString($"open \"{path}\" type mpegvideo alias {alias}", null, 0, IntPtr.Zero);
    }

    private void MulaiMusik()
    {
        mciSendString("play bgm from 0 repeat", null, 0, IntPtr.Zero);
    }

    private void HentikanMusik()
    {
        mciSendString("stop bgm", null, 0, IntPtr.Zero);
    }

    private void PutarSuara(string alias)
    {
        mciSendString($"play {alias} from 0", null, 0, IntPtr.Zero);
    }

    private void TutupSemuaAudio()
    {
        string[] aliases = { "bgm", "jump", "score", "coin", "gameover" };
        foreach (var alias in aliases)
        {
            mciSendString($"close {alias}", null, 0, IntPtr.Zero);
        }
    }

    private void SiapkanGame()
    {
        _semuaObjek.Clear();
        _burung = new Burung(100, 260, _skinTerpilih);
        _semuaObjek.Add(_burung);

        _manajerSkor.ResetSkor();
        _penghitungSpawn = 40;
        _sudahMulai = false;
        _gameOver = false;

        _timer.Start();
        Invalidate();
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (!_sudahMulai && !_gameOver)
        {
            if (e.KeyCode == Keys.Right)
            {
                _burung.GantiSkin(1);
                _skinTerpilih = _burung.IndeksSkin;
                Invalidate();
                return;
            }

            if (e.KeyCode == Keys.Left)
            {
                _burung.GantiSkin(-1);
                _skinTerpilih = _burung.IndeksSkin;
                Invalidate();
                return;
            }
        }

        if (e.KeyCode != Keys.Space) return;

        if (_gameOver)
        {
            SiapkanGame();
            return;
        }

        if (!_sudahMulai)
        {
            _sudahMulai = true;
            MulaiMusik();
        }

        _burung.Lompat();
        PutarSuara("jump");
    }

    private void SpawnPipaDanKoin()
    {
        int batasBawah = ClientSize.Height - TinggiTanah;
        int tinggiAtas = _rand.Next(70, batasBawah - CelahPipa - 70);
        int posisiX = ClientSize.Width + 20;

        _semuaObjek.Add(new Pipa(posisiX, 0, LebarPipa, tinggiAtas, true));
        _semuaObjek.Add(new Pipa(posisiX, tinggiAtas + CelahPipa, LebarPipa, batasBawah - tinggiAtas - CelahPipa, false));

        if (_rand.NextDouble() < 0.4)
        {
            _semuaObjek.Add(new Koin(posisiX + (LebarPipa - UkuranKoin) / 2, tinggiAtas + (CelahPipa - UkuranKoin) / 2));
        }
    }

    private void UpdateGame(object? sender, EventArgs e)
    {
        if (!_sudahMulai)
        {
            _offsetAwan = (_offsetAwan - 0.5f) % ClientSize.Width;
            Invalidate();
            return;
        }

        if (_gameOver) return;

        float kecepatan = _manajerSkor.KecepatanGame;
        _offsetTanah = (_offsetTanah - kecepatan) % 40;
        _offsetAwan = (_offsetAwan - kecepatan * 0.25f) % ClientSize.Width;

        _penghitungSpawn++;
        if (_penghitungSpawn >= IntervalSpawn)
        {
            SpawnPipaDanKoin();
            _penghitungSpawn = 0;
        }

        foreach (var objek in _semuaObjek)
        {
            objek.Bergerak(kecepatan);
        }

        if (_burung.Y + _burung.Tinggi >= ClientSize.Height - TinggiTanah)
        {
            GameOver();
            return;
        }

        CekTabrakanDanSkor();
        _semuaObjek.RemoveAll(o => o is not Burung && (o.X + o.Lebar < -30 || (o is Koin k && k.SudahDiambil)));
        Invalidate();
    }

    private void CekTabrakanDanSkor()
    {
        foreach (var objek in _semuaObjek)
        {
            if (objek is Pipa pipa)
            {
                if (_burung.Area.IntersectsWith(pipa.Area))
                {
                    GameOver();
                    return;
                }

                if (!pipa.PipaAtas && !pipa.SudahDilewati &&
                    pipa.X + (pipa.Lebar / 2f) < _burung.X + (_burung.Lebar / 2f))
                {
                    pipa.SudahDilewati = true;
                    _manajerSkor.CatatPipaDilewati();
                    PutarSuara("score");
                }
            }
            else if (objek is Koin koin && !koin.SudahDiambil)
            {
                if (_burung.Area.IntersectsWith(koin.Area))
                {
                    koin.SudahDiambil = true;
                    _manajerSkor.TambahSkor(3);
                    PutarSuara("coin");
                }
            }
        }
    }

    private void GameOver()
    {
        _gameOver = true;
        _timer.Stop();
        PutarSuara("gameover");
        HentikanMusik();
        Invalidate();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        TutupSemuaAudio();
        base.OnFormClosing(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        GambarLangitDanAwan(g);

        foreach (var objek in _semuaObjek)
        {
            objek.Gambar(g);
        }

        GambarTanah(g);
        GambarHud(g);

        if (!_sudahMulai)
        {
            GambarPanelTengah(
                g,
                "FLAPPY BIRD PBO",
                $"Skin: < {_burung.NamaSkin} >\nTekan SPASI untuk mulai",
                Color.DarkSlateBlue);
        }
        else if (_gameOver)
        {
            GambarPanelTengah(
                g,
                "GAME OVER",
                $"Skor: {_manajerSkor.Skor}  |  High: {_manajerSkor.HighScore}\nTekan SPASI untuk ulang",
                Color.Firebrick);
        }
    }

    private void GambarLangitDanAwan(Graphics g)
    {
        using var skyBrush = new LinearGradientBrush(
            ClientRectangle,
            Color.FromArgb(85, 185, 240),
            Color.FromArgb(200, 240, 255),
            LinearGradientMode.Vertical);

        g.FillRectangle(skyBrush, ClientRectangle);

        for (int i = -1; i <= 2; i++)
        {
            float baseX = _offsetAwan + i * ClientSize.Width;
            GambarAwan(g, baseX + 40, 90, 1.0f);
            GambarAwan(g, baseX + 260, 160, 0.85f);
            GambarAwan(g, baseX + 150, 250, 0.7f);
        }

        int tanahY = ClientSize.Height - TinggiTanah;
        GambarBukit(g, tanahY, _offsetAwan * 0.9f, 220, 62, Color.FromArgb(148, 212, 162), Color.FromArgb(118, 190, 134));
        GambarBukit(g, tanahY, _offsetAwan * 1.6f + 110, 170, 42, Color.FromArgb(116, 196, 120), Color.FromArgb(86, 166, 90));
    }

    private void GambarBukit(Graphics g, int tanahY, float offset, float periode, float tinggiBukit, Color warnaAtas, Color warnaBawah)
    {
        using var path = new GraphicsPath();
        float startX = (offset % periode) - periode;

        path.AddLine(startX, tanahY, startX, tanahY - tinggiBukit * 0.35f);

        for (float x = startX; x < ClientSize.Width + periode * 2; x += periode)
        {
            path.AddBezier(
                x, tanahY - tinggiBukit * 0.35f,
                x + periode * 0.3f, tanahY - tinggiBukit * 1.25f,
                x + periode * 0.7f, tanahY - tinggiBukit * 0.05f,
                x + periode, tanahY - tinggiBukit * 0.35f);
        }

        path.AddLine(ClientSize.Width + periode * 2, tanahY, startX, tanahY);
        path.CloseFigure();

        using var brush = new LinearGradientBrush(
            new RectangleF(0, tanahY - tinggiBukit * 1.3f, ClientSize.Width, tinggiBukit * 1.3f),
            warnaAtas,
            warnaBawah,
            LinearGradientMode.Vertical);

        g.FillPath(brush, path);
    }

    private void GambarAwan(Graphics g, float x, float y, float scale)
    {
        using var shadowBrush = new SolidBrush(Color.FromArgb(45, 70, 130, 175));
        using var cloudBrush = new SolidBrush(Color.FromArgb(242, 255, 255, 255));
        using var highlightBrush = new SolidBrush(Color.FromArgb(180, 255, 255, 255));

        float w = 104 * scale;
        float h = 24 * scale;

        g.FillEllipse(shadowBrush, x + 2 * scale, y + 6 * scale, w, h);
        g.FillEllipse(cloudBrush, x, y, 42 * scale, 26 * scale);
        g.FillEllipse(cloudBrush, x + 20 * scale, y - 16 * scale, 48 * scale, 38 * scale);
        g.FillEllipse(cloudBrush, x + 48 * scale, y - 10 * scale, 40 * scale, 32 * scale);
        g.FillEllipse(cloudBrush, x + 64 * scale, y + 2 * scale, 38 * scale, 22 * scale);
        g.FillRectangle(cloudBrush, x + 16 * scale, y + 8 * scale, 68 * scale, 18 * scale);

        g.FillEllipse(highlightBrush, x + 28 * scale, y - 12 * scale, 28 * scale, 16 * scale);
    }

    private void GambarTanah(Graphics g)
    {
        int tanahY = ClientSize.Height - TinggiTanah;

        using var dirtBrush = new LinearGradientBrush(
            new Rectangle(0, tanahY + 14, ClientSize.Width, TinggiTanah - 14),
            Color.FromArgb(222, 198, 128),
            Color.FromArgb(198, 168, 98),
            LinearGradientMode.Vertical);

        using var grassBrush = new LinearGradientBrush(
            new Rectangle(0, tanahY, ClientSize.Width, 15),
            Color.FromArgb(128, 215, 72),
            Color.FromArgb(84, 172, 46),
            LinearGradientMode.Vertical);

        using var darkLinePen = new Pen(Color.FromArgb(52, 92, 28), 2);
        using var highlightPen = new Pen(Color.FromArgb(170, 255, 255, 255), 1.5f);

        g.FillRectangle(dirtBrush, 0, tanahY + 14, ClientSize.Width, TinggiTanah - 14);
        g.FillRectangle(grassBrush, 0, tanahY, ClientSize.Width, 15);

        using var tuftBrush = new SolidBrush(Color.FromArgb(108, 198, 58));
        for (float x = _offsetTanah; x < ClientSize.Width + 40; x += 40)
        {
            g.FillEllipse(tuftBrush, x, tanahY + 10, 24, 9);
        }

        g.DrawLine(highlightPen, 0, tanahY + 2, ClientSize.Width, tanahY + 2);
        g.DrawLine(darkLinePen, 0, tanahY, ClientSize.Width, tanahY);
        g.DrawLine(darkLinePen, 0, tanahY + 15, ClientSize.Width, tanahY + 15);
    }

    private void GambarHud(Graphics g)
    {
        using var hudFont = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        using var shadowBrush = new SolidBrush(Color.FromArgb(120, 0, 0, 0));

        string hud = $"Skor: {_manajerSkor.Skor}  |  High: {_manajerSkor.HighScore}\nPipa: {_manajerSkor.PipaDilewati}  |  Lv: {_manajerSkor.Level}";
        g.DrawString(hud, hudFont, shadowBrush, 14, 14);
        g.DrawString(hud, hudFont, Brushes.White, 12, 12);
    }

    private void GambarPanelTengah(Graphics g, string judul, string subjudul, Color warnaJudul)
    {
        var panelRect = new RectangleF(
            (ClientSize.Width - 320) / 2f,
            (ClientSize.Height - 160) / 2f - 20,
            320,
            155);

        using var bg = new SolidBrush(Color.FromArgb(230, 255, 255, 255));
        using var border = new Pen(Color.FromArgb(80, 0, 0, 0), 2);
        using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        using var fJudul = new Font("Segoe UI", 18, FontStyle.Bold);
        using var fSub = new Font("Segoe UI", 11, FontStyle.Regular);
        using var brushJudul = new SolidBrush(warnaJudul);

        g.FillRectangle(bg, panelRect);
        g.DrawRectangle(border, panelRect.X, panelRect.Y, panelRect.Width, panelRect.Height);

        g.DrawString(judul, fJudul, brushJudul, new RectangleF(panelRect.X, panelRect.Y + 18, panelRect.Width, 38), sf);
        g.DrawString(subjudul, fSub, Brushes.DimGray, new RectangleF(panelRect.X, panelRect.Y + 72, panelRect.Width, 64), sf);
    }
}