using System.Collections.Generic;
using UnityEngine;

public class TownBoardBuilder : MonoBehaviour
{
    public static readonly string[] LandmarkNames =
    {
        "ハザードマップ案内板",
        "一時集合場所",
        "ローリングストック館",
        "防災無線・観測所",
        "通電チェック住宅",
        "緊急避難場所＆避難所",
        "液状化エリア",
        "垂直避難マンション",
        "救護・保健センター",
        "BCP対策オフィス"
    };

    private static readonly Color[] TileAccentColors =
    {
        new(0.95f, 0.52f, 0.36f), // 1 住宅街
        new(0.98f, 0.72f, 0.24f), // 2 商店街
        new(0.32f, 0.76f, 0.96f), // 3 小学校
        new(0.92f, 0.28f, 0.26f), // 4 消防署
        new(0.68f, 0.52f, 0.92f), // 5 公民館
        new(0.96f, 0.42f, 0.56f), // 6 病院
        new(0.28f, 0.80f, 0.48f), // 7 防災公園
        new(0.24f, 0.68f, 0.88f), // 8 河川敷
        new(0.42f, 0.56f, 0.94f), // 9 市役所
        new(0.20f, 0.88f, 0.68f), // 10 避難所
    };

    private readonly List<Vector3> tilePositions = new();
    private readonly List<Renderer> tileRimRenderers = new();
    private readonly List<GameObject> solvedStars = new();
    private readonly List<Transform> clouds = new();
    private readonly List<Transform> floatingParts = new();
    private readonly Dictionary<Color, Material> materialCache = new();
    private Shader cachedShader;
    private int activeSquare = 1;
    private Transform confettiRoot;

    public IReadOnlyList<Vector3> TilePositions => tilePositions;

    public static string GetLandmarkName(int squareNumber)
    {
        if (squareNumber < 1 || squareNumber > LandmarkNames.Length)
            return $"マス {squareNumber}";
        return LandmarkNames[squareNumber - 1];
    }

    public Vector3 GetTilePosition(int squareNumber)
    {
        if (tilePositions.Count == 0)
            return Vector3.zero;
        int idx = Mathf.Clamp(squareNumber - 1, 0, tilePositions.Count - 1);
        return tilePositions[idx];
    }

    public void BuildTown(int tileCount)
    {
        tilePositions.Clear();
        tileRimRenderers.Clear();
        solvedStars.Clear();
        clouds.Clear();
        floatingParts.Clear();

        SetupLightingAndSky();
        BuildIslandAndEnvironment();

        float radiusX = 5.6f;
        float radiusZ = 4.3f;
        for (int i = 0; i < tileCount; i++)
        {
            float angle = (i / (float)tileCount) * Mathf.PI * 2f - Mathf.PI * 0.5f;
            float x = Mathf.Cos(angle) * radiusX;
            float z = Mathf.Sin(angle) * radiusZ;
            tilePositions.Add(new Vector3(x, 0f, z));
        }

        BuildRoadLoop();
        BuildCentralPlaza();

        for (int i = 0; i < tilePositions.Count; i++)
        {
            Vector3 pos = tilePositions[i];
            Vector3 outward = new Vector3(pos.x, 0f, pos.z).normalized;
            BuildTilePad(i + 1, pos, TileAccentColors[i % TileAccentColors.Length]);
            BuildLandmark(i, pos + outward * 2.15f, outward);
        }

        BuildDecorativeTreesAndLamps();
        BuildClouds();
        SetActiveSquare(1);
    }

    public void SetActiveSquare(int squareNumber)
    {
        activeSquare = squareNumber;
        UpdateTileVisuals();
    }

    public void MarkSolved(int squareNumber, bool isSolved)
    {
        int idx = squareNumber - 1;
        if (idx < 0 || idx >= solvedStars.Count)
            return;
        if (solvedStars[idx] != null)
            solvedStars[idx].SetActive(isSolved);
        UpdateTileVisuals();
    }

    public void ResetSolvedMarkers()
    {
        foreach (GameObject star in solvedStars)
        {
            if (star != null)
                star.SetActive(false);
        }
        UpdateTileVisuals();
    }

