using System;
using UnityEngine;

public class DEBUG_PlayerDeviceChanger : MonoBehaviour
{
    public HumanPlayerInput playerInput;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F8))
        {
            playerInput.isGamepad = !playerInput.isGamepad;
        }
    }
}
