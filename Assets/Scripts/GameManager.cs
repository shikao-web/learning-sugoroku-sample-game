using UnityEngine;

public class GameManager : MonoBehaviour
{
    private Dice dice;
    private MovePlayer movePlayer;

    private void Awake()
    {
        dice = FindFirstObjectByType<Dice>();
        movePlayer = FindFirstObjectByType<MovePlayer>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
            RollDiceAndMovePlayer();
        if (Input.GetKeyDown(KeyCode.N))
            dice.SetDiceVisible(false);
    }

    private void RollDiceAndMovePlayer()
    {
        if (dice == null || movePlayer == null)
            return;

        movePlayer.MovePlayerMethod(dice.RollDice());
    }
}
