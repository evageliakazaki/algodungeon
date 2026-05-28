using UnityEngine;
using AlgoDungeon.Core;

public class PlayerFootstepAudio : MonoBehaviour
{
    [SerializeField] private float stepInterval = 0.42f;

    private float stepTimer;

    private void Update()
    {
        bool isTryingToMove =
            Input.GetKey(KeyCode.W) ||
            Input.GetKey(KeyCode.A) ||
            Input.GetKey(KeyCode.S) ||
            Input.GetKey(KeyCode.D) ||
            Input.GetKey(KeyCode.UpArrow) ||
            Input.GetKey(KeyCode.DownArrow) ||
            Input.GetKey(KeyCode.LeftArrow) ||
            Input.GetKey(KeyCode.RightArrow);

        if (!isTryingToMove)
        {
            stepTimer = 0f;
            return;
        }

        stepTimer -= Time.deltaTime;

        if (stepTimer <= 0f)
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayFootstep();

            stepTimer = stepInterval;
        }
    }
}