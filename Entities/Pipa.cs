using System.Drawing;
using System.Drawing.Drawing2D;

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
        if (Tinggi <= 0) return;

        using var outline = new Pen(Color.FromArgb(20, 55, 25), 2f);
        using var bodyBrush = new LinearGradientBrush(
            new RectangleF(X, Y, Lebar, Tinggi),
            Color.FromArgb(115, 210, 75),
            Color.FromArgb(45, 130, 45),
            LinearGradientMode.Horizontal);

        g.FillRectangle(bodyBrush, Area);
        g.FillRectangle(new SolidBrush(Color.FromArgb(70, 255, 255, 255)), X + 8, Y, 10, Tinggi);
        g.DrawRectangle(outline, X, Y, Lebar, Tinggi);

        int capHeight = 26;
        float capY = PipaAtas ? Y + Tinggi - capHeight : Y;
        var capRect = new RectangleF(X - 5, capY, Lebar + 10, capHeight);

        using var capBrush = new LinearGradientBrush(
            capRect,
            Color.FromArgb(125, 225, 85),
            Color.FromArgb(40, 120, 40),
            LinearGradientMode.Horizontal);

        g.FillRectangle(capBrush, capRect);
        g.FillRectangle(new SolidBrush(Color.FromArgb(75, 255, 255, 255)), capRect.X + 8, capRect.Y + 2, 10, capHeight - 4);
        g.DrawRectangle(outline, capRect.X, capRect.Y, capRect.Width, capRect.Height);
    }
}