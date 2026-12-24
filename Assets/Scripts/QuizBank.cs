using System.IO;
using UnityEngine;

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

    [System.Serializable]
    private sealed class JsonQuestion
    {
        public string text;
        public int difficulty;
        public string[] choices;
        public int answer;
        public string hint1;
        public string hint2;
    }

    [System.Serializable]
    private sealed class JsonQuestionList
    {
        public JsonQuestion[] items;
    }

    public static readonly Question[] Questions = LoadQuestions();

    private static Question[] LoadQuestions()
    {
        string path = Path.Combine(Application.dataPath, "data", "questions.json");
        if (!File.Exists(path))
        {
            throw new FileNotFoundException("questions.json が見つかりません。", path);
        }

        string json = File.ReadAllText(path);
        if (string.IsNullOrWhiteSpace(json))
        {
            throw new InvalidDataException("questions.json が空です。");
        }

        var list = JsonUtility.FromJson<JsonQuestionList>("{\"items\":" + json + "}");
        if (list == null || list.items == null || list.items.Length == 0)
        {
            throw new InvalidDataException("questions.json に問題が含まれていません。");
        }

        var questions = new Question[list.items.Length];
        for (int i = 0; i < list.items.Length; i++)
        {
            var item = list.items[i];
            questions[i] = new Question(
                item.text,
                item.difficulty,
                item.choices,
                item.answer,
                item.hint1,
                item.hint2);
        }

        return questions;
    }

    static readonly int[,] Gains =
    {
        { 0, 0, 0 },
        { 10, 7, 4 },
        { 10, 7, 4 },
        { 20, 14, 8 },
        { 30, 21, 12 },
        { 30, 21, 12 }
    };
    static readonly int[,] Losses =
    {
        { 0, 0, 0 },
        { 2, 3, 5 },
        { 2, 3, 5 },
        { 4, 6, 10 },
        { 6, 9, 15 },
        { 6, 9, 15 }
    };
    static readonly string[] Labels = { "", "かんたん", "かんたん", "ふつう", "むずかしい", "むずかしい" };

    static void ValidateDifficulty(int difficulty)
    {
        if (difficulty < 1 || difficulty > 5)
            throw new System.ArgumentOutOfRangeException(nameof(difficulty), difficulty, "難易度は1〜5で指定してください。");
    }

    public static int Points(int difficulty, int hints, bool correct)
    {
        ValidateDifficulty(difficulty);
        return correct ? Gains[difficulty, hints] : -Losses[difficulty, hints];
    }

    public static string DifficultyLabel(int difficulty)
    {
        ValidateDifficulty(difficulty);
        return Labels[difficulty];
    }
}
