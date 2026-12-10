using System.Collections.Generic;
using UnityEngine;


public class SpawnsManager : MonoBehaviour
{   
    #region Players Spawn
    [Header("Players Spawn :")]
    private List<GameObject> _players = new List<GameObject>();

    [Tooltip("List of Spawning points of Players.")]
    [SerializeField] private List<Transform> _spawnsPlayer;
    #endregion

    #region Ball Spawn
    [Header("Ball Spawn :")]
    [Tooltip("Ball GameObject.")]
    [SerializeField] private GameObject _Ball;
    [Tooltip("Spawning Point of the Ball.")]
    [SerializeField] private Transform _spawnBall;
    #endregion

    #region Players
    /// <summary>
    /// Give a new Position Randomly between all spawns in the scene.
    /// </summary>
    public void SpawnPlayers()
    {
        GameObject.FindGameObjectsWithTag("PlayerParent", _players);
        List<Transform> tmpListSpawn = _spawnsPlayer;
        foreach (GameObject player in _players)
        {
            int randomindex = Random.Range(0, tmpListSpawn.Count-1);
            player.transform.position = tmpListSpawn[randomindex].position;
            player.transform.rotation = tmpListSpawn[randomindex].rotation;
            tmpListSpawn.Remove(tmpListSpawn[randomindex]);
        }
    }
    #endregion

    #region Ball
    /// <summary>
    /// Spawn the ball at the spawn point of the ball.
    /// </summary>
    public void SpawnBall()
    {
        GameObject.Instantiate(_Ball, _spawnBall.position, _spawnBall.rotation);
    }
    #endregion
}
