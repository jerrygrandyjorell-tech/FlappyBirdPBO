using System.Drawing;

namespace FlappyBirdPBO;

public abstract class ObjekGame
{
    public float X { get; protected set; }
    public float Y { get; protected set; }
    public int Lebar { get; protected set; }
    public int Tinggi { get; protected set; }

    public RectangleF Area => new RectangleF(X, Y, Lebar, Tinggi);

    protected ObjekGame(float x, float y, int lebar, int tinggi)
    {
        X = x;
        Y = y;
        Lebar = lebar;
        Tinggi = tinggi;
    }

    public abstract void Bergerak(float kecepatan);
    public abstract void Gambar(Graphics g);
}