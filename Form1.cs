using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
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

    private readonly Timer _timer = new();
    private readonly Random _rand = new();
    private readonly ManajerSkor _manajerSkor = new();
    private readonly ManajerAudio _audio = new();
    private readonly RendererLatar _latar = new(TinggiTanah);
    private readonly RendererUi _ui = new();
    private readonly List<ObjekGame> _semuaObjek = new();

    private Burung _burung = null!;
    private int _skinTerpilih;
    private bool _sudahMulai;
    private bool _gameOver;
    private int _penghitungSpawn;
    private int _frameTombolDitekan;
    private bool _tungguRestart;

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
        MouseDown += OnMouseDown;

        SiapkanGame();
    }

    private void OnMouseDown(object? sender, MouseEventArgs e)
    {
        if (_ui.TombolBgm.Contains(e.Location))
        {
            _audio.GantiVolumeBgm();
            Invalidate();
        }
        else if (_ui.TombolSfx.Contains(e.Location))
        {
            _audio.GantiVolumeSfx();
            Invalidate();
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
        _frameTombolDitekan = 0;
        _tungguRestart = false;

        _timer.Start();
        Invalidate();
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (_frameTombolDitekan > 0) return;

        if (!_sudahMulai && !_gameOver && e.KeyCode is Keys.Right or Keys.Left)
        {
            _burung.GantiSkin(e.KeyCode == Keys.Right ? 1 : -1);
            _skinTerpilih = _burung.IndeksSkin;
            Invalidate();
            return;
        }

        if (e.KeyCode != Keys.Space) return;

        if (_gameOver || !_sudahMulai)
        {
            _frameTombolDitekan = 5;
            _tungguRestart = _gameOver;
            if (_gameOver) _timer.Start();
            Invalidate();
            return;
        }

        _burung.Lompat();
        _audio.PutarSuara("jump");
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
        if (_frameTombolDitekan > 0)
        {
            _frameTombolDitekan--;
            if (_frameTombolDitekan == 0)
            {
                if (_tungguRestart) { SiapkanGame(); return; }
                _sudahMulai = true;
                _audio.MulaiMusik();
                _burung.Lompat();
                _audio.PutarSuara("jump");
            }
            Invalidate();
            return;
        }

        if (!_sudahMulai)
        {
            _latar.UpdateIdle(ClientSize.Width);
            Invalidate();
            return;
        }

        if (_gameOver) return;

        float kecepatan = _manajerSkor.KecepatanGame;
        _latar.Update(kecepatan, ClientSize.Width);

        if (++_penghitungSpawn >= IntervalSpawn)
        {
            SpawnPipaDanKoin();
            _penghitungSpawn = 0;
        }

        foreach (var objek in _semuaObjek) objek.Bergerak(kecepatan);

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
                if (_burung.Area.IntersectsWith(pipa.Area)) { GameOver(); return; }

                if (!pipa.PipaAtas && !pipa.SudahDilewati && pipa.X + pipa.Lebar / 2f < _burung.X + _burung.Lebar / 2f)
                {
                    pipa.SudahDilewati = true;
                    _manajerSkor.CatatPipaDilewati();
                    _audio.PutarSuara("score");
                }
            }
            else if (objek is Koin koin && !koin.SudahDiambil && _burung.Area.IntersectsWith(koin.Area))
            {
                koin.SudahDiambil = true;
                _manajerSkor.TambahSkor(3);
                _audio.PutarSuara("coin");
            }
        }
    }

    private void GameOver()
    {
        _gameOver = true;
        _timer.Stop();
        _audio.PutarSuara("gameover");
        _audio.HentikanMusik();
        Invalidate();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _audio.Dispose();
        base.OnFormClosing(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        _latar.GambarLangitDanAwan(g, ClientSize);

        foreach (var objek in _semuaObjek)
        {
            if (!_sudahMulai && objek is Burung) continue;
            objek.Gambar(g);
        }

        _latar.GambarTanah(g, ClientSize);
        _ui.GambarHud(g, _manajerSkor);
        _ui.GambarTombolAudio(g, _audio);

        if (!_sudahMulai) _ui.GambarLayarJudul(g, ClientSize, _burung, _frameTombolDitekan > 0);
        else if (_gameOver) _ui.GambarGameOver(g, ClientSize, _manajerSkor, _frameTombolDitekan > 0);
    }
}