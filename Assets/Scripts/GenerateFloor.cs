using System.Collections.Generic;
using UnityEngine;

public class GenerateFloor : MonoBehaviour
{
    public int max_floor_size = 10;
    public GameObject floor_object;

    private void Start()
    {
        Vector2Int[] loop =
        {
            new(0, 0), new(1, 0), new(2, 0), new(3, 0), new(3, -1),
            new(3, -2), new(2, -2), new(1, -2), new(0, -2), new(0, -1)
        };
        var floorNumbers = new List<Spiral.FloorNumber>();
        for (int index = 0; index < loop.Length; index++)
        {
            Vector2Int point = loop[index];
            floorNumbers.Add(new Spiral.FloorNumber { x = point.x, z = point.y, floor_num = index + 1 });
        }

        foreach (Spiral.FloorNumber floor in floorNumbers)
        {
            Vector3 position = new Vector3(floor.x, 0f, floor.z);
            Instantiate(floor_object, position, Quaternion.identity);
        }

        MovePlayer mover = FindFirstObjectByType<MovePlayer>();
        if (mover != null)
            mover.SetFloorNumbers(floorNumbers);

    }
}
