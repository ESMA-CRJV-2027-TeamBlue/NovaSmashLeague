using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class RoundManager : MonoBehaviour
{
    public static RoundManager instance;

    #region Events
    public UnityEvent OnRoundStarted;
    public UnityEvent OnRoundEnded;
    #endregion

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        OnRoundStarted?.Invoke();
    }

    private IEnumerator DelayEndRound()
    {
        yield return new WaitForSeconds(5);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Instantiate Player

    public void EndRound(Team winningTeam)
    {
        OnRoundEnded?.Invoke();
    }
}

// Too ADD !
// Player Death() :
// ...
//GameObject.FindWithTag("RoundManager").CheckPlayersLeft();