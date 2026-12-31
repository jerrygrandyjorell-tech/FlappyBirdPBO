using System.Drawing;

namespace FlappyBirdPBO;

public class Burung : ObjekGame
{
    private float _kecepatanY;
    private const float Gravitasi = 0.6f;
    private const float KekuatanLompat = -9.5f;

    public float KecepatanY => _kecepatanY;

    public Burung(float x, float y) : base(x, y, 36, 28)
    {
        _kecepatanY = 0;
    }

    public void Lompat()
    {
        _kecepatanY = KekuatanLompat;
    }

    public override void Bergerak(float kecepatan)
    {
        _kecepatanY += Gravitasi;
        Y += _kecepatanY;
        if (Y < 0)
        {
            Y = 0;
            _kecepatanY = 0;
        }
    }

    public override void Gambar(Graphics g)
    {
        using var kuas = new SolidBrush(Color.Gold);
        g.FillEllipse(kuas, Area);
        g.DrawEllipse(Pens.DarkOrange, Area);
        g.FillEllipse(Brushes.Black, X + 24, Y + 7, 5, 5);
    }
}