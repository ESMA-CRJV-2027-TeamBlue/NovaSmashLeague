using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public List<GameObject> players = new List<GameObject>();
    public List<PlayerInfos> playersInfos = new List<PlayerInfos>();
    public static GameManager instance;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if(instance != this)
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        PlayerController.AnyPlayerDied.AddListener(CheckPlayersLeft);
    }

    private void OnDisable()
    {
        PlayerController.AnyPlayerDied.RemoveListener(CheckPlayersLeft);
    }

    public void AddNewPlayer(Character character, Team team, int deviceID)
    {
        playersInfos.Add(new PlayerInfos(team, deviceID, character));
    }

    public void ClearListPlayer()
    {
        foreach (GameObject player in players)
        {
            Destroy(player);
        }
        players.Clear();
    }

    public void CheckPlayersLeft()
    {
        bool teamAIsAlive = false;
        bool teamBIsAlive = false;
        foreach (GameObject player in players)
        {
            if (player.GetComponent<HealthComponent>().isAlive == false)
            {
                Team playerTeamTag = player.GetComponentInChildren<PlayerController>().teamTag;
                if (playerTeamTag == Team.TeamA)
                {
                    teamAIsAlive = true;

                }
                else if (playerTeamTag == Team.TeamB)
                {
                    teamBIsAlive = true;
                }
            }
        }
        if (!teamAIsAlive || !teamBIsAlive)
        {
            Team winningTeam = Team.Neutral;
            // print Lose or win on player's screen
            //StartCoroutine(DelayEndRound());
            if (teamAIsAlive)
            {
                winningTeam = Team.TeamA;
            }
            else if (teamBIsAlive)
            {
                winningTeam = Team.TeamB;
            }
            RoundManager.instance.EndRound(winningTeam);
        }
    }
}
