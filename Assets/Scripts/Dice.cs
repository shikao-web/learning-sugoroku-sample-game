using System;
using System.Collections;
using UnityEngine;

public class Dice : MonoBehaviour
{
    [SerializeField]
    private GameObject dice_object;

    private GameObject visualDice;
    private Vector3 restPosition = new(0f, 1.35f, 0f);
    private Vector3 baseScale = new(1.15f, 1.15f, 1.15f);
    private bool isRolling;
    private bool idleHover;

    public bool IsRolling => isRolling;
    public event Action OnDiceClicked;

    // 6面の法線に合わせて「上面(+Y)」に目的の目が出る回転角度
    // Face 1: +Y, Face 6: -Y, Face 2: +Z, Face 5: -Z, Face 3: +X, Face 4: -X
    private static readonly Vector3[] TopFaceRotations =
    {
        new Vector3(0f, 0f, 0f),      // 1 (+Y up)
        new Vector3(-90f, 0f, 0f),    // 2 (+Z -> +Y)
        new Vector3(0f, 0f, 90f),     // 3 (+X -> +Y)
        new Vector3(0f, 0f, -90f),    // 4 (-X -> +Y)
        new Vector3(90f, 0f, 0f),     // 5 (-Z -> +Y)
        new Vector3(180f, 0f, 0f),    // 6 (-Y -> +Y)
    };

    private void Start()
    {
        if (dice_object != null)
            dice_object.SetActive(false);

        BuildProceduralDice();
        HideDice();
    }

    private void BuildProceduralDice()
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        Material bodyMat = new(shader) { color = new Color(0.98f, 0.97f, 0.94f) };
        Material redPipMat = new(shader) { color = new Color(0.88f, 0.16f, 0.18f) };
        Material darkPipMat = new(shader) { color = new Color(0.12f, 0.16f, 0.24f) };

        visualDice = GameObject.CreatePrimitive(PrimitiveType.Cube);
        visualDice.name = "Procedural3DDice";
        visualDice.transform.SetParent(transform, false);
        visualDice.transform.position = restPosition;
        visualDice.transform.localScale = baseScale;
        visualDice.GetComponent<Renderer>().sharedMaterial = bodyMat;

