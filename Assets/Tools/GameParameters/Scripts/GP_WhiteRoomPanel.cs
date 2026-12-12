using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GP_WhiteRoomPanel : MonoBehaviour
{
    #region UI Items
    [Header("UI Items :")]
    [Tooltip("Text Player + Number Element.")]
    [SerializeField] private TextMeshProUGUI _text;
    [Tooltip("Dropdown Selection Device Element.")]
    [SerializeField] private TMP_Dropdown _dropdownSelectDevice;
    [Tooltip("Dropdown Selection Character Element.")]
    [SerializeField] private TMP_Dropdown _dropdownSelectCharacter;
    [Tooltip("Dropdown Selection Team Element.")]
    [SerializeField] private TMP_Dropdown _dropdownSelectTeam;
    #endregion

    #region Gameplay Items
    [Header("Gameplay Items :")]
    [Tooltip("List of playable characters.")]
    [SerializeField] private List<Character> _characters;
    [Tooltip("List of playable teams.")]
    [SerializeField] private List<Team> _teams;
    private Dictionary<string, int> _devicesNameToIndex = new Dictionary<string, int>();
    #endregion

    #region Initialisation UI/player
    void OnEnable()
    {
        InitDropDowns();
    }

    /// <summary>
    /// Call all the initialisation functions
    /// </summary>
    public void InitDropDowns()
    {
        InitDropdownSelectDevicesOptions();
        InitDropdownSelectCharacterOptions();
        InitDropdownSelectTeamOptions();
    }

    /// <summary>
    /// Instanciate the new player, if he is playing, and setting all the infos needed
    /// </summary>
    public void TransferDataToPlayer()
    {
        GameManager.instance.playersInfos.Add(new PlayerInfos(GetNewTeam(), GetNewDeviceId(), GetNewCharacter()));
    }
    #endregion

    #region Dropdown Select Device
    /// <summary>
    /// Initialise the UI Dropdown of selection Device options, with all devices connected.
    /// </summary>
    private void InitDropdownSelectDevicesOptions()
    {
        List<string> textsOptions = new List<string>();
        int gamepadIndex = 1;
        int keyboardIndex = 1;
        _devicesNameToIndex.Clear();

        for (int i = 0; i < InputSystem.devices.Count; i++)
        {
            if (InputSystem.devices[i].device is Gamepad)
            {
                textsOptions.Add("Gamepad " + gamepadIndex);
                _devicesNameToIndex.Add(("Gamepad " + gamepadIndex), i);
                gamepadIndex++;
            }
            else if (InputSystem.devices[i].device is Keyboard)
            {
                textsOptions.Add("Keyboard " + keyboardIndex);
                _devicesNameToIndex.Add(("Keyboard " + keyboardIndex), i);
                keyboardIndex++;
            }
        }

        _dropdownSelectDevice.ClearOptions();
        _dropdownSelectDevice.AddOptions(textsOptions);
    }

    /// <summary>
    /// Get the Device Id of the selected device.
    /// </summary>
    /// <returns>Return -1 if null or the correct Index of the device.</returns>
    private int GetNewDeviceId()
    {
        if (_devicesNameToIndex.TryGetValue(_dropdownSelectDevice.captionText.text, out int indexCurretnDevices))
        {
            return indexCurretnDevices;
        }
        else
        {
            return -1;
        }
    }

    /// <summary>
    /// Active feedbacks when changes of device.
    /// </summary>
    public void FeedBackSelectionDevice()
    {
        if (_devicesNameToIndex.TryGetValue(_dropdownSelectDevice.captionText.text, out int indexCurretnDevices))
        {
            Gamepad gamepad = InputSystem.devices[indexCurretnDevices] as Gamepad;
            if (gamepad != null)
            {
                StartCoroutine(VibrateGamepad(gamepad));
            }
        }
    }

    /// <summary>
    /// Coroutine that makes vibrate the gamepad.
    /// </summary>
    /// <param name="gamepad">gamepad to make vibrate</param>
    /// <returns>None</returns>
    private IEnumerator VibrateGamepad(Gamepad gamepad)
    {
        gamepad.SetMotorSpeeds(0.5f, 0.5f);
        yield return new WaitForSeconds(0.5f);
        gamepad.ResetHaptics();
    }

    #endregion

    #region Dropdown Select Character
    /// <summary>
    /// Initialise the UI Dropdown of selection characters.
    /// </summary>
    private void InitDropdownSelectCharacterOptions()
    {
        List<string> textsOptions = new List<string>();
        foreach (Character character in _characters)
        {
            textsOptions.Add(character.ToString());
        }
        _dropdownSelectCharacter.ClearOptions();
        _dropdownSelectCharacter.AddOptions(textsOptions);
    }

    /// <summary>
    /// Get the Character selected.
    /// </summary>
    /// <returns>Return Bubbles by default or the character selected.</returns>
    private Character GetNewCharacter()
    {
        foreach (Character character in _characters)
        {
            if(character.ToString() == _dropdownSelectTeam.captionText.text)
            {
                return character;
            }
        }
        return Character.Bubbles;
    }

    #endregion

    #region Team
    /// <summary>
    /// Initialise the UI Dropdown of selection teams.
    /// </summary>
    private void InitDropdownSelectTeamOptions()
    {
        List<string> textsOptions = new List<string>();
        foreach (Team team in _teams)
        {
            textsOptions.Add(team.ToString());
        }
        _dropdownSelectTeam.ClearOptions();
        _dropdownSelectTeam.AddOptions(textsOptions);
    }

    /// <summary>
    /// Get the Team selected.
    /// </summary>
    /// <returns>Return Neutral by default or the Team selected.</returns>
    private Team GetNewTeam()
    {
        foreach (Team team in _teams)
        {
            if (team.ToString() == _dropdownSelectTeam.captionText.text)
            {
                return team;
            }
        }
        return Team.Neutral;
    }
    #endregion
}
