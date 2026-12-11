using UnityEngine;

public class PlayerInfos
{
    public Team team;
    public int deviceId;
    public Character character;

    public PlayerInfos(Team team, int deviceId, Character character)
    {
        this.team = team;
        this.deviceId = deviceId;
        this.character = character;
    }
}