    public void SpawnCelebrationBurst(Vector3 worldPos)
    {
        if (confettiRoot == null)
        {
            confettiRoot = new GameObject("CelebrationConfetti").transform;
            confettiRoot.SetParent(transform, false);
        }

        Color[] colors =
        {
            new(1f, 0.84f, 0.20f),
            new(0.24f, 0.92f, 0.72f),
            new(0.98f, 0.40f, 0.56f),
            new(0.36f, 0.78f, 1f),
            new(1f, 0.58f, 0.22f)
        };

        for (int i = 0; i < 24; i++)
        {
            GameObject piece = CreatePrimitive(PrimitiveType.Cube, confettiRoot, "Confetti",
                worldPos + new Vector3(0f, 0.9f, 0f),
                new Vector3(0.14f, 0.14f, 0.04f),
                colors[i % colors.Length], false);
            var mover = piece.AddComponent<ConfettiPiece>();
            mover.Initialize(
                new Vector3(Random.Range(-2.6f, 2.6f), Random.Range(3.2f, 5.8f), Random.Range(-2.6f, 2.6f)),
                new Vector3(Random.Range(-360f, 360f), Random.Range(-360f, 360f), Random.Range(-360f, 360f)));
        }
    }

    private void Update()
    {
        float t = Time.time;
        for (int i = 0; i < clouds.Count; i++)
        {
            Transform cloud = clouds[i];
            if (cloud == null) continue;
            Vector3 p = cloud.position;
            p.x += (0.18f + (i % 3) * 0.07f) * Time.deltaTime;
            if (p.x > 18f) p.x = -18f;
            cloud.position = p;
        }

        for (int i = 0; i < floatingParts.Count; i++)
        {
            Transform part = floatingParts[i];
            if (part == null || !part.gameObject.activeInHierarchy) continue;
            part.Rotate(Vector3.up, 75f * Time.deltaTime, Space.World);
        }

        if (activeSquare >= 1 && activeSquare <= tileRimRenderers.Count)
        {
            Renderer r = tileRimRenderers[activeSquare - 1];
            if (r != null)
            {
                float pulse = 0.75f + 0.25f * Mathf.Sin(t * 5.2f);
                Color baseCol = TileAccentColors[(activeSquare - 1) % TileAccentColors.Length];
                r.material.color = Color.Lerp(baseCol, Color.white, pulse * 0.45f);
            }
        }
    }

    private void UpdateTileVisuals()
    {
        for (int i = 0; i < tileRimRenderers.Count; i++)
        {
            Renderer r = tileRimRenderers[i];
            if (r == null) continue;
            bool isSolved = i < solvedStars.Count && solvedStars[i] != null && solvedStars[i].activeSelf;
            if (isSolved)
                r.material.color = new Color(0.24f, 0.92f, 0.62f);
            else
                r.material.color = TileAccentColors[i % TileAccentColors.Length];
        }
    }

