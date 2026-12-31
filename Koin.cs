using System;
using System.Drawing;

namespace FlappyBirdPBO;

public class Koin : ObjekGame
{
    private float _fase;
    private readonly float _yAwal;

    public bool SudahDiambil { get; set; }

    public Koin(float x, float y) : base(x, y, 24, 24)
    {
        _yAwal = y;
        SudahDiambil = false;
    }

    public override void Bergerak(float kecepatan)
    {
        X -= kecepatan;
        _fase += 0.15f;
        Y = _yAwal + (float)(Math.Sin(_fase) * 5.0);
    }

    public override void Gambar(Graphics g)
    {
        if (SudahDiambil) return;

        using var outline = new Pen(Color.FromArgb(130, 85, 0), 2f);
        g.FillEllipse(Brushes.Goldenrod, Area);
        g.DrawEllipse(outline, Area);
        g.FillEllipse(Brushes.Gold, X + 3, Y + 3, Lebar - 6, Tinggi - 6);
        g.FillEllipse(Brushes.LemonChiffon, X + 6, Y + 5, 6, 6);
    }
}