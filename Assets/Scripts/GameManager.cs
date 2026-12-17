using UnityEngine;

public class GameManager : MonoBehaviour
{
    private LogSender log_sender = new LogSender();
    private Dice dice;
    private MovePlayer movePlayer;
    private int dice_value;
    private int space_key_toggle = 0;
    private string anonymous_id = Hash128.Compute(
            $"datetime_{System.DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ")}__uuid_{System.Guid.NewGuid()}"
        ).ToString();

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
                Debug.Log("Game Continued");
                log_sender.gameplay_log(anonymous_id, 1, 0.5f, 10.0f); // 仮のログを送信
                space_key_toggle = 4;
                break;
            case 4:
                dice.SetDiceVisible(false);
                space_key_toggle = 1;
                break;
        }
    }
}
