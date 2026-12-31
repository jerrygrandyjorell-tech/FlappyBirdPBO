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
    private readonly List<ObjekGame> _semuaObjek = new();

    private readonly RectangleF _tombolBgm = new(368, 12, 108, 26);
    private readonly RectangleF _tombolSfx = new(368, 44, 108, 26);

    private Burung _burung = null!;
    private int _skinTerpilih;
    private bool _sudahMulai;
    private bool _gameOver;
    private int _penghitungSpawn;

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
        if (_tombolBgm.Contains(e.Location))
        {
            _audio.GantiVolumeBgm();
            Invalidate();
            return;
        }

        if (_tombolSfx.Contains(e.Location))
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
            _audio.MulaiMusik();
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
        if (!_sudahMulai)
        {
            _latar.UpdateIdle(ClientSize.Width);
            Invalidate();
            return;
        }

        if (_gameOver) return;

        float kecepatan = _manajerSkor.KecepatanGame;
        _latar.Update(kecepatan, ClientSize.Width);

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
                    _audio.PutarSuara("score");
                }
            }
            else if (objek is Koin koin && !koin.SudahDiambil)
            {
                if (_burung.Area.IntersectsWith(koin.Area))
                {
                    koin.SudahDiambil = true;
                    _manajerSkor.TambahSkor(3);
                    _audio.PutarSuara("coin");
                }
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

        _latar.GambarLangitDanAwan(g, ClientSize);

        foreach (var objek in _semuaObjek)
        {
            objek.Gambar(g);
        }

        _latar.GambarTanah(g, ClientSize);
        GambarHud(g);
        GambarTombolAudio(g);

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

    private void GambarHud(Graphics g)
    {
        using var hudFont = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        using var shadowBrush = new SolidBrush(Color.FromArgb(120, 0, 0, 0));

        string hud = $"Skor: {_manajerSkor.Skor}  |  High: {_manajerSkor.HighScore}\nPipa: {_manajerSkor.PipaDilewati}  |  Lv: {_manajerSkor.Level}";
        g.DrawString(hud, hudFont, shadowBrush, 14, 14);
        g.DrawString(hud, hudFont, Brushes.White, 12, 12);
    }

    private void GambarTombolAudio(Graphics g)
    {
        GambarSatuTombolAudio(g, _tombolBgm, $"BGM: {_audio.VolumeBgm}%", _audio.VolumeBgm > 0);
        GambarSatuTombolAudio(g, _tombolSfx, $"SFX: {_audio.VolumeSfx}%", _audio.VolumeSfx > 0);
    }

    private void GambarSatuTombolAudio(Graphics g, RectangleF rect, string teks, bool aktif)
    {
        using var bg = new SolidBrush(aktif ? Color.FromArgb(190, 255, 255, 255) : Color.FromArgb(160, 220, 220, 220));
        using var border = new Pen(Color.FromArgb(110, 40, 60, 80), 1.5f);
        using var font = new Font("Segoe UI", 9f, FontStyle.Bold);
        using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        using var textBrush = new SolidBrush(aktif ? Color.FromArgb(30, 50, 75) : Color.DimGray);

        g.FillRectangle(bg, rect);
        g.DrawRectangle(border, rect.X, rect.Y, rect.Width, rect.Height);
        g.DrawString(teks, font, textBrush, rect, sf);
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