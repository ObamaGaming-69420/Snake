using System.Globalization;

static class HighScoreStorage
{
    private const string FileName = "highscore.txt";

    public static int Load()
    {
        if (!File.Exists(FileName)) return 0;

        string text = File.ReadAllText(FileName).Trim();
        return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int score) ? score : 0;
    }

    public static void SaveIfHigher(int currentScore)
    {
        int best = Load();
        if (currentScore <= best)
            return;

        File.WriteAllText(FileName, currentScore.ToString(CultureInfo.InvariantCulture));
    }
}
