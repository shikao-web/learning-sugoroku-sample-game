using System.Collections.Generic;
using UnityEngine;

public class GenerateFloor : MonoBehaviour
{
    public int max_floor_size = 10;
    public GameObject floor_object;

    private TownBoardBuilder townBuilder;

    public TownBoardBuilder TownBuilder => townBuilder;

    private void Start()
    {
        int count = Mathf.Max(1, max_floor_size);
        townBuilder = GetComponent<TownBoardBuilder>();
        if (townBuilder == null)
            townBuilder = gameObject.AddComponent<TownBoardBuilder>();

        townBuilder.BuildTown(count);

        var floorNumbers = new List<Spiral.FloorNumber>(count);
        for (int index = 0; index < count; index++)
        {
            Vector3 p = townBuilder.GetTilePosition(index + 1);
            floorNumbers.Add(new Spiral.FloorNumber
            {
                x = Mathf.RoundToInt(p.x),
                z = Mathf.RoundToInt(p.z),
                floor_num = index + 1
            });
        }

        MovePlayer mover = FindFirstObjectByType<MovePlayer>();
        if (mover != null)
        {
            mover.SetTownBoard(townBuilder);
            mover.SetFloorNumbers(floorNumbers);
        }
    }
}
