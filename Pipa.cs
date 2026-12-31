using System.Drawing;

namespace FlappyBirdPBO;

public class Pipa : ObjekGame
{
    public bool SudahDilewati { get; set; }
    public bool PipaAtas { get; }

    public Pipa(float x, float y, int lebar, int tinggi, bool pipaAtas)
        : base(x, y, lebar, tinggi)
    {
        PipaAtas = pipaAtas;
        SudahDilewati = false;
    }

    public override void Bergerak(float kecepatan)
    {
        X -= kecepatan;
    }

    public override void Gambar(Graphics g)
    {
        using var kuas = new SolidBrush(Color.SeaGreen);
        g.FillRectangle(kuas, Area);
        g.DrawRectangle(Pens.DarkGreen, X, Y, Lebar, Tinggi);
    }
}