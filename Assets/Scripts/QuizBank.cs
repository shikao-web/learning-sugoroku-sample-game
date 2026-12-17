public static class QuizBank
{
    public sealed class Question
    {
        public readonly string Text;
        public readonly int Difficulty;
        public readonly string[] Choices;
        public readonly int Answer;
        public readonly string[] Hints;

        public Question(string text, int difficulty, string[] choices, int answer, string hint1, string hint2)
        {
            Text = text;
            Difficulty = difficulty;
            Choices = choices;
            Answer = answer;
            Hints = new[] { hint1, hint2 };
        }
    }

    public static readonly Question[] Questions =
    {
        new("7 + 8 は？", 0, new[] { "14", "15", "16" }, 1, "先に10を作ろう。", "7 + 3 + 5。"),
        new("6 × 4 は？", 0, new[] { "24", "18", "28" }, 0, "6を4回足す。", "12を2つ足す。"),
        new("1時間は何分？", 0, new[] { "30分", "100分", "60分" }, 2, "時計の長針が一周する。", "30分を2回。"),
        new("18 ÷ 3 は？", 0, new[] { "9", "6", "3" }, 1, "18を3等分する。", "3 × 6 = 18。"),
        new("120の25%は？", 1, new[] { "24", "25", "30" }, 2, "25%は4分の1。", "120 ÷ 4を計算。"),
        new("縦4cm、横7cmの長方形の面積は？", 1, new[] { "28cm²", "22cm²", "11cm²" }, 0, "縦と横を掛ける。", "7を4回足す。"),
        new("3/4と同じ値は？", 1, new[] { "0.25", "0.75", "0.34" }, 1, "3を4で割る。", "1/4は0.25。"),
        new("2³ × 2² は？", 2, new[] { "16", "64", "32" }, 2, "指数を足せる。", "8 × 4を計算。"),
        new("2x + 5 = 17 の x は？", 2, new[] { "6", "11", "12" }, 0, "両辺から5を引く。", "2x = 12。"),
        new("1〜6のサイコロで偶数が出る確率は？", 2, new[] { "1/3", "1/2", "2/3" }, 1, "偶数はいくつある？", "2、4、6の3通り。"),
    };

    static readonly int[,] Gains = { { 10, 7, 4 }, { 20, 14, 8 }, { 30, 21, 12 } };
    static readonly int[,] Losses = { { 2, 3, 5 }, { 4, 6, 10 }, { 6, 9, 15 } };
    static readonly string[] Labels = { "かんたん", "ふつう", "むずかしい" };

    public static int Points(int difficulty, int hints, bool correct) =>
        correct ? Gains[difficulty, hints] : -Losses[difficulty, hints];

    public static string DifficultyLabel(int difficulty) => Labels[difficulty];
}
