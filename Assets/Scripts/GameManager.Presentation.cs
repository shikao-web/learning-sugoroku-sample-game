using System.Collections.Generic;
using UnityEngine;

public partial class GameManager
{
    const string SoundPreference = "Sugoroku.SoundEnabled";
    static readonly Color Mint = new(0.28f, 0.94f, 0.74f);
    static readonly Color Gold = new(1f, 0.84f, 0.28f);
    static readonly Color Warm = new(1f, 0.68f, 0.36f);
    static readonly Color Subtle = new(0.76f, 0.85f, 0.93f);

    readonly List<Texture2D> uiTextures = new();
    GUIStyle panelStyle, titleStyle, headingStyle, scoreStyle, accentStyle, hintStyle, subtleStyle;
    GUIStyle actionStyle, answerStyle, secondaryStyle, soundButtonStyle;
    AudioSource effects;
    AudioSource bgmSource;
    AudioClip diceEffect, stepEffect, correctEffect, retryEffect, finishEffect, bgmClip;
    bool soundEnabled;
    int streak, lastPoints;
    float feedbackTime, finishEffectTime = -1;

    void PrepareEffects()
    {
        soundEnabled = PlayerPrefs.GetInt(SoundPreference, 1) != 0;
        effects = gameObject.AddComponent<AudioSource>();
        effects.playOnAwake = false;
        effects.spatialBlend = 0;
        diceEffect = Resources.Load<AudioClip>("GameEffects/dice");
        stepEffect = Resources.Load<AudioClip>("GameEffects/step");
        correctEffect = Resources.Load<AudioClip>("GameEffects/correct");
        retryEffect = Resources.Load<AudioClip>("GameEffects/retry");
        finishEffect = Resources.Load<AudioClip>("GameEffects/finish");
        bgmClip = Resources.Load<AudioClip>("GameEffects/bgm");

        bgmSource = gameObject.AddComponent<AudioSource>();
        bgmSource.clip = bgmClip;
        bgmSource.loop = true;
        bgmSource.playOnAwake = false;
        bgmSource.spatialBlend = 0;
        bgmSource.volume = 0.22f;
        if (soundEnabled && bgmClip != null)
            bgmSource.Play();
    }

    void ToggleSound()
    {
        soundEnabled = !soundEnabled;
        PlayerPrefs.SetInt(SoundPreference, soundEnabled ? 1 : 0);
        if (!soundEnabled)
        {
            effects.Stop();
            if (bgmSource != null)
                bgmSource.Pause();
        }
        else if (bgmSource != null && bgmClip != null)
        {
            if (!bgmSource.isPlaying)
                bgmSource.Play();
        }
    }

    void PlayEffect(AudioClip clip)
    {
        if (soundEnabled && clip != null)
            effects.PlayOneShot(clip, 0.6f);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && CanRollNow())
            Roll();

