using System.IO;

namespace FlappyBirdPBO;

public class ManajerSkor
{
    private readonly string _pathFile = "highscore.txt";
    private int _skor;
    private int _highScore;
    private int _pipaDilewati;

    public int Skor => _skor;
    public int HighScore => _highScore;
    public int PipaDilewati => _pipaDilewati;
    public int Level => 1 + (_skor / 5);
    public float KecepatanGame => 4f + ((Level - 1) * 0.8f);

    public ManajerSkor()
    {
        MuatHighScore();
    }

    public void TambahSkor(int nilai)
    {
        _skor += nilai;
        if (_skor > _highScore)
        {
            _highScore = _skor;
            SimpanHighScore();
        }
    }

    public void CatatPipaDilewati()
    {
        _pipaDilewati++;
        TambahSkor(1);
    }

    public void ResetSkor()
    {
        _skor = 0;
        _pipaDilewati = 0;
    }

    private void MuatHighScore()
    {
        if (File.Exists(_pathFile) && int.TryParse(File.ReadAllText(_pathFile), out int hasil))
            _highScore = hasil;
    }

    private void SimpanHighScore()
    {
        File.WriteAllText(_pathFile, _highScore.ToString());
    }
}