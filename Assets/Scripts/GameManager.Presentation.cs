using System.Collections.Generic;
using UnityEngine;

public partial class GameManager
{
    const string SoundPreference = "Sugoroku.SoundEnabled";
    static readonly Color Mint = new(0.33f, 0.94f, 0.75f);
    static readonly Color Warm = new(1f, 0.77f, 0.40f);
    readonly List<Texture2D> uiTextures = new();
    GUIStyle panelStyle, titleStyle, headingStyle, accentStyle, hintStyle, actionStyle, answerStyle;
    AudioSource effects;
    AudioClip diceEffect, correctEffect, retryEffect, finishEffect;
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
        correctEffect = Resources.Load<AudioClip>("GameEffects/correct");
        retryEffect = Resources.Load<AudioClip>("GameEffects/retry");
        finishEffect = Resources.Load<AudioClip>("GameEffects/finish");
    }

    void ToggleSound()
    {
        soundEnabled = !soundEnabled;
        PlayerPrefs.SetInt(SoundPreference, soundEnabled ? 1 : 0);
        if (!soundEnabled)
            effects.Stop();
    }

    void PlayEffect(AudioClip clip)
    {
        if (soundEnabled && clip != null)
            effects.PlayOneShot(clip, 0.55f);
    }

    void Update()
    {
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
            padding = new RectOffset(18, 18, 18, 18),
            normal = { background = Solid(new Color(0.05f, 0.10f, 0.17f, 0.97f)) },
        };
        titleStyle = Label(29, Color.white);
        headingStyle = Label(20, Color.white);
        accentStyle = Label(14, Mint);
        hintStyle = Label(15, Warm);
        actionStyle = Button(new Color(0.08f, 0.41f, 0.35f), new Color(0.11f, 0.53f, 0.43f));
        answerStyle = Button(new Color(0.14f, 0.23f, 0.34f), new Color(0.20f, 0.33f, 0.46f));
    }

    GUIStyle Label(int size, Color color) => new(GUI.skin.label)
    {
        font = japaneseFont,
        fontSize = size,
        wordWrap = true,
        fontStyle = FontStyle.Bold,
        normal = { textColor = color },
    };

    GUIStyle Button(Color background, Color hover) => new(GUI.skin.button)
    {
        font = japaneseFont,
        fontSize = 16,
        fontStyle = FontStyle.Bold,
        wordWrap = true,
        alignment = TextAnchor.MiddleLeft,
        padding = new RectOffset(14, 14, 8, 8),
        margin = new RectOffset(4, 4, 4, 6),
        normal = { background = Solid(background), textColor = Color.white },
        hover = { background = Solid(hover), textColor = Color.white },
        active = { background = Solid(hover), textColor = Color.white },
        fixedHeight = 0,
        stretchWidth = true,
        contentOffset = Vector2.zero,
    };

    Texture2D Solid(Color color)
    {
        var texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, color);
        texture.Apply();
        uiTextures.Add(texture);
        return texture;
    }

    void OnDestroy()
    {
        foreach (Texture2D texture in uiTextures)
            Destroy(texture);
        if (japaneseFont != null)
            Destroy(japaneseFont);
    }

    void DrawProgress()
    {
        GUILayout.Space(8);
        GUILayout.Label($"{player.name}   ・   ターン {turn}/{TurnLimit}", accentStyle);
        Rect bar = GUILayoutUtility.GetRect(1, 9, GUILayout.ExpandWidth(true));
        if (Event.current.type == EventType.Repaint)
        {
            Color original = GUI.color;
            float width = (bar.width - (TurnLimit - 1) * 3f) / TurnLimit;
            if (width > 0)
                for (int index = 0; index < TurnLimit; index++)
                {
                    GUI.color = index < turn ? Mint : new Color(0.18f, 0.28f, 0.38f);
                    GUI.DrawTexture(new Rect(bar.x + index * (width + 3f), bar.y, width, bar.height), Texture2D.whiteTexture);
                }
            GUI.color = original;
        }
        GUILayout.Space(7);
        GUILayout.Label(roll > 0 ? $"出目 {roll}   →   マス {square}" : $"スタート   ・   マス {square}", headingStyle);
    }

    void DrawFeedback()
    {
        if (lastPoints == 0 || question != null)
            return;
        float pulse = Mathf.Clamp01(1f - (Time.unscaledTime - feedbackTime) / 0.4f);
        Color original = GUI.color;
        GUI.color = lastPoints > 0 ? Color.Lerp(Color.white, Mint, pulse) : Warm;
        string message = lastPoints > 0 ? $"正解！  +{lastPoints} 点" : $"おしい！  {lastPoints} 点";
        if (streak > 1)
            message += $"   •   {streak}連続正解";
        GUILayout.Label(message, headingStyle);
        GUI.color = original;
    }
}
