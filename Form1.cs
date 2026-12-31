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
    }

    private void GambarAwan(Graphics g, float x, float y, float scale)
    {
        using var awan = new SolidBrush(Color.FromArgb(220, 255, 255, 255));
        g.FillEllipse(awan, x, y, 50 * scale, 28 * scale);
        g.FillEllipse(awan, x + 22 * scale, y - 12 * scale, 48 * scale, 34 * scale);
        g.FillEllipse(awan, x + 46 * scale, y, 42 * scale, 26 * scale);
    }

    private void GambarTanah(Graphics g)
    {
        int tanahY = ClientSize.Height - TinggiTanah;

        using var dirtBrush = new SolidBrush(Color.FromArgb(220, 200, 130));
        using var grassBrush = new SolidBrush(Color.FromArgb(115, 195, 65));
        using var stripeBrush = new SolidBrush(Color.FromArgb(90, 165, 45));
        using var borderPen = new Pen(Color.FromArgb(60, 90, 30), 2);

        g.FillRectangle(dirtBrush, 0, tanahY, ClientSize.Width, TinggiTanah);
        g.FillRectangle(grassBrush, 0, tanahY, ClientSize.Width, 16);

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

        g.DrawLine(borderPen, 0, tanahY, ClientSize.Width, tanahY);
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