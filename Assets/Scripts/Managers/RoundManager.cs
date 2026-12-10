using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class RoundManager : MonoBehaviour
{

    private List<GameObject> _players;

    #region Events
    public UnityEvent OnRoundStarted;
    public UnityEvent OnRoundEnded;
    #endregion

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        OnRoundStarted.Invoke();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void CheckPlayersLeft()
    {
        GameObject.FindGameObjectsWithTag("Player", _players);
        bool teamAAlive = false;
        bool teamBAlive = false;
        foreach (GameObject player in _players)
        {
            /*
            if (player.GetComponent<PlayerHealthController>().isDead == false) //correct with last merge of Nicolas
            {
                Team playerTeamTag = player.GetComponent<PlayerController>().playerTeam;
                if (playerTeamTag == Team.TeamA)
                {
                    teamAAlive = true;

                }
                else if (playerTeamTag == Team.TeamB)
                {
                    teamBAlive = true;
                }
            }
            */
        }
    }
}

// Too ADD !
// Player Death() :
// ...
//GameObject.FindWithTag("RoundManager").CheckPlayersLeft();