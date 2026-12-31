using System.Drawing;

namespace FlappyBirdPBO;

public class Koin : ObjekGame
{
    public bool SudahDiambil { get; set; }

    public Koin(float x, float y) : base(x, y, 22, 22)
    {
        SudahDiambil = false;
    }

    public override void Bergerak(float kecepatan)
    {
        X -= kecepatan;
    }

    public override void Gambar(Graphics g)
    {
        if (SudahDiambil) return;
        g.FillEllipse(Brushes.Orange, Area);
        g.DrawEllipse(Pens.DarkGoldenrod, Area);
        g.FillEllipse(Brushes.Yellow, X + 4, Y + 4, Lebar - 8, Tinggi - 8);
    }
}