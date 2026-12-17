using System;
using System.Globalization;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class LogSender
{
    private const bool IsLogSendingEnabled = false;
    private readonly string logApiBaseUrl = _env.LOG_API_BASE_URL;

    [Serializable]
    private class GameplayLog
    {
        public string created_at;
        public string anonymous_id;
        public int game_level;
        public float concept_difficulty;
        public float score_delta;
    }

    public void gameplay_log(
        string anonymous_id,
        int game_level,
        float concept_difficulty,
        float score_delta
    )
    {
        if (!IsLogSendingEnabled)
            return;

        if (string.IsNullOrWhiteSpace(logApiBaseUrl))
        {
            Debug.LogError("Log API URL is empty. Set LOG_API_BASE_URL in _env.cs.");
            return;
        }

        string url = logApiBaseUrl.TrimEnd('/') + "/post/gameplay_log";
        var payload = new GameplayLog
        {
            created_at = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss.ffffffzzz", CultureInfo.InvariantCulture),
            anonymous_id = anonymous_id,
            game_level = game_level,
            concept_difficulty = concept_difficulty,
            score_delta = score_delta
        };

        string json = JsonUtility.ToJson(payload);
        var request = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST)
        {
            uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json)),
            downloadHandler = new DownloadHandlerBuffer()
        };
        request.SetRequestHeader("Content-Type", "application/json");

        var operation = request.SendWebRequest();
        operation.completed += _ =>
        {
            if (request.result == UnityWebRequest.Result.Success)
            {
                Debug.Log($"Log data sent successfully (HTTP {request.responseCode}): {request.downloadHandler.text}");
            }
            else
            {
                Debug.LogError($"Error sending log data to {url}: {request.error} (HTTP {request.responseCode})");
            }

            request.Dispose();
        };
    }
}
