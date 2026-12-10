using UnityEngine;

public class GenerateFloor : GameManager
{
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        string[] floor_map = new Spiral().Draw(max_floor_size);
        
        int floor_position_x = -1 * max_floor_size;
        int floor_position_z = -1 * max_floor_size;
        
        
        foreach (string row in floor_map)
        {
            foreach (char c in row)
            {
                if (c == '#')
                {
                    Vector3 floor_position = new Vector3(floor_position_x * 1.0f, 0.0f, floor_position_z * 1.0f);
                    Quaternion floor_rotation = Quaternion.identity;
                    Instantiate(floor_object, floor_position, floor_rotation);
                }
                floor_position_x++;
            }
            floor_position_z++;
            floor_position_x = -1 * max_floor_size;
        }
        Debug.Log("Floor generated");
    }
}
