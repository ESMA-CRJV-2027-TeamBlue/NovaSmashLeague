using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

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
        if (!teamBAlive || !teamBAlive)
        {
            // print Lose or win on player's screen
            StartCoroutine(DelayEndRound());
        }
    }

    private IEnumerator DelayEndRound()
    {
        yield return new WaitForSeconds(5);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}

// Too ADD !
// Player Death() :
// ...
//GameObject.FindWithTag("RoundManager").CheckPlayersLeft();