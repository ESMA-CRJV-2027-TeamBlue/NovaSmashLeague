using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class DEBUG_PlayerDeviceChanger : MonoBehaviour
{
    public HumanPlayerInput playerInput;

    void Start()
    {
        if (Gamepad.all.Count == 1)
        {
            playerInput.isGamepad = true;
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F8))
        {
            if (Gamepad.all.Count > 0)
            {
                playerInput.isGamepad = !playerInput.isGamepad;
                Debug.Log("Device changed to " + (playerInput.isGamepad ? $"controller {playerInput.gamepadIndex}" : "keyboard and mouse"));
            }
            //else if (Gamepad.all.Count == 0)
            //{
            //    playerInput.isGamepad = false;
            //    Debug.Log("No GamePad is Connected");
            //}
        }

        if (Gamepad.all.Count == 0)
        {
            playerInput.isGamepad = false;
        }
    }
}
