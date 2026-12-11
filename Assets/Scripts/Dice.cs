
using UnityEngine;

public class Dice : MonoBehaviour
{
    [SerializeField]
    private GameObject dice_object;

    private GameObject diceCanvas;

    // 各出目に対応する回転角度
    private static readonly Vector3[] DiceRotations =
    {
        new Vector3(40.0f, 0.0f, 0.0f),     // Face 1
        new Vector3(0.0f, 90.0f, 40.0f),   // Face 2
        new Vector3(-40.0f, 0.0f, 0.0f),    // Face 3
        new Vector3(140.0f, 0.0f, 0.0f),    // Face 4
        new Vector3(0.0f, -90.0f, -40.0f),  // Face 5
        new Vector3(-40.0f, -180.0f, 0.0f)  // Face 6
    };

    private void Start()
    {
        if (dice_object == null)
        {
            Debug.LogError("Dice Object is not assigned.");
            return;
        }

        Transform canvasTransform = dice_object.transform.Find("Canvas");

        if (canvasTransform == null)
        {
            Debug.LogError("Canvas was not found.");
            return;
        }

        diceCanvas = canvasTransform.gameObject;

        HideDice();
    }

    // サイコロを非表示にする
    public void HideDice()
    {
        SetDiceVisible(false);
    }

    // サイコロを表示する
    public void ShowDice()
    {
        SetDiceVisible(true);
    }

    // サイコロを振る
    public int RollDice()
    {
        if (dice_object == null || diceCanvas == null)
        {
            Debug.LogError("Dice is not initialized.");
            return -1;
        }

        // 1～6の乱数を生成
        int randomNumber = Random.Range(1, 7);

        // Canvasを表示
        ShowDice();

        // 出目に対応する回転を適用
        dice_object.transform.rotation = Quaternion.Euler(DiceRotations[randomNumber - 1]);

        return randomNumber;
    }

    public void SetDiceVisible(bool isVisible)
    {
        if (diceCanvas != null)
        {
            diceCanvas.SetActive(isVisible);
        }

        if (dice_object != null)
        {
            dice_object.SetActive(isVisible);
        }
    }
}