    private void SetupLightingAndSky()
    {
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.72f, 0.87f, 1f);
        RenderSettings.ambientEquatorColor = new Color(0.95f, 0.92f, 0.85f);
        RenderSettings.ambientGroundColor = new Color(0.36f, 0.48f, 0.36f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = new Color(0.76f, 0.90f, 0.98f);
        RenderSettings.fogStartDistance = 24f;
        RenderSettings.fogEndDistance = 62f;

        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.64f, 0.85f, 0.98f);
        }

        Light sun = FindFirstObjectByType<Light>();
        if (sun != null)
        {
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.96f, 0.88f);
            sun.intensity = 1.35f;
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(46f, -32f, 0f);
        }
    }

    private void BuildIslandAndEnvironment()
    {
        Transform env = new GameObject("TownEnvironment").transform;
        env.SetParent(transform, false);

        // Sparkling sea around the town island
        CreatePrimitive(PrimitiveType.Plane, env, "Ocean",
            new Vector3(0f, -0.75f, 0f), new Vector3(12f, 1f, 12f),
            new Color(0.22f, 0.64f, 0.86f), false);

        // Main green island base
        CreatePrimitive(PrimitiveType.Cylinder, env, "IslandBase",
            new Vector3(0f, -0.42f, 0f), new Vector3(20.5f, 0.42f, 17.5f),
            new Color(0.45f, 0.76f, 0.42f), false);

        // Warm sand/stone rim under island
        CreatePrimitive(PrimitiveType.Cylinder, env, "IslandCliff",
            new Vector3(0f, -0.68f, 0f), new Vector3(21.4f, 0.35f, 18.4f),
            new Color(0.76f, 0.70f, 0.56f), false);

        // Distant stylized hills
        Vector3[] hillPos =
        {
            new(-14f, 1.4f, 11f), new(-8f, 1.8f, 13.5f), new(2f, 1.6f, 14f),
            new(11f, 2.0f, 12f), new(16f, 1.3f, 5f)
        };
        Vector3[] hillScale =
        {
            new(8f, 3.8f, 7f), new(9f, 4.6f, 8f), new(10f, 4.2f, 7f),
            new(9f, 5.0f, 8f), new(7f, 3.4f, 7f)
        };
        for (int i = 0; i < hillPos.Length; i++)
        {
            CreatePrimitive(PrimitiveType.Sphere, env, $"Hill_{i}",
                hillPos[i], hillScale[i],
                i % 2 == 0 ? new Color(0.36f, 0.68f, 0.44f) : new Color(0.42f, 0.72f, 0.48f), false);
        }
    }

    private void BuildRoadLoop()
    {
        Transform roads = new GameObject("RoadLoop").transform;
        roads.SetParent(transform, false);
        Color asphalt = new Color(0.28f, 0.31f, 0.36f);
        Color stripe = new Color(0.96f, 0.94f, 0.86f);

        for (int i = 0; i < tilePositions.Count; i++)
        {
            Vector3 a = tilePositions[i];
            Vector3 b = tilePositions[(i + 1) % tilePositions.Count];
            Vector3 mid = (a + b) * 0.5f;
            float dist = Vector3.Distance(a, b);
            Quaternion rot = Quaternion.LookRotation((b - a).normalized, Vector3.up);

            GameObject seg = CreatePrimitive(PrimitiveType.Cube, roads, $"Road_{i}",
                new Vector3(mid.x, -0.02f, mid.z), new Vector3(1.15f, 0.06f, dist), asphalt, false);
            seg.transform.rotation = rot;

            // Dashed road line
            for (int d = 1; d <= 3; d++)
            {
                Vector3 p = Vector3.Lerp(a, b, d / 4f);
                GameObject dash = CreatePrimitive(PrimitiveType.Cube, roads, $"Dash_{i}_{d}",
                    new Vector3(p.x, 0.015f, p.z), new Vector3(0.08f, 0.02f, 0.36f), stripe, false);
                dash.transform.rotation = rot;
            }
        }
    }

    private void BuildCentralPlaza()
    {
        Transform plaza = new GameObject("CentralPlaza").transform;
        plaza.SetParent(transform, false);

        // Open dice plaza (flat & unobstructed so the 3D dice rolls cleanly)
        CreatePrimitive(PrimitiveType.Cylinder, plaza, "PlazaRim",
            new Vector3(0f, -0.02f, 0f), new Vector3(4.8f, 0.08f, 3.8f),
            new Color(0.84f, 0.72f, 0.52f), false);

        CreatePrimitive(PrimitiveType.Cylinder, plaza, "DiceTrayFloor",
            new Vector3(0f, 0.03f, 0f), new Vector3(4.2f, 0.05f, 3.3f),
            new Color(0.16f, 0.48f, 0.36f), false);
    }

    private void BuildTilePad(int number, Vector3 pos, Color accent)
    {
        Transform tileRoot = new GameObject($"Tile_{number}_{GetLandmarkName(number)}").transform;
        tileRoot.SetParent(transform, false);
        tileRoot.position = pos;

        // Glowing outer rim
        GameObject rim = CreatePrimitive(PrimitiveType.Cylinder, tileRoot, "Rim",
            new Vector3(0f, 0.03f, 0f), new Vector3(1.52f, 0.06f, 1.52f), accent, false);
        Renderer rimRenderer = rim.GetComponent<Renderer>();
        rimRenderer.material = new Material(rimRenderer.sharedMaterial);
        tileRimRenderers.Add(rimRenderer);

        // Inner cream pad
        CreatePrimitive(PrimitiveType.Cylinder, tileRoot, "Pad",
            new Vector3(0f, 0.06f, 0f), new Vector3(1.26f, 0.05f, 1.26f),
            new Color(0.97f, 0.96f, 0.92f), false);

        // Solved golden star beacon (hidden until solved)
        GameObject star = CreatePrimitive(PrimitiveType.Cube, tileRoot, "SolvedStar",
            new Vector3(0f, 1.55f, 0f), new Vector3(0.26f, 0.26f, 0.26f),
            new Color(1f, 0.85f, 0.18f), false);
        star.transform.rotation = Quaternion.Euler(45f, 0f, 45f);
        star.SetActive(false);
        solvedStars.Add(star);
        floatingParts.Add(star.transform);
    }

    private void BuildLandmark(int index, Vector3 pos, Vector3 outward)
    {
        Transform lm = new GameObject($"Landmark_{index + 1}_{LandmarkNames[index]}").transform;
        lm.SetParent(transform, false);
        lm.position = pos;
        lm.rotation = Quaternion.LookRotation(-outward, Vector3.up);

        switch (index)
        {
            case 0: // 1. ハザードマップ案内板
                CreatePrimitive(PrimitiveType.Cylinder, lm, "PostL", new Vector3(-0.75f, 0.65f, 0f), new Vector3(0.12f, 0.65f, 0.12f), new Color(0.45f, 0.36f, 0.28f), false);
                CreatePrimitive(PrimitiveType.Cylinder, lm, "PostR", new Vector3(0.75f, 0.65f, 0f), new Vector3(0.12f, 0.65f, 0.12f), new Color(0.45f, 0.36f, 0.28f), false);
                CreatePrimitive(PrimitiveType.Cube, lm, "MapBoard", new Vector3(0f, 0.95f, 0f), new Vector3(1.85f, 1.15f, 0.14f), new Color(0.96f, 0.95f, 0.90f), false);
                CreatePrimitive(PrimitiveType.Cube, lm, "MapZoneBlue", new Vector3(-0.35f, 0.88f, 0.08f), new Vector3(0.75f, 0.52f, 0.03f), new Color(0.28f, 0.68f, 0.96f), false);
                CreatePrimitive(PrimitiveType.Cube, lm, "MapZoneYellow", new Vector3(0.32f, 1.02f, 0.08f), new Vector3(0.62f, 0.45f, 0.03f), new Color(0.98f, 0.80f, 0.24f), false);
                CreatePrimitive(PrimitiveType.Cube, lm, "MapZoneRed", new Vector3(0.42f, 0.72f, 0.09f), new Vector3(0.42f, 0.32f, 0.03f), new Color(0.92f, 0.30f, 0.28f), false);
                CreatePrimitive(PrimitiveType.Cube, lm, "BoardRoof", new Vector3(0f, 1.62f, 0f), new Vector3(2.05f, 0.16f, 0.45f), new Color(0.22f, 0.52f, 0.78f), false);
                break;

            case 1: // 2. 一時集合場所（公園広場＆緑のサイン）
                CreatePrimitive(PrimitiveType.Cylinder, lm, "PlazaPad", new Vector3(0f, 0.06f, 0f), new Vector3(2.3f, 0.06f, 1.8f), new Color(0.72f, 0.86f, 0.62f), false);
                CreatePrimitive(PrimitiveType.Cylinder, lm, "SignPole", new Vector3(0f, 0.75f, -0.2f), new Vector3(0.10f, 0.75f, 0.10f), new Color(0.86f, 0.88f, 0.90f), false);
                CreatePrimitive(PrimitiveType.Cube, lm, "GreenSign", new Vector3(0f, 1.38f, -0.2f), new Vector3(1.1f, 0.55f, 0.10f), new Color(0.16f, 0.72f, 0.38f), false);
                CreatePrimitive(PrimitiveType.Cube, lm, "Bench", new Vector3(0f, 0.24f, 0.42f), new Vector3(1.1f, 0.16f, 0.36f), new Color(0.78f, 0.54f, 0.30f), false);
                BuildTree(lm, new Vector3(-0.85f, 0f, -0.1f), 0.9f);
                BuildTree(lm, new Vector3(0.85f, 0f, -0.1f), 0.85f);
                break;

            case 2: // 3. ローリングストック館（備蓄棚＋水・食料ボックス）
                CreatePrimitive(PrimitiveType.Cube, lm, "StoreBody", new Vector3(0f, 0.55f, -0.15f), new Vector3(1.9f, 1.1f, 0.95f), new Color(0.98f, 0.93f, 0.82f), false);
                CreatePrimitive(PrimitiveType.Cube, lm, "StoreRoof", new Vector3(0f, 1.18f, -0.15f), new Vector3(2.05f, 0.20f, 1.1f), new Color(0.94f, 0.56f, 0.20f), false);
                // 水ボトルと備蓄箱を並べる
                CreatePrimitive(PrimitiveType.Cylinder, lm, "Water1", new Vector3(-0.55f, 0.28f, 0.55f), new Vector3(0.24f, 0.28f, 0.24f), new Color(0.28f, 0.78f, 0.98f), false);
                CreatePrimitive(PrimitiveType.Cylinder, lm, "Water2", new Vector3(-0.22f, 0.28f, 0.55f), new Vector3(0.24f, 0.28f, 0.24f), new Color(0.28f, 0.78f, 0.98f), false);
                CreatePrimitive(PrimitiveType.Cube, lm, "FoodBox1", new Vector3(0.26f, 0.22f, 0.55f), new Vector3(0.45f, 0.38f, 0.38f), new Color(0.86f, 0.66f, 0.38f), false);
                CreatePrimitive(PrimitiveType.Cube, lm, "FoodBox2", new Vector3(0.62f, 0.42f, 0.55f), new Vector3(0.36f, 0.32f, 0.34f), new Color(0.96f, 0.78f, 0.30f), false);
                break;

            case 3: // 4. 防災無線・雨量観測所（警戒レベル3）
                CreatePrimitive(PrimitiveType.Cube, lm, "StationBase", new Vector3(0f, 0.35f, 0f), new Vector3(1.2f, 0.70f, 0.9f), new Color(0.86f, 0.90f, 0.94f), false);
                CreatePrimitive(PrimitiveType.Cylinder, lm, "RadioTower", new Vector3(0f, 1.25f, 0f), new Vector3(0.14f, 1.0f, 0.14f), new Color(0.75f, 0.78f, 0.82f), false);
                CreatePrimitive(PrimitiveType.Cylinder, lm, "SpeakerL", new Vector3(-0.32f, 1.85f, 0f), new Vector3(0.24f, 0.20f, 0.24f), new Color(0.95f, 0.95f, 0.95f), false).transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                CreatePrimitive(PrimitiveType.Cylinder, lm, "SpeakerR", new Vector3(0.32f, 1.85f, 0f), new Vector3(0.24f, 0.20f, 0.24f), new Color(0.95f, 0.95f, 0.95f), false).transform.localRotation = Quaternion.Euler(0f, 0f, -90f);
                CreatePrimitive(PrimitiveType.Sphere, lm, "AlertLamp", new Vector3(0f, 2.25f, 0f), new Vector3(0.32f, 0.32f, 0.32f), new Color(0.98f, 0.76f, 0.12f), false);
                CreatePrimitive(PrimitiveType.Sphere, lm, "RainCloud", new Vector3(0.85f, 2.0f, -0.2f), new Vector3(1.0f, 0.55f, 0.7f), new Color(0.46f, 0.54f, 0.66f), false);
                break;

            case 4: // 5. 通電チェック住宅（家＋電柱＋赤いブレーカーボックス）
                BuildHouse(lm, new Vector3(-0.35f, 0f, 0f), new Color(0.96f, 0.92f, 0.84f), new Color(0.82f, 0.36f, 0.28f), 1.0f);
                CreatePrimitive(PrimitiveType.Cylinder, lm, "PowerPole", new Vector3(0.85f, 0.95f, 0f), new Vector3(0.12f, 0.95f, 0.12f), new Color(0.48f, 0.48f, 0.52f), false);
                CreatePrimitive(PrimitiveType.Cube, lm, "Crossbar", new Vector3(0.85f, 1.68f, 0f), new Vector3(0.70f, 0.08f, 0.08f), new Color(0.48f, 0.48f, 0.52f), false);
                CreatePrimitive(PrimitiveType.Cube, lm, "BreakerBox", new Vector3(-0.35f, 0.55f, 0.48f), new Vector3(0.36f, 0.44f, 0.12f), new Color(0.92f, 0.24f, 0.22f), false);
                CreatePrimitive(PrimitiveType.Cube, lm, "BreakerSwitch", new Vector3(-0.35f, 0.55f, 0.56f), new Vector3(0.14f, 0.16f, 0.06f), new Color(1f, 0.88f, 0.20f), false);
                break;

            case 5: // 6. 緊急避難場所（高台サイン）＆指定避難所（体育館ドーム）
                // 左：高台の緊急避難場所
                CreatePrimitive(PrimitiveType.Cylinder, lm, "HighGround", new Vector3(-0.78f, 0.28f, 0f), new Vector3(0.95f, 0.28f, 0.95f), new Color(0.46f, 0.78f, 0.44f), false);
                CreatePrimitive(PrimitiveType.Cube, lm, "EmergencySign", new Vector3(-0.78f, 0.88f, 0f), new Vector3(0.55f, 0.40f, 0.10f), new Color(0.18f, 0.82f, 0.52f), false);
                // 右：指定避難所（体育館）
                CreatePrimitive(PrimitiveType.Cube, lm, "ShelterWall", new Vector3(0.55f, 0.42f, 0f), new Vector3(1.25f, 0.84f, 0.95f), new Color(0.95f, 0.96f, 0.94f), false);
                CreatePrimitive(PrimitiveType.Sphere, lm, "ShelterDome", new Vector3(0.55f, 0.86f, 0f), new Vector3(1.28f, 0.62f, 0.98f), new Color(0.22f, 0.72f, 0.86f), false);
                break;

            case 6: // 7. 液状化エリア（砂地盤＋傾いた建物＋浮き上がったマンホール）
                CreatePrimitive(PrimitiveType.Cylinder, lm, "SandGround", new Vector3(0f, 0.05f, 0f), new Vector3(2.3f, 0.06f, 1.8f), new Color(0.84f, 0.76f, 0.58f), false);
                CreatePrimitive(PrimitiveType.Cylinder, lm, "MudPuddle", new Vector3(-0.55f, 0.10f, 0.35f), new Vector3(0.85f, 0.03f, 0.65f), new Color(0.56f, 0.52f, 0.42f), false);
                GameObject tilted = CreatePrimitive(PrimitiveType.Cube, lm, "TiltedBuilding", new Vector3(0.35f, 0.55f, -0.1f), new Vector3(0.95f, 1.1f, 0.85f), new Color(0.88f, 0.86f, 0.82f), false);
                tilted.transform.localRotation = Quaternion.Euler(0f, 0f, -14f);
                CreatePrimitive(PrimitiveType.Cylinder, lm, "PoppedManhole", new Vector3(-0.58f, 0.32f, -0.15f), new Vector3(0.45f, 0.28f, 0.45f), new Color(0.36f, 0.38f, 0.42f), false);
                break;

            case 7: // 8. 垂直避難マンション（1階が浸水＋高い建物＋屋上避難）
                CreatePrimitive(PrimitiveType.Cube, lm, "FloodWater", new Vector3(0f, 0.16f, 0f), new Vector3(2.3f, 0.30f, 1.6f), new Color(0.20f, 0.62f, 0.92f), false);
                CreatePrimitive(PrimitiveType.Cube, lm, "TallMansion", new Vector3(0f, 1.15f, 0f), new Vector3(1.15f, 2.2f, 0.95f), new Color(0.94f, 0.94f, 0.96f), false);
                CreatePrimitive(PrimitiveType.Cube, lm, "UpperBand", new Vector3(0f, 1.85f, 0.49f), new Vector3(0.95f, 0.28f, 0.05f), new Color(0.24f, 0.86f, 0.64f), false);
                CreatePrimitive(PrimitiveType.Cube, lm, "RoofDeck", new Vector3(0f, 2.30f, 0f), new Vector3(1.25f, 0.12f, 1.05f), new Color(0.98f, 0.80f, 0.22f), false);
                break;

            case 8: // 9. 救護・保健センター（災害関連死・健康管理）
                CreatePrimitive(PrimitiveType.Cube, lm, "ClinicBody", new Vector3(-0.15f, 0.65f, 0f), new Vector3(1.55f, 1.3f, 0.95f), new Color(0.98f, 0.98f, 1f), false);
                CreatePrimitive(PrimitiveType.Cube, lm, "CrossH", new Vector3(-0.15f, 0.92f, 0.49f), new Vector3(0.46f, 0.14f, 0.05f), new Color(0.92f, 0.20f, 0.24f), false);
                CreatePrimitive(PrimitiveType.Cube, lm, "CrossV", new Vector3(-0.15f, 0.92f, 0.49f), new Vector3(0.14f, 0.46f, 0.05f), new Color(0.92f, 0.20f, 0.24f), false);
                CreatePrimitive(PrimitiveType.Cube, lm, "Ambulance", new Vector3(0.75f, 0.25f, 0.55f), new Vector3(0.68f, 0.38f, 0.38f), new Color(0.98f, 0.98f, 0.98f), false);
                CreatePrimitive(PrimitiveType.Cube, lm, "AmbStripe", new Vector3(0.75f, 0.24f, 0.75f), new Vector3(0.68f, 0.10f, 0.03f), new Color(0.92f, 0.20f, 0.22f), false);
                break;

            case 9: // 10. BCP対策オフィス（近代ビル＋非常用発電機＋通信アンテナ）
                CreatePrimitive(PrimitiveType.Cube, lm, "OfficeTower", new Vector3(-0.15f, 1.05f, 0f), new Vector3(1.45f, 2.1f, 0.95f), new Color(0.28f, 0.46f, 0.76f), false);
                CreatePrimitive(PrimitiveType.Cube, lm, "GlassFront", new Vector3(-0.15f, 1.10f, 0.49f), new Vector3(1.15f, 1.65f, 0.04f), new Color(0.62f, 0.86f, 0.98f), false);
                CreatePrimitive(PrimitiveType.Cube, lm, "Generator", new Vector3(0.82f, 0.30f, 0.1f), new Vector3(0.55f, 0.55f, 0.50f), new Color(0.96f, 0.74f, 0.18f), false);
                CreatePrimitive(PrimitiveType.Cylinder, lm, "Antenna", new Vector3(-0.15f, 2.40f, 0f), new Vector3(0.08f, 0.38f, 0.08f), new Color(0.92f, 0.94f, 0.96f), false);
                break;
        }
    }

    private void BuildHouse(Transform parent, Vector3 offset, Color wall, Color roof, float scale)
    {
        CreatePrimitive(PrimitiveType.Cube, parent, "HouseWall", offset + new Vector3(0f, 0.42f * scale, 0f),
            new Vector3(0.95f * scale, 0.84f * scale, 0.85f * scale), wall, false);
        CreatePrimitive(PrimitiveType.Cube, parent, "HouseRoof", offset + new Vector3(0f, 0.92f * scale, 0f),
            new Vector3(1.12f * scale, 0.24f * scale, 1.02f * scale), roof, false);
    }

    private void BuildShop(Transform parent, Vector3 offset, Color wall, Color awning)
    {
        CreatePrimitive(PrimitiveType.Cube, parent, "ShopWall", offset + new Vector3(0f, 0.48f, 0f),
            new Vector3(0.95f, 0.96f, 0.82f), wall, false);
        GameObject awn = CreatePrimitive(PrimitiveType.Cube, parent, "Awning", offset + new Vector3(0f, 0.62f, 0.48f),
            new Vector3(0.98f, 0.14f, 0.34f), awning, false);
        awn.transform.localRotation = Quaternion.Euler(20f, 0f, 0f);
    }

    private void BuildTree(Transform parent, Vector3 offset, float scale)
    {
        CreatePrimitive(PrimitiveType.Cylinder, parent, "Trunk", offset + new Vector3(0f, 0.32f * scale, 0f),
            new Vector3(0.16f * scale, 0.32f * scale, 0.16f * scale), new Color(0.52f, 0.34f, 0.20f), false);
        CreatePrimitive(PrimitiveType.Sphere, parent, "Leaves", offset + new Vector3(0f, 0.84f * scale, 0f),
            new Vector3(0.75f * scale, 0.75f * scale, 0.75f * scale), new Color(0.24f, 0.72f, 0.36f), false);
    }

    private void BuildDecorativeTreesAndLamps()
    {
        Transform decor = new GameObject("TownDecor").transform;
        decor.SetParent(transform, false);

        for (int i = 0; i < 16; i++)
        {
            float angle = (i / 16f) * Mathf.PI * 2f + 0.18f;
            float rx = 8.4f + (i % 2) * 0.9f;
            float rz = 6.9f + ((i + 1) % 2) * 0.8f;
            BuildTree(decor, new Vector3(Mathf.Cos(angle) * rx, 0f, Mathf.Sin(angle) * rz), 0.85f + (i % 3) * 0.18f);
        }
    }

    private void BuildClouds()
    {
        Transform cloudRoot = new GameObject("SkyClouds").transform;
        cloudRoot.SetParent(transform, false);
        Color cloudCol = new Color(1f, 1f, 1f, 0.95f);

        for (int i = 0; i < 6; i++)
        {
            Transform c = new GameObject($"Cloud_{i}").transform;
            c.SetParent(cloudRoot, false);
            c.position = new Vector3(-14f + i * 5.6f, 6.2f + (i % 3) * 0.8f, 6f + (i % 2) * 4.5f);
            CreatePrimitive(PrimitiveType.Sphere, c, "Puff1", Vector3.zero, new Vector3(2.2f, 1.1f, 1.4f), cloudCol, false);
            CreatePrimitive(PrimitiveType.Sphere, c, "Puff2", new Vector3(1.0f, 0.15f, 0f), new Vector3(1.5f, 0.9f, 1.2f), cloudCol, false);
            CreatePrimitive(PrimitiveType.Sphere, c, "Puff3", new Vector3(-1.0f, 0.1f, 0f), new Vector3(1.4f, 0.85f, 1.1f), cloudCol, false);
            clouds.Add(c);
        }
    }

    private GameObject CreatePrimitive(PrimitiveType type, Transform parent, string name, Vector3 localPos, Vector3 scale, Color color, bool keepCollider)
    {
        GameObject obj = GameObject.CreatePrimitive(type);
        obj.name = name;
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = localPos;
        obj.transform.localScale = scale;
        if (!keepCollider)
        {
            Collider col = obj.GetComponent<Collider>();
            if (col != null)
                Destroy(col);
        }
        Renderer rend = obj.GetComponent<Renderer>();
        if (rend != null)
            rend.sharedMaterial = GetMaterial(color);
        return obj;
    }

    private Material GetMaterial(Color color)
    {
        if (materialCache.TryGetValue(color, out Material mat))
            return mat;
        if (cachedShader == null)
            cachedShader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        mat = new Material(cachedShader) { color = color };
        materialCache[color] = mat;
        return mat;
    }

    private sealed class ConfettiPiece : MonoBehaviour
    {
        private Vector3 velocity;
        private Vector3 spin;
        private float life = 1.6f;

        public void Initialize(Vector3 initialVelocity, Vector3 angularSpin)
        {
            velocity = initialVelocity;
            spin = angularSpin;
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            velocity.y -= 9.8f * dt;
            transform.position += velocity * dt;
            transform.Rotate(spin * dt, Space.Self);
            life -= dt;
            if (life <= 0f)
                Destroy(gameObject);
        }
    }
}
