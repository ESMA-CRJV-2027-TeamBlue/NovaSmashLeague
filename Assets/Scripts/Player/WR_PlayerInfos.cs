using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;

public class WR_PlayerInfos : MonoBehaviour
{
    private int _deviceId;
    private SO_PlayerMovementMetrics _character;

    /// <summary>
    /// Actualize player's informations set in parameters.
    /// </summary>
    /// <param name="newDeviceId">New player's controller index.</param>
    /// <param name="newCharacter">New player's character's metrics.</param>
    public void SetNewPlayerInfos(int newDeviceId, SO_PlayerMovementMetrics newCharacter)
    {
        _deviceId = newDeviceId;
        _character = newCharacter;
        LoadCharacterInfos();
    }

    /// <summary>
    /// Set visual character's informations from the scriptable object character.
    /// </summary>
    private void LoadCharacterInfos()
    {
        gameObject.GetComponent<PlayerBody>().movementMetrics = _character;
        gameObject.GetComponent<HumanPlayerInput>().gamepadIndex = _deviceId;
        if (Gamepad.all[_deviceId] != null)
        {
            gameObject.GetComponent<HumanPlayerInput>().isGamepad = true;
        }
    }
}
    