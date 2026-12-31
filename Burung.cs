using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace FlappyBirdPBO;

public class Burung : ObjekGame
{
    private float _kecepatanY;
    private const float Gravitasi = 0.6f;
    private const float KekuatanLompat = -9.5f;

    public float KecepatanY => _kecepatanY;

    public Burung(float x, float y) : base(x, y, 38, 28)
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
        var state = g.Save();
        float cx = X + Lebar / 2f;
        float cy = Y + Tinggi / 2f;
        float sudut = Math.Clamp(_kecepatanY * 3.5f, -30f, 65f);

        g.TranslateTransform(cx, cy);
        g.RotateTransform(sudut);
        g.TranslateTransform(-cx, -cy);

        using var outline = new Pen(Color.FromArgb(60, 40, 20), 2f);
        using var bodyBrush = new LinearGradientBrush(
            Area, Color.FromArgb(255, 225, 70), Color.FromArgb(245, 165, 20), LinearGradientMode.Vertical);

        g.FillEllipse(bodyBrush, Area);
        g.DrawEllipse(outline, Area);

        float wingOffset = _kecepatanY < 0 ? 3f : -2f;
        var wingRect = new RectangleF(X + 6, Y + 11 + wingOffset, 16, 11);
        g.FillEllipse(Brushes.Cornsilk, wingRect);
        g.DrawEllipse(outline, wingRect);

        var eyeRect = new RectangleF(X + 21, Y + 4, 11, 11);
        g.FillEllipse(Brushes.White, eyeRect);
        g.DrawEllipse(outline, eyeRect);
        g.FillEllipse(Brushes.Black, X + 26, Y + 7, 5, 5);
        g.FillEllipse(Brushes.White, X + 28, Y + 8, 2, 2);

        PointF[] beak =
        {
            new PointF(X + 33, Y + 13),
            new PointF(X + 44, Y + 17),
            new PointF(X + 33, Y + 21)
        };
        g.FillPolygon(Brushes.OrangeRed, beak);
        g.DrawPolygon(outline, beak);

        g.Restore(state);
    }
}