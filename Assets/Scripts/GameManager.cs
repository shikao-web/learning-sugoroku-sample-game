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
    TownBoardBuilder townBoard;
    QuizBank.Question question;
    int turn, square, roll, score, difficulty, hints;
    bool busy, animating, saved, finished, offlineMode;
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

    void Start()
    {
        if (dice != null)
            dice.OnDiceClicked += HandleDiceClick;

        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            SugorokuCamera camCtrl = mainCam.GetComponent<SugorokuCamera>();
            if (camCtrl == null)
                camCtrl = mainCam.gameObject.AddComponent<SugorokuCamera>();
            camCtrl.Initialize(mover, dice);
        }

        StartCoroutine(RefreshPlayers());
    }

    void HandleDiceClick()
    {
        if (CanRollNow())
            Roll();
    }

    bool CanRollNow() => player != null && !finished && !busy && !animating && question == null;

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

    void Begin(Player selected, bool isOffline = false)
    {
        if (townBoard == null)
            townBoard = FindFirstObjectByType<TownBoardBuilder>();

        panelScroll = Vector2.zero;
        player = selected;
        offlineMode = isOffline;
        sessionId = Guid.NewGuid().ToString("N");
        Array.Clear(mistakes, 0, mistakes.Length);
        Array.Clear(solved, 0, solved.Length);
        turn = roll = score = 0;
        ResetFeedback();
        square = 1;
        question = null;
        animating = finished = saved = false;
        results = Array.Empty<Result>();
        status = isOffline ? "オフライン練習モードでプレイ中（スコアはDBに保存されません）" : "";
        if (townBoard != null)
            townBoard.ResetSolvedMarkers();
        if (mover != null)
            mover.ResetPosition();
        if (dice != null)
            dice.ShowReadyToRoll();
    }

    void Roll()
    {
        if (!CanRollNow() || dice == null || mover == null)
            return;

        if (townBoard == null)
            townBoard = FindFirstObjectByType<TownBoardBuilder>();

        panelScroll = Vector2.zero;
        animating = true;
        status = "サイコロを振っています…";
        PlayEffect(diceEffect);

        dice.RollDiceAnimated(rolled =>
        {
            roll = rolled;
            status = $"出目 {roll}！ コマが移動中…";
            mover.MovePlayerAnimated(roll, () => PlayEffect(stepEffect), landedSquare =>
            {
                animating = false;
                square = landedSquare;
                if (square == 0)
                {
                    status = "盤面またはコマの設定を確認してください。";
                    return;
                }

                turn++;
                if (solved[square - 1])
                {
                    status = $"{TownBoardBuilder.GetLandmarkName(square)} は正解済みのマスです！";
                    FinishTurn();
                    if (!finished)
                        dice.ShowReadyToRoll();
                    return;
                }

                question = QuizBank.Questions[square - 1];
                difficulty = question.Difficulty;
                hints = Mathf.Min(mistakes[square - 1], 2);
                status = "";
            });
        });
    }

    void Answer(int choice)
    {
        panelScroll = Vector2.zero;
        bool correct = choice == question.Answer;
        int points = QuizBank.Points(difficulty, hints, correct);
        score += points;
        ShowFeedback(correct, points);

        if (townBoard == null)
            townBoard = FindFirstObjectByType<TownBoardBuilder>();

        if (correct)
        {
            solved[square - 1] = true;
            if (townBoard != null)
            {
                townBoard.MarkSolved(square, true);
                if (mover != null)
                    townBoard.SpawnCelebrationBurst(mover.CurrentWorldPosition);
            }
            if (mover != null)
                mover.PlayCelebrateAnimation();
        }
        else
        {
            mistakes[square - 1]++;
            if (mover != null)
                mover.PlayOopsAnimation();
        }

        status = correct ? "" : "おしい！次にこのマスに止まるとヒントが増えます。";
        question = null;
        FinishTurn();
        if (!finished && dice != null)
            dice.ShowReadyToRoll();
    }

    void FinishTurn()
    {
        if (turn < TurnLimit)
            return;
        finished = true;
        if (dice != null)
            dice.HideDice();
        finishEffectTime = Time.unscaledTime + 0.45f;
        if (offlineMode)
            saved = true;
        else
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

        float panelWidth = Mathf.Clamp(Screen.width * 0.40f, 360, 480);
        panelWidth = Mathf.Min(panelWidth, Screen.width - 24);
        questionControlWidth = Mathf.Max(1, panelWidth - 64);
        var panel = new Rect(14, 14, panelWidth, Screen.height - 28);

        GUILayout.BeginArea(panel, panelStyle);
        panelScroll = GUILayout.BeginScrollView(
            panelScroll, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
        GUI.enabled = !busy && !animating;

        GUILayout.BeginHorizontal();
        GUILayout.Label("まちの防災すごろく", titleStyle);
        if (GUILayout.Button(soundEnabled ? "音 ON" : "音 OFF", soundButtonStyle, GUILayout.Width(82)))
            ToggleSound();
        GUILayout.EndHorizontal();

        if (player == null)
            DrawStart();
        else if (finished)
            DrawResult();
        else
            DrawTurn();

        if (busy)
            GUILayout.Label("通信中…", subtleStyle);
        else if (status.Length > 0)
            GUILayout.Label(status, subtleStyle);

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
        GUILayout.Space(12);
        GUILayout.Label("10の街をめぐる防災クイズの旅", headingStyle);
        GUILayout.Space(6);
        GUILayout.Label("新しいプレイヤー名", accentStyle);
        playerName = GUILayout.TextField(playerName, 40);
        GUILayout.Space(4);
        if (GUILayout.Button("この名前でスタート！", actionStyle) && !string.IsNullOrWhiteSpace(playerName))
            StartCoroutine(Send("/players", JsonUtility.ToJson(new NameInput { name = playerName }),
                body => Begin(JsonUtility.FromJson<Player>(body))));
        if (GUILayout.Button("オフラインで今すぐ始める（APIなし）", secondaryStyle))
        {
            string localName = string.IsNullOrWhiteSpace(playerName) ? "ゲスト" : playerName.Trim();
            Begin(new Player { id = 0, name = localName }, true);
        }

        GUILayout.Space(10);
        GUILayout.Label("保存済みのプレイヤー", accentStyle);
        playerScroll = GUILayout.BeginScrollView(playerScroll, GUILayout.MaxHeight(170));
        foreach (Player existing in players)
            if (GUILayout.Button(existing.name, answerStyle))
                Begin(existing);
        GUILayout.EndScrollView();
        if (GUILayout.Button("一覧を更新", secondaryStyle))
            StartCoroutine(RefreshPlayers());
    }

    void DrawTurn()
    {
        DrawProgress();
        DrawFeedback();
        if (question == null)
        {
            GUILayout.Space(8);
            if (GUILayout.Button(animating ? "移動中…" : "サイコロを振る！", actionStyle))
                Roll();
            GUILayout.Label("※ 画面の3Dサイコロをクリック or Spaceキーでも振れます", subtleStyle);
            return;
        }
        GUILayout.Space(6);
        GUILayout.Label($"【{QuizBank.DifficultyLabel(difficulty)}】 {TownBoardBuilder.GetLandmarkName(square)}の防災クイズ", accentStyle);
        GUILayout.Label(question.Text, headingStyle, GUILayout.Width(questionControlWidth));
        for (int index = 0; index < hints; index++)
            GUILayout.Label($"ヒント{index + 1}：{question.Hints[index]}", hintStyle);
        GUILayout.Space(4);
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
        GUILayout.Label("ゴール！ おつかれさま！", titleStyle);
        GUILayout.Label($"今回のスコア：{score} 点", scoreStyle);
        DrawFeedback();
        if (!saved)
        {
            if (GUILayout.Button("結果を保存する", actionStyle))
                StartCoroutine(Save());
            return;
        }
        if (results.Length >= 2)
        {
            GUILayout.Space(6);
            GUILayout.Label($"スコア推移（1回目 → {results.Length}回目）", accentStyle);
            Rect chart = GUILayoutUtility.GetRect(100, 128, GUILayout.ExpandWidth(true));
            if (Event.current.type == EventType.Repaint)
                DrawChart(chart);
        }
        GUILayout.Space(8);
        if (GUILayout.Button("もう一度遊ぶ", actionStyle))
            Begin(player, offlineMode);
        if (GUILayout.Button("プレイヤー選択へ", secondaryStyle))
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
        GUI.Label(new Rect(chart.x + 6, chart.y + 2, 44, 20), max.ToString(), subtleStyle);
        GUI.Label(new Rect(chart.x + 6, chart.yMax - 22, 44, 20), min.ToString(), subtleStyle);
        Vector2 previous = default;
        var originalMatrix = GUI.matrix;
        var originalColor = GUI.color;
        GUI.color = Mint;
        for (int index = 0; index < results.Length; index++)
        {
            var point = new Vector2(Mathf.Lerp(chart.x + 48, chart.xMax - 10, (float)index / (results.Length - 1)),
                Mathf.Lerp(chart.yMax - 14, chart.y + 14, Mathf.InverseLerp(min, max, results[index].score)));
            if (index > 0)
            {
                Vector2 vector = point - previous;
                GUIUtility.RotateAroundPivot(Mathf.Atan2(vector.y, vector.x) * Mathf.Rad2Deg, previous);
                GUI.DrawTexture(new Rect(previous.x, previous.y, vector.magnitude, 2.5f), Texture2D.whiteTexture);
                GUI.matrix = originalMatrix;
            }
            GUI.DrawTexture(new Rect(point.x - 3, point.y - 3, 6, 6), Texture2D.whiteTexture);
            previous = point;
        }
        GUI.color = originalColor;
    }
}
