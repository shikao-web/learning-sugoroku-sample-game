using UnityEngine;

public class GameManager : MonoBehaviour
{
    private Dice dice;
    private MovePlayer movePlayer;
    private int dice_value;
    private int space_key_toggle = 0;

    private void Awake()
    {
        dice = FindFirstObjectByType<Dice>();
        movePlayer = FindFirstObjectByType<MovePlayer>();
    }

    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Space))
            return;

        switch (space_key_toggle)
        {
            case 0:
                Debug.Log("Game Started");
                space_key_toggle = 1;
                break;

            case 1:
                dice_value = dice.RollDice();
                space_key_toggle = 2;
                break;

            case 2:
                movePlayer.MovePlayerMethod(dice_value);
                space_key_toggle = 3;
                break;
            case 3:
                dice.SetDiceVisible(false);
                space_key_toggle = 1;
                break;
        }
    }
}