        // Add pips on all 6 faces
        AddFacePips(visualDice.transform, Vector3.up, Vector3.right, Vector3.forward, 1, redPipMat);
        AddFacePips(visualDice.transform, Vector3.forward, Vector3.right, Vector3.down, 2, darkPipMat);
        AddFacePips(visualDice.transform, Vector3.right, Vector3.back, Vector3.up, 3, darkPipMat);
        AddFacePips(visualDice.transform, Vector3.left, Vector3.forward, Vector3.up, 4, darkPipMat);
        AddFacePips(visualDice.transform, Vector3.back, Vector3.left, Vector3.down, 5, darkPipMat);
        AddFacePips(visualDice.transform, Vector3.down, Vector3.right, Vector3.back, 6, darkPipMat);
    }

    private void AddFacePips(Transform parent, Vector3 normal, Vector3 uAxis, Vector3 vAxis, int value, Material mat)
    {
        const float o = 0.24f;
        Vector2[] coords = value switch
        {
            1 => new[] { Vector2.zero },
            2 => new[] { new Vector2(-o, -o), new Vector2(o, o) },
            3 => new[] { new Vector2(-o, -o), Vector2.zero, new Vector2(o, o) },
            4 => new[] { new Vector2(-o, -o), new Vector2(o, -o), new Vector2(-o, o), new Vector2(o, o) },
            5 => new[] { new Vector2(-o, -o), new Vector2(o, -o), Vector2.zero, new Vector2(-o, o), new Vector2(o, o) },
            _ => new[] { new Vector2(-o, -o), new Vector2(o, -o), new Vector2(-o, 0f), new Vector2(o, 0f), new Vector2(-o, o), new Vector2(o, o) },
        };

        float pipSize = value == 1 ? 0.24f : 0.16f;
        foreach (Vector2 c in coords)
        {
            GameObject pip = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pip.name = $"Pip_{value}";
            pip.transform.SetParent(parent, false);
            pip.transform.localPosition = normal * 0.505f + uAxis * c.x + vAxis * c.y;
            pip.transform.localRotation = Quaternion.FromToRotation(Vector3.up, normal);
            pip.transform.localScale = new Vector3(pipSize, 0.015f, pipSize);
            Destroy(pip.GetComponent<Collider>());
            pip.GetComponent<Renderer>().sharedMaterial = mat;
        }
    }

    private void Update()
    {
        if (visualDice == null || !visualDice.activeSelf || isRolling)
            return;

        if (idleHover)
        {
            float bob = Mathf.Sin(Time.time * 3.2f) * 0.15f;
            visualDice.transform.position = restPosition + new Vector3(0f, bob, 0f);
            visualDice.transform.Rotate(new Vector3(20f, 48f, 14f) * Time.deltaTime, Space.World);
        }

        if (Input.GetMouseButtonDown(0) && Camera.main != null)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 100f))
            {
                if (hit.transform == visualDice.transform || hit.transform.IsChildOf(visualDice.transform))
                    OnDiceClicked?.Invoke();
            }
        }
    }

    public void ShowReadyToRoll()
    {
        idleHover = true;
        ShowDice();
        if (visualDice != null)
        {
            visualDice.transform.position = restPosition;
            visualDice.transform.localScale = baseScale;
        }
    }

    public void HideDice()
    {
        idleHover = false;
        SetDiceVisible(false);
    }

    public void ShowDice()
    {
        SetDiceVisible(true);
    }

    public int RollDice()
    {
        if (visualDice == null)
            return -1;
        idleHover = false;
        int randomNumber = UnityEngine.Random.Range(1, 7);
        ShowDice();
        visualDice.transform.position = new Vector3(0f, 0.65f, 0f);
        visualDice.transform.localScale = baseScale;
        visualDice.transform.rotation = Quaternion.Euler(TopFaceRotations[randomNumber - 1]);
        return randomNumber;
    }

    public void RollDiceAnimated(Action<int> onRolled)
    {
        if (isRolling || visualDice == null)
            return;
        StartCoroutine(RollRoutine(onRolled));
    }

    private IEnumerator RollRoutine(Action<int> onRolled)
    {
        isRolling = true;
        idleHover = false;
        ShowDice();

        int result = UnityEngine.Random.Range(1, 7);
        Quaternion topFaceRot = Quaternion.Euler(TopFaceRotations[result - 1]);

        Vector3 startPos = new(-0.5f, 1.5f, -0.4f);
        Vector3 landPos = new(0f, 0.65f, 0f);
        Vector3 spinSpeed = new(820f, 960f, 680f);

        // 1. Toss arc
        float tossDur = 0.40f;
        for (float t = 0f; t < tossDur; t += Time.deltaTime)
        {
            float u = t / tossDur;
            Vector3 p = Vector3.Lerp(startPos, landPos, u);
            p.y += Mathf.Sin(u * Mathf.PI) * 2.4f;
            visualDice.transform.position = p;
            visualDice.transform.Rotate(spinSpeed * Time.deltaTime, Space.World);
            yield return null;
        }

        // 2. Two bounces on the open plaza
        float[] bounceH = { 0.85f, 0.28f };
        float[] bounceD = { 0.22f, 0.16f };
        for (int b = 0; b < bounceH.Length; b++)
        {
            visualDice.transform.localScale = new Vector3(baseScale.x * 1.18f, baseScale.y * 0.80f, baseScale.z * 1.18f);
            yield return null;
            for (float t = 0f; t < bounceD[b]; t += Time.deltaTime)
            {
                float u = t / bounceD[b];
                Vector3 p = landPos;
                p.y += Mathf.Sin(u * Mathf.PI) * bounceH[b];
                visualDice.transform.position = p;
                visualDice.transform.localScale = Vector3.Lerp(visualDice.transform.localScale, baseScale, 12f * Time.deltaTime);
                if (b == 0)
                    visualDice.transform.Rotate(spinSpeed * 0.4f * Time.deltaTime, Space.World);
                else
                    visualDice.transform.rotation = Quaternion.Slerp(visualDice.transform.rotation, topFaceRot, u);
                yield return null;
            }
        }

        // 3. Dramatic zoom & tilt toward camera so the rolled number is huge and unmistakable!
        visualDice.transform.position = landPos;
        visualDice.transform.rotation = topFaceRot;
        Vector3 showcasePos = new(0f, 2.35f, -1.2f);
        Vector3 showcaseScale = baseScale * 2.15f;
        Quaternion showcaseRot = Quaternion.Euler(48f, 0f, 0f) * topFaceRot;

        float zoomDur = 0.26f;
        for (float t = 0f; t < zoomDur; t += Time.deltaTime)
        {
            float u = Mathf.SmoothStep(0f, 1f, t / zoomDur);
            visualDice.transform.position = Vector3.Lerp(landPos, showcasePos, u);
            visualDice.transform.localScale = Vector3.Lerp(baseScale, showcaseScale, u);
            visualDice.transform.rotation = Quaternion.Slerp(topFaceRot, showcaseRot, u);
            yield return null;
        }
        visualDice.transform.position = showcasePos;
        visualDice.transform.localScale = showcaseScale;
        visualDice.transform.rotation = showcaseRot;

        // Hold zoomed result clearly visible
        yield return new WaitForSeconds(0.65f);

        // Shrink back to plaza cleanly
        float shrinkDur = 0.20f;
        for (float t = 0f; t < shrinkDur; t += Time.deltaTime)
        {
            float u = t / shrinkDur;
            visualDice.transform.position = Vector3.Lerp(showcasePos, landPos, u);
            visualDice.transform.localScale = Vector3.Lerp(showcaseScale, baseScale, u);
            visualDice.transform.rotation = Quaternion.Slerp(showcaseRot, topFaceRot, u);
            yield return null;
        }
        visualDice.transform.position = landPos;
        visualDice.transform.localScale = baseScale;
        visualDice.transform.rotation = topFaceRot;

        isRolling = false;
        onRolled?.Invoke(result);
    }

    public void SetDiceVisible(bool isVisible)
    {
        if (visualDice != null)
            visualDice.SetActive(isVisible);
    }
}
