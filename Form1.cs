using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace FlappyBirdPBO;

public partial class Form1 : Form
{
    private readonly Timer _timer = new();
    private readonly Random _rand = new();
    private readonly ManajerSkor _manajerSkor = new();
    private readonly List<ObjekGame> _semuaObjek = new();
    private Burung _burung = null!;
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
    }

    private void SiapkanGame()
    {
        _semuaObjek.Clear();
        _burung = new Burung(100, 260);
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
        if (e.KeyCode != Keys.Space) return;

        if (_gameOver)
        {
            SiapkanGame();
        }
        else if (!_sudahMulai)
        {
            _sudahMulai = true;
            _burung.Lompat();
        }
        else
        {
            _burung.Lompat();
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
                if (!pipa.PipaAtas && !pipa.SudahDilewati && pipa.X + pipa.Lebar < _burung.X)
                {
                    pipa.SudahDilewati = true;
                    _manajerSkor.TambahSkor(1);
                }
            }
            else if (objek is Koin koin && !koin.SudahDiambil)
            {
                if (_burung.Area.IntersectsWith(koin.Area))
                {
                    koin.SudahDiambil = true;
                    _manajerSkor.TambahSkor(3);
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

        using var hudFont = new Font("Segoe UI", 12, FontStyle.Bold);
        string hud = $"Skor: {_manajerSkor.Skor}   |   High: {_manajerSkor.HighScore}   |   Level: {_manajerSkor.Level}";
        g.DrawString(hud, hudFont, new SolidBrush(Color.FromArgb(120, 0, 0, 0)), 16, 16);
        g.DrawString(hud, hudFont, Brushes.White, 14, 14);

        if (!_sudahMulai)
        {
            GambarPanelTengah(g, "FLAPPY BIRD PBO", "Tekan SPASI untuk mulai", Color.DarkSlateBlue);
        }
        else if (_gameOver)
        {
            GambarPanelTengah(g, "GAME OVER", $"Skor: {_manajerSkor.Skor}  |  High: {_manajerSkor.HighScore}\nTekan SPASI untuk ulang", Color.Firebrick);
        }
    }

    private void GambarPanelTengah(Graphics g, string judul, string subjudul, Color warnaJudul)
    {
        var panelRect = new RectangleF((ClientSize.Width - 310) / 2f, (ClientSize.Height - 130) / 2f - 20, 310, 120);
        using var bg = new SolidBrush(Color.FromArgb(225, 255, 255, 255));
        using var border = new Pen(Color.FromArgb(80, 0, 0, 0), 2);
        g.FillRectangle(bg, panelRect);
        g.DrawRectangle(border, panelRect.X, panelRect.Y, panelRect.Width, panelRect.Height);

        using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        using var fJudul = new Font("Segoe UI", 18, FontStyle.Bold);
        using var fSub = new Font("Segoe UI", 11, FontStyle.Regular);
        using var brushJudul = new SolidBrush(warnaJudul);

        g.DrawString(judul, fJudul, brushJudul, new RectangleF(panelRect.X, panelRect.Y + 14, panelRect.Width, 38), sf);
        g.DrawString(subjudul, fSub, Brushes.DimGray, new RectangleF(panelRect.X, panelRect.Y + 56, panelRect.Width, 50), sf);
    }
}