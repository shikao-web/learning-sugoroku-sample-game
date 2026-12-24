using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovePlayer : MonoBehaviour
{
    public GameObject player_object;

    private readonly Dictionary<int, Spiral.FloorNumber> floorsByNumber =
        new Dictionary<int, Spiral.FloorNumber>();
    private TownBoardBuilder townBoard;
    private int currentFloorNumber = 1;
    private bool isMoving;
    private bool decorated;
    private Vector3 baseScale = Vector3.one;

    public bool IsMoving => isMoving;
    public Vector3 CurrentWorldPosition => player_object != null ? player_object.transform.position : Vector3.zero;

    public void SetTownBoard(TownBoardBuilder board)
    {
        townBoard = board;
    }

    public void SetFloorNumbers(List<Spiral.FloorNumber> floors)
    {
        floorsByNumber.Clear();
        foreach (Spiral.FloorNumber floor in floors)
            floorsByNumber[floor.floor_num] = floor;
        DecoratePlayerPawn();
        ResetPosition();
    }

    public void ResetPosition()
    {
        StopAllCoroutines();
        isMoving = false;
        currentFloorNumber = 1;
        PlaceAtFloor(currentFloorNumber);
        if (townBoard != null)
            townBoard.SetActiveSquare(currentFloorNumber);
    }

    public int MovePlayerMethod(int steps)
    {
        if (player_object == null || floorsByNumber.Count == 0)
            return 0;

        currentFloorNumber = (currentFloorNumber - 1 + steps) % floorsByNumber.Count + 1;
        PlaceAtFloor(currentFloorNumber);
        if (townBoard != null)
            townBoard.SetActiveSquare(currentFloorNumber);
        return currentFloorNumber;
    }

    public void MovePlayerAnimated(int steps, Action onStep, Action<int> onComplete)
    {
        if (player_object == null || floorsByNumber.Count == 0)
        {
            onComplete?.Invoke(0);
            return;
        }
        StartCoroutine(HopRoutine(steps, onStep, onComplete));
    }

    public void PlayCelebrateAnimation()
    {
        if (player_object != null && !isMoving)
            StartCoroutine(CelebrateRoutine());
    }

    public void PlayOopsAnimation()
    {
        if (player_object != null && !isMoving)
            StartCoroutine(OopsRoutine());
    }

    private Vector3 GetFloorWorldPos(int floorNumber)
    {
        if (townBoard != null)
        {
            Vector3 p = townBoard.GetTilePosition(floorNumber);
            return new Vector3(p.x, 0.55f, p.z);
        }
        if (floorsByNumber.TryGetValue(floorNumber, out Spiral.FloorNumber floor))
            return new Vector3(floor.x, 0.55f, floor.z);
        return new Vector3(0f, 0.55f, 0f);
    }

    private void PlaceAtFloor(int floorNumber)
    {
        if (player_object == null) return;
        player_object.transform.position = GetFloorWorldPos(floorNumber);
        player_object.transform.localScale = baseScale;
    }

    private IEnumerator HopRoutine(int steps, Action onStep, Action<int> onComplete)
    {
        isMoving = true;
        int total = floorsByNumber.Count;

        for (int s = 0; s < steps; s++)
        {
            Vector3 from = GetFloorWorldPos(currentFloorNumber);
            currentFloorNumber = currentFloorNumber % total + 1;
            Vector3 to = GetFloorWorldPos(currentFloorNumber);

            Vector3 dir = to - from;
            dir.y = 0f;
            Quaternion targetRot = dir.sqrMagnitude > 0.001f
                ? Quaternion.LookRotation(dir.normalized, Vector3.up)
                : player_object.transform.rotation;

            float hopDur = 0.24f;
            for (float t = 0f; t < hopDur; t += Time.deltaTime)
            {
                float u = t / hopDur;
                Vector3 p = Vector3.Lerp(from, to, u);
                p.y += Mathf.Sin(u * Mathf.PI) * 0.9f;
                player_object.transform.position = p;
                player_object.transform.rotation = Quaternion.Slerp(player_object.transform.rotation, targetRot, 14f * Time.deltaTime);
                float stretch = 1f + Mathf.Sin(u * Mathf.PI) * 0.16f;
                player_object.transform.localScale = new Vector3(baseScale.x / Mathf.Sqrt(stretch), baseScale.y * stretch, baseScale.z / Mathf.Sqrt(stretch));
                yield return null;
            }

            player_object.transform.position = to;
            player_object.transform.localScale = new Vector3(baseScale.x * 1.18f, baseScale.y * 0.82f, baseScale.z * 1.18f);
            if (townBoard != null)
                townBoard.SetActiveSquare(currentFloorNumber);
            onStep?.Invoke();

            float recoverDur = 0.07f;
            for (float t = 0f; t < recoverDur; t += Time.deltaTime)
            {
                player_object.transform.localScale = Vector3.Lerp(player_object.transform.localScale, baseScale, 18f * Time.deltaTime);
                yield return null;
            }
            player_object.transform.localScale = baseScale;
        }

        isMoving = false;
        onComplete?.Invoke(currentFloorNumber);
    }

    private IEnumerator CelebrateRoutine()
    {
        Vector3 origin = player_object.transform.position;
        for (int j = 0; j < 2; j++)
        {
            float dur = 0.22f;
            for (float t = 0f; t < dur; t += Time.deltaTime)
            {
                float u = t / dur;
                player_object.transform.position = origin + new Vector3(0f, Mathf.Sin(u * Mathf.PI) * 0.65f, 0f);
                player_object.transform.Rotate(Vector3.up, 360f * Time.deltaTime / dur, Space.World);
                yield return null;
            }
        }
        player_object.transform.position = origin;
    }

    private IEnumerator OopsRoutine()
    {
        Vector3 origin = player_object.transform.position;
        float dur = 0.32f;
        for (float t = 0f; t < dur; t += Time.deltaTime)
        {
            float u = t / dur;
            float shake = Mathf.Sin(u * Mathf.PI * 6f) * 0.14f * (1f - u);
            player_object.transform.position = origin + new Vector3(shake, 0f, 0f);
            yield return null;
        }
        player_object.transform.position = origin;
    }

    private void DecoratePlayerPawn()
    {
        if (decorated || player_object == null)
            return;
        decorated = true;
        baseScale = player_object.transform.localScale;
        if (baseScale.sqrMagnitude < 0.01f)
            baseScale = Vector3.one;

        Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        Renderer bodyRend = player_object.GetComponent<Renderer>();
        if (bodyRend != null)
            bodyRend.material = new Material(shader) { color = new Color(0.20f, 0.62f, 0.96f) };

        // Cute head + safety helmet
        GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        head.name = "PawnHead";
        head.transform.SetParent(player_object.transform, false);
        head.transform.localPosition = new Vector3(0f, 0.72f, 0f);
        head.transform.localScale = new Vector3(0.68f, 0.68f, 0.68f);
        Destroy(head.GetComponent<Collider>());
        head.GetComponent<Renderer>().material = new Material(shader) { color = new Color(1f, 0.88f, 0.76f) };

        GameObject helmet = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        helmet.name = "SafetyHelmet";
        helmet.transform.SetParent(player_object.transform, false);
        helmet.transform.localPosition = new Vector3(0f, 0.90f, 0f);
        helmet.transform.localScale = new Vector3(0.76f, 0.44f, 0.76f);
        Destroy(helmet.GetComponent<Collider>());
        helmet.GetComponent<Renderer>().material = new Material(shader) { color = new Color(1f, 0.82f, 0.18f) };
    }
}