        if (finishEffectTime < 0 || Time.unscaledTime < finishEffectTime)
            return;
        finishEffectTime = -1;
        PlayEffect(finishEffect);
    }

    void ResetFeedback()
    {
        lastPoints = streak = 0;
        finishEffectTime = -1;
    }

    void ShowFeedback(bool correct, int points)
    {
        lastPoints = points;
        streak = correct ? streak + 1 : 0;
        feedbackTime = Time.unscaledTime;
        PlayEffect(correct ? correctEffect : retryEffect);
    }

    void PrepareStyles()
    {
        if (panelStyle != null)
            return;

        panelStyle = new GUIStyle(GUI.skin.box)
        {
            padding = new RectOffset(20, 20, 18, 18),
            border = new RectOffset(14, 14, 14, 14),
            normal = { background = RoundedCard(new Color(0.06f, 0.11f, 0.19f, 0.90f), new Color(0.26f, 0.74f, 0.68f, 0.55f)) },
        };
        titleStyle = Label(25, Color.white);
        headingStyle = Label(19, Color.white);
        scoreStyle = Label(22, Gold);
        accentStyle = Label(14, Mint);
        hintStyle = Label(14, Warm);
        subtleStyle = new GUIStyle(GUI.skin.label)
        {
            font = japaneseFont,
            fontSize = 13,
            wordWrap = true,
            normal = { textColor = Subtle },
        };
        actionStyle = Button(new Color(0.09f, 0.52f, 0.44f), new Color(0.14f, 0.66f, 0.54f), new Color(0.40f, 0.96f, 0.80f, 0.7f));
        answerStyle = Button(new Color(0.14f, 0.24f, 0.36f), new Color(0.20f, 0.36f, 0.52f), new Color(0.45f, 0.68f, 0.88f, 0.45f));
        secondaryStyle = Button(new Color(0.18f, 0.23f, 0.30f), new Color(0.25f, 0.32f, 0.42f), new Color(0.55f, 0.65f, 0.75f, 0.35f));
        soundButtonStyle = Button(new Color(0.16f, 0.26f, 0.36f), new Color(0.24f, 0.38f, 0.50f), new Color(0.40f, 0.80f, 0.75f, 0.5f));
        soundButtonStyle.alignment = TextAnchor.MiddleCenter;
        soundButtonStyle.fontSize = 13;
        soundButtonStyle.padding = new RectOffset(8, 8, 6, 6);
    }

    GUIStyle Label(int size, Color color) => new(GUI.skin.label)
    {
        font = japaneseFont,
        fontSize = size,
        wordWrap = true,
        fontStyle = FontStyle.Bold,
        normal = { textColor = color },
    };

    GUIStyle Button(Color background, Color hover, Color border) => new(GUI.skin.button)
    {
        font = japaneseFont,
        fontSize = 16,
        fontStyle = FontStyle.Bold,
        wordWrap = true,
        alignment = TextAnchor.MiddleLeft,
        border = new RectOffset(10, 10, 10, 10),
        padding = new RectOffset(14, 14, 10, 10),
        margin = new RectOffset(2, 2, 4, 6),
        normal = { background = RoundedCard(background, border), textColor = Color.white },
        hover = { background = RoundedCard(hover, Color.white), textColor = Color.white },
        active = { background = RoundedCard(hover, Mint), textColor = Color.white },
        fixedHeight = 0,
        stretchWidth = true,
        contentOffset = Vector2.zero,
    };

    Texture2D RoundedCard(Color fill, Color borderColor)
    {
        const int size = 32;
        const int radius = 8;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                int dx = Mathf.Max(0, Mathf.Max(radius - x, x - (size - 1 - radius)));
                int dy = Mathf.Max(0, Mathf.Max(radius - y, y - (size - 1 - radius)));
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                if (dist > radius)
                    tex.SetPixel(x, y, Color.clear);
                else if (dist > radius - 1.5f || x == 0 || y == 0 || x == size - 1 || y == size - 1)
                    tex.SetPixel(x, y, borderColor);
                else
                    tex.SetPixel(x, y, fill);
            }
        }
        tex.Apply();
        uiTextures.Add(tex);
        return tex;
    }

    void OnDestroy()
    {
        if (dice != null)
            dice.OnDiceClicked -= HandleDiceClick;
        foreach (Texture2D texture in uiTextures)
            Destroy(texture);
        if (japaneseFont != null)
            Destroy(japaneseFont);
    }

    void DrawProgress()
    {
        GUILayout.Space(8);
        GUILayout.BeginHorizontal();
        GUILayout.Label($"{player.name}  ・  ターン {turn}/{TurnLimit}", accentStyle);
        GUILayout.FlexibleSpace();
        GUILayout.Label($"スコア {score} 点", scoreStyle);
        GUILayout.EndHorizontal();

        Rect bar = GUILayoutUtility.GetRect(1, 10, GUILayout.ExpandWidth(true));
        if (Event.current.type == EventType.Repaint)
        {
            Color original = GUI.color;
            float width = (bar.width - (TurnLimit - 1) * 4f) / TurnLimit;
            if (width > 0)
            {
                for (int index = 0; index < TurnLimit; index++)
                {
                    GUI.color = index < turn ? Mint : new Color(0.18f, 0.28f, 0.38f, 0.9f);
                    GUI.DrawTexture(new Rect(bar.x + index * (width + 4f), bar.y, width, bar.height), Texture2D.whiteTexture);
                }
            }
            GUI.color = original;
        }

        GUILayout.Space(7);
        string landmark = TownBoardBuilder.GetLandmarkName(square);
        string line = roll > 0
            ? $"出目 {roll}  →  マス {square}（{landmark}）"
            : $"スタート  ・  マス {square}（{landmark}）";
        GUILayout.Label(line, headingStyle);
    }

    void DrawFeedback()
    {
        if (lastPoints == 0 || question != null)
            return;
        float pulse = Mathf.Clamp01(1f - (Time.unscaledTime - feedbackTime) / 0.5f);
        Color original = GUI.color;
        GUI.color = lastPoints > 0 ? Color.Lerp(Color.white, Gold, pulse) : Warm;
        string message = lastPoints > 0 ? $"★ 正解！  +{lastPoints} 点" : $"おしい！  {lastPoints} 点";
        if (streak > 1)
            message += $"   🔥 {streak}連続正解！";
        GUILayout.Label(message, headingStyle);
        GUI.color = original;
    }
}
