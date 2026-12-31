using System;
using System.Collections.Generic;
using System.Drawing;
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
    private bool _gameOver;
    private int _penghitungSpawn;

    public Form1()
    {
        Text = "Flappy Bird PBO - Remidi";
        Size = new Size(500, 620);
        DoubleBuffered = true;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Color.SkyBlue;

        _timer.Interval = 20;
        _timer.Tick += UpdateGame;
        KeyDown += OnKeyDown;

        MulaiUlang();
    }

    private void MulaiUlang()
    {
        _semuaObjek.Clear();
        _burung = new Burung(100, 250);
        _semuaObjek.Add(_burung);
        _manajerSkor.ResetSkor();
        _penghitungSpawn = 0;
        _gameOver = false;
        _timer.Start();
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Space)
        {
            if (_gameOver)
                MulaiUlang();
            else
                _burung.Lompat();
        }
    }

    private void SpawnPipaDanKoin()
    {
        int celah = 160;
        int tinggiAtas = _rand.Next(80, 300);
        int posisiX = ClientSize.Width + 20;

        _semuaObjek.Add(new Pipa(posisiX, 0, 65, tinggiAtas, true));
        _semuaObjek.Add(new Pipa(posisiX, tinggiAtas + celah, 65, ClientSize.Height - tinggiAtas - celah, false));
        _semuaObjek.Add(new Koin(posisiX + 21, tinggiAtas + (celah / 2) - 11));
    }

    private void UpdateGame(object? sender, EventArgs e)
    {
        _penghitungSpawn++;
        if (_penghitungSpawn >= 85)
        {
            SpawnPipaDanKoin();
            _penghitungSpawn = 0;
        }

        float kecepatan = _manajerSkor.KecepatanGame;

        foreach (var objek in _semuaObjek)
        {
            objek.Bergerak(kecepatan);
        }

        if (_burung.Y + _burung.Tinggi >= ClientSize.Height)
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

        _semuaObjek.RemoveAll(o => o is not Burung && (o.X + o.Lebar < -20 || (o is Koin k && k.SudahDiambil)));
        Invalidate();
    }

    private void GameOver()
    {
        _gameOver = true;
        _timer.Stop();
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;

        foreach (var objek in _semuaObjek)
        {
            objek.Gambar(g);
        }

        using var font = new Font("Segoe UI", 12, FontStyle.Bold);
        g.DrawString($"Skor: {_manajerSkor.Skor}   High: {_manajerSkor.HighScore}   Level: {_manajerSkor.Level}", font, Brushes.White, 12, 12);

        if (_gameOver)
        {
            using var fontBesar = new Font("Segoe UI", 18, FontStyle.Bold);
            string teks = "GAME OVER\nTekan SPASI untuk ulang";
            var ukuran = g.MeasureString(teks, fontBesar);
            g.DrawString(teks, fontBesar, Brushes.DarkRed, (ClientSize.Width - ukuran.Width) / 2, (ClientSize.Height - ukuran.Height) / 2);
        }
    }
}