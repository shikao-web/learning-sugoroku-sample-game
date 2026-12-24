using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public partial class GameManager : MonoBehaviour
{
    const string ApiUrlVariable = "SUGOROKU_API_URL";
    const int TurnLimit = 10;
    readonly int[] mistakes = new int[10];
    readonly bool[] solved = new bool[10];
    Dice dice;
    MovePlayer mover;
    QuizBank.Question question;
    int turn, square, roll, score, difficulty, hints;
    bool busy, saved, finished;
    string playerName = "", status = "", sessionId;
    Player player;
    Player[] players = Array.Empty<Player>();
    Result[] results = Array.Empty<Result>();
    Vector2 playerScroll;
    Vector2 panelScroll;
    float questionControlWidth;
    Font japaneseFont;

    [Serializable] class Player { public int id; public string name; }
    [Serializable] class PlayerList { public Player[] players; }
    [Serializable] class Result { public int score; }
    [Serializable] class ScoreList { public Result[] scores; }
    [Serializable] class NameInput { public string name; }
    [Serializable] class ScoreInput { public string session_id; public int score; }

    void Awake()
    {
        PrepareEffects();
        dice = FindFirstObjectByType<Dice>();
        mover = FindFirstObjectByType<MovePlayer>();
        japaneseFont = Font.CreateDynamicFontFromOSFont(
            new[] { "Yu Gothic UI", "Meiryo", "Hiragino Sans", "Noto Sans CJK JP" }, 16);
    }

    void Start() => StartCoroutine(RefreshPlayers());

    IEnumerator Send(string path, string json, Action<string> success)
    {
        string configuredUrl = Environment.GetEnvironmentVariable(ApiUrlVariable);
        if (!Uri.TryCreate(configuredUrl?.Trim(), UriKind.Absolute, out Uri apiUrl) ||
            (apiUrl.Scheme != Uri.UriSchemeHttp && apiUrl.Scheme != Uri.UriSchemeHttps) ||
            apiUrl.Query.Length > 0 || apiUrl.Fragment.Length > 0 || apiUrl.UserInfo.Length > 0)
        {
            status = $"{ApiUrlVariable} にAPIのベースURLを設定してください。";
            yield break;
        }

        busy = true;
        status = "";
        string url = apiUrl.AbsoluteUri.TrimEnd('/') + path;
        using var request = json == null ? UnityWebRequest.Get(url) : UnityWebRequest.Post(url, json, "application/json");
        request.timeout = 10;
        yield return request.SendWebRequest();
        if (request.result == UnityWebRequest.Result.Success)
            success(request.downloadHandler.text);
        else
            status = "APIに接続できません。分析サーバーを確認して再試行してください。";
        busy = false;
    }

    IEnumerator RefreshPlayers() => Send("/players", null, body =>
        players = JsonUtility.FromJson<PlayerList>(body).players);

    void Begin(Player selected)
    {
        panelScroll = Vector2.zero;
        player = selected;
        sessionId = Guid.NewGuid().ToString("N");
        Array.Clear(mistakes, 0, mistakes.Length);
        Array.Clear(solved, 0, solved.Length);
        turn = roll = score = 0;
        ResetFeedback();
        square = 1;
        question = null;
        finished = saved = false;
        results = Array.Empty<Result>();
        status = "";
        mover.ResetPosition();
        dice.HideDice();
    }

    void Roll()
    {
        panelScroll = Vector2.zero;
        roll = dice.RollDice();
        if (roll < 1)
            return;
        square = mover.MovePlayerMethod(roll);
        if (square == 0)
        {
            status = "盤面またはコマの設定を確認してください。";
            return;
        }

        turn++;
        PlayEffect(diceEffect);
        if (solved[square - 1])
        {
            status = "正解済みのマスです。";
            FinishTurn();
            return;
        }
        question = QuizBank.Questions[square - 1];
        difficulty = question.Difficulty;
        hints = Mathf.Min(mistakes[square - 1], 2);
        status = "";
    }

    void Answer(int choice)
    {
        panelScroll = Vector2.zero;
        bool correct = choice == question.Answer;
        int points = QuizBank.Points(difficulty, hints, correct);
        score += points;
        ShowFeedback(correct, points);
        if (correct)
            solved[square - 1] = true;
        else
            mistakes[square - 1]++;
        status = correct ? "" : "不正解。次にこのマスに止まるとヒントが出ます。";
        question = null;
        FinishTurn();
    }

    void FinishTurn()
    {
        if (turn < TurnLimit)
            return;
        finished = true;
        finishEffectTime = Time.unscaledTime + 0.4f;
        StartCoroutine(Save());
    }

    IEnumerator Save() => Send("/players/" + player.id + "/scores",
        JsonUtility.ToJson(new ScoreInput { session_id = sessionId, score = score }),
        body =>
        {
            results = JsonUtility.FromJson<ScoreList>(body).scores;
            saved = true;
        });

    void OnGUI()
    {
        PrepareStyles();
        Font previousFont = GUI.skin.font;
        bool previousLabelWrap = GUI.skin.label.wordWrap;
        bool previousBoxWrap = GUI.skin.box.wordWrap;
        bool previousButtonWrap = GUI.skin.button.wordWrap;
        if (japaneseFont != null)
            GUI.skin.font = japaneseFont;
        GUI.skin.label.wordWrap = true;
        GUI.skin.box.wordWrap = true;
        GUI.skin.button.wordWrap = true;
        float panelWidth = Mathf.Clamp(Screen.width * 0.46f, 380, 540);
        panelWidth = Mathf.Min(panelWidth, Screen.width - 24);
        questionControlWidth = Mathf.Max(1, panelWidth - 64);
        var panel = new Rect(12, 12, panelWidth, Screen.height - 24);
        GUILayout.BeginArea(panel, panelStyle);
        panelScroll = GUILayout.BeginScrollView(
            panelScroll, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
        GUI.enabled = !busy;
        GUILayout.BeginHorizontal();
        GUILayout.Label("学習すごろく", titleStyle);
        if (GUILayout.Button(soundEnabled ? "音 ON" : "音 OFF", GUILayout.Width(78)))
            ToggleSound();
        GUILayout.EndHorizontal();
        if (player == null)
            DrawStart();
        else if (finished)
            DrawResult();
        else
            DrawTurn();
        if (busy)
            GUILayout.Label("通信中…");
        else if (status.Length > 0)
            GUILayout.Label(status);
        GUI.enabled = true;
        GUILayout.EndScrollView();
        GUILayout.EndArea();
        GUI.skin.label.wordWrap = previousLabelWrap;
        GUI.skin.box.wordWrap = previousBoxWrap;
        GUI.skin.button.wordWrap = previousButtonWrap;
        GUI.skin.font = previousFont;
    }

    void DrawStart()
    {
        GUILayout.Space(14);
        GUILayout.Label("10マスをめぐるクイズの旅", headingStyle);
        GUILayout.Label("新しいプレイヤー名");
        playerName = GUILayout.TextField(playerName, 40);
        if (GUILayout.Button("この名前で始める", actionStyle) && !string.IsNullOrWhiteSpace(playerName))
            StartCoroutine(Send("/players", JsonUtility.ToJson(new NameInput { name = playerName }),
                body => Begin(JsonUtility.FromJson<Player>(body))));

        GUILayout.Label("保存済みのプレイヤー");
        playerScroll = GUILayout.BeginScrollView(playerScroll, GUILayout.MaxHeight(170));
        foreach (Player existing in players)
            if (GUILayout.Button(existing.name))
                Begin(existing);
        GUILayout.EndScrollView();
        if (GUILayout.Button("一覧を更新"))
            StartCoroutine(RefreshPlayers());
    }

    void DrawTurn()
    {
        DrawProgress();
        DrawFeedback();
        if (question == null)
        {
            if (GUILayout.Button("サイコロを振る", actionStyle))
                Roll();
            return;
        }
        GUILayout.Label(QuizBank.DifficultyLabel(difficulty), accentStyle);
        GUILayout.Label(question.Text, headingStyle, GUILayout.Width(questionControlWidth));
        for (int index = 0; index < hints; index++)
                GUILayout.Label($"ヒント{index + 1}  {question.Hints[index]}", hintStyle);
        for (int index = 0; index < question.Choices.Length; index++)
            if (GUILayout.Button(
                $"{index + 1:D2}   " + question.Choices[index],
                answerStyle,
                GUILayout.Width(questionControlWidth)))
            {
                Answer(index);
                break;
            }
    }

    void DrawResult()
    {
        GUILayout.Space(12);
        GUILayout.Label("ゴール！", titleStyle);
        GUILayout.Label($"今回のスコア  {score} 点", headingStyle);
        DrawFeedback();
        if (!saved)
        {
            if (GUILayout.Button("結果を保存する"))
                StartCoroutine(Save());
            return;
        }
        if (results.Length >= 2)
        {
            GUILayout.Label($"スコア推移  1回目 → {results.Length}回目");
            Rect chart = GUILayoutUtility.GetRect(100, 120, GUILayout.ExpandWidth(true));
            if (Event.current.type == EventType.Repaint)
                DrawChart(chart);
        }
        if (GUILayout.Button("もう一度遊ぶ", actionStyle))
            Begin(player);
        if (GUILayout.Button("プレイヤー選択へ"))
        {
            player = null;
            StartCoroutine(RefreshPlayers());
        }
    }

    void DrawChart(Rect chart)
    {
        int min = 0, max = 1;
        foreach (Result result in results)
        {
            min = Mathf.Min(min, result.score);
            max = Mathf.Max(max, result.score);
        }
        GUI.Box(chart, "");
        GUI.Label(new Rect(chart.x + 4, chart.y, 42, 20), max.ToString());
        GUI.Label(new Rect(chart.x + 4, chart.yMax - 20, 42, 20), min.ToString());
        Vector2 previous = default;
        var originalMatrix = GUI.matrix;
        var originalColor = GUI.color;
        GUI.color = new Color(.2f, .85f, .75f);
        for (int index = 0; index < results.Length; index++)
        {
            var point = new Vector2(Mathf.Lerp(chart.x + 48, chart.xMax - 8, (float)index / (results.Length - 1)),
                Mathf.Lerp(chart.yMax - 12, chart.y + 12, Mathf.InverseLerp(min, max, results[index].score)));
            if (index > 0)
            {
                Vector2 vector = point - previous;
                GUIUtility.RotateAroundPivot(Mathf.Atan2(vector.y, vector.x) * Mathf.Rad2Deg, previous);
                GUI.DrawTexture(new Rect(previous.x, previous.y, vector.magnitude, 2), Texture2D.whiteTexture);
                GUI.matrix = originalMatrix;
            }
            GUI.DrawTexture(new Rect(point.x - 2, point.y - 2, 4, 4), Texture2D.whiteTexture);
            previous = point;
        }
        GUI.color = originalColor;
    }
}
