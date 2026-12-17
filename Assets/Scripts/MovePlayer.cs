using System.Collections.Generic;
using UnityEngine;

public class MovePlayer : MonoBehaviour
{
    public GameObject player_object;

    private readonly Dictionary<int, Spiral.FloorNumber> floorsByNumber =
        new Dictionary<int, Spiral.FloorNumber>();
    private int currentFloorNumber;

    public void SetFloorNumbers(List<Spiral.FloorNumber> floors)
    {
        floorsByNumber.Clear();
        foreach (Spiral.FloorNumber floor in floors)
            floorsByNumber[floor.floor_num] = floor;
        ResetPosition();
    }

    public void ResetPosition()
    {
        currentFloorNumber = 1;
        MovePlayerMethod(0);
    }

    public int MovePlayerMethod(int steps)
    {
        if (player_object == null || floorsByNumber.Count == 0)
            return 0;

        currentFloorNumber = (currentFloorNumber - 1 + steps) % floorsByNumber.Count + 1;
        if (!floorsByNumber.TryGetValue(currentFloorNumber, out Spiral.FloorNumber floor))
            return 0;

        player_object.transform.position = new Vector3(floor.x, 0.5f, floor.z);
        return currentFloorNumber;
    }
}
