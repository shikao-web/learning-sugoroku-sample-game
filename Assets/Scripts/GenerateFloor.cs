using System.Collections.Generic;
using UnityEngine;

public class GenerateFloor : MonoBehaviour
{
    public int max_floor_size = 10;
    public GameObject floor_object;

    private void Start()
    {
        Spiral spiral = new Spiral();
        string[] floorMap = spiral.Draw(max_floor_size);
        List<Spiral.FloorNumber> floorNumbers = spiral.GetFloorNumbers();

        foreach (Spiral.FloorNumber floor in floorNumbers)
        {
            Vector3 position = new Vector3(floor.x, 0f, floor.z);
            Instantiate(floor_object, position, Quaternion.identity);
        }

        MovePlayer mover = FindFirstObjectByType<MovePlayer>();
        if (mover != null)
            mover.SetFloorNumbers(floorNumbers);

        Debug.Log($"Floor generated ({floorMap.Length} rows, {floorNumbers.Count} spaces)");
    }
}
