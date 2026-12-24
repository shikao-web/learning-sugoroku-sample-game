using UnityEngine;

public class SugorokuCamera : MonoBehaviour
{
    private MovePlayer mover;
    private Dice dice;
    private Vector3 smoothTarget = Vector3.zero;

    public void Initialize(MovePlayer targetMover, Dice targetDice)
    {
        mover = targetMover;
        dice = targetDice;
    }

    private void LateUpdate()
    {
        Vector3 desiredFocus = Vector3.zero;
        float distance = 14.5f;
        float height = 10.2f;

        if (dice != null && dice.IsRolling)
        {
            desiredFocus = new Vector3(0f, 1.0f, 0f);
            distance = 11.5f;
            height = 8.4f;
        }
        else if (mover != null)
        {
            desiredFocus = Vector3.Lerp(Vector3.zero, mover.CurrentWorldPosition, 0.42f);
            distance = mover.IsMoving ? 12.2f : 14.0f;
            height = mover.IsMoving ? 8.8f : 10.0f;
        }

        // Offset slightly left so the 3D board sits comfortably on the right side of the left UI panel
        desiredFocus += new Vector3(-2.6f, 0f, 0f);
        smoothTarget = Vector3.Lerp(smoothTarget, desiredFocus, 4.5f * Time.deltaTime);

        Vector3 desiredPos = smoothTarget + new Vector3(0f, height, -distance);
        transform.position = Vector3.Lerp(transform.position, desiredPos, 4.5f * Time.deltaTime);
        transform.LookAt(smoothTarget + new Vector3(0f, 0.4f, 0f));
    }
}
