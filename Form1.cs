using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Media;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace FlappyBirdPBO;

public partial class Form1 : Form
{
    [DllImport("winmm.dll")]
    private static extern long mciSendString(string command, System.Text.StringBuilder? ret, int retLen, IntPtr cb);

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
    private const int TinggiTanah = 60;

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

        SiapkanGame();
        MulaiMusik();
    }

    private void MulaiMusik()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "sounds", "bgm.mp3");
        if (!File.Exists(path)) return;
        mciSendString("close bgm", null, 0, IntPtr.Zero);
        mciSendString($"open \"{path}\" type mpegvideo alias bgm", null, 0, IntPtr.Zero);
        mciSendString("play bgm repeat", null, 0, IntPtr.Zero);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        mciSendString("close bgm", null, 0, IntPtr.Zero);
        base.OnFormClosing(e);
    }

    private void PutarSuara(string namaFile)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "sounds", namaFile);
        if (!File.Exists(path)) return;
        try
        {
            using var player = new SoundPlayer(path);
            player.Play();
        }
        catch
        {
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
        }
        else if (!_sudahMulai)
        {
            _sudahMulai = true;
            _burung.Lompat();
            PutarSuara("jump.wav");
        }
        else
        {
            _burung.Lompat();
            PutarSuara("jump.wav");
        }
    }

    private void SpawnPipaDanKoin()
    {
        int celah = 160;
        int batasBawah = ClientSize.Height - TinggiTanah;
        int tinggiAtas = _rand.Next(70, batasBawah - celah - 70);
        int posisiX = ClientSize.Width + 20;

        _semuaObjek.Add(new Pipa(posisiX, 0, 66, tinggiAtas, true));
        _semuaObjek.Add(new Pipa(posisiX, tinggiAtas + celah, 66, batasBawah - tinggiAtas - celah, false));
        _semuaObjek.Add(new Koin(posisiX + 21, tinggiAtas + (celah / 2) - 12));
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
        if (_penghitungSpawn >= 85)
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
                    PutarSuara("score.wav");
                }
            }
            else if (objek is Koin koin && !koin.SudahDiambil)
            {
                if (_burung.Area.IntersectsWith(koin.Area))
                {
                    koin.SudahDiambil = true;
                    _manajerSkor.TambahSkor(3);
                    PutarSuara("coin.wav");
                }
            }
        }

        _semuaObjek.RemoveAll(o => o is not Burung && (o.X + o.Lebar < -30 || (o is Koin k && k.SudahDiambil)));
        Invalidate();
    }

    private void GameOver()
    {
        _gameOver = true;
        _timer.Stop();
        PutarSuara("gameover.wav");
        Invalidate();
    }

    private void GambarAwan(Graphics g, float x, float y, float scale)
    {
        using var awan = new SolidBrush(Color.FromArgb(220, 255, 255, 255));
        g.FillEllipse(awan, x, y, 50 * scale, 28 * scale);
        g.FillEllipse(awan, x + 22 * scale, y - 12 * scale, 48 * scale, 34 * scale);
        g.FillEllipse(awan, x + 46 * scale, y, 42 * scale, 26 * scale);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using var skyBrush = new LinearGradientBrush(
            ClientRectangle, Color.FromArgb(85, 185, 240), Color.FromArgb(200, 240, 255), LinearGradientMode.Vertical);
        g.FillRectangle(skyBrush, ClientRectangle);

        for (int i = -1; i <= 2; i++)
        {
            float baseX = _offsetAwan + i * ClientSize.Width;
            GambarAwan(g, baseX + 40, 90, 1.0f);
            GambarAwan(g, baseX + 260, 160, 0.85f);
            GambarAwan(g, baseX + 150, 250, 0.7f);
        }

        foreach (var objek in _semuaObjek)
        {
            objek.Gambar(g);
        }

        int tanahY = ClientSize.Height - TinggiTanah;
        using var grassBrush = new SolidBrush(Color.FromArgb(115, 195, 65));
        using var dirtBrush = new SolidBrush(Color.FromArgb(220, 200, 130));
        g.FillRectangle(dirtBrush, 0, tanahY, ClientSize.Width, TinggiTanah);
        g.FillRectangle(grassBrush, 0, tanahY, ClientSize.Width, 16);

        using var stripeBrush = new SolidBrush(Color.FromArgb(90, 165, 45));
        for (float x = _offsetTanah; x < ClientSize.Width + 40; x += 40)
        {
            g.FillPolygon(stripeBrush, new[]
            {
                new PointF(x, tanahY),
                new PointF(x + 18, tanahY),
                new PointF(x + 8, tanahY + 16),
                new PointF(x - 10, tanahY + 16)
            });
        }
        g.DrawLine(new Pen(Color.FromArgb(60, 90, 30), 2), 0, tanahY, ClientSize.Width, tanahY);

        using var hudFont = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        string hud = $"Skor: {_manajerSkor.Skor}  |  High: {_manajerSkor.HighScore}\nPipa: {_manajerSkor.PipaDilewati}  |  Lv: {_manajerSkor.Level}";
        g.DrawString(hud, hudFont, new SolidBrush(Color.FromArgb(120, 0, 0, 0)), 14, 14);
        g.DrawString(hud, hudFont, Brushes.White, 12, 12);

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

    private void GambarPanelTengah(Graphics g, string judul, string subjudul, Color warnaJudul)
    {
        var panelRect = new RectangleF((ClientSize.Width - 320) / 2f, (ClientSize.Height - 160) / 2f - 20, 320, 155);
        using var bg = new SolidBrush(Color.FromArgb(230, 255, 255, 255));
        using var border = new Pen(Color.FromArgb(80, 0, 0, 0), 2);
        g.FillRectangle(bg, panelRect);
        g.DrawRectangle(border, panelRect.X, panelRect.Y, panelRect.Width, panelRect.Height);

        using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        using var fJudul = new Font("Segoe UI", 18, FontStyle.Bold);
        using var fSub = new Font("Segoe UI", 11, FontStyle.Regular);
        using var brushJudul = new SolidBrush(warnaJudul);

        g.DrawString(judul, fJudul, brushJudul, new RectangleF(panelRect.X, panelRect.Y + 18, panelRect.Width, 38), sf);
        g.DrawString(subjudul, fSub, Brushes.DimGray, new RectangleF(panelRect.X, panelRect.Y + 72, panelRect.Width, 64), sf);
    }
}