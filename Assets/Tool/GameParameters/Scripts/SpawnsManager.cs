using System.Collections.Generic;
using UnityEngine;


public class SpawnsManager : MonoBehaviour
{
    #region Players Spawn
    [Header("Players Spawn :")]
    private List<GameObject> _players = new List<GameObject>();
    [Tooltip("Camera prefab")]
    [SerializeField] private GameObject _camera;
    [Tooltip("List of Spawning points fo Players.")]
    [SerializeField] private List<Transform> _spawnsPlayer;
    private const int _maxNumPlayers = 4;
    #endregion

    #region Ball Spawn
    [Header("Ball Spawn :")]
    [Tooltip("Ball Gameobject.")]
    [SerializeField] private GameObject _Ball;
    [Tooltip("Spawning Point of the Ball.")]
    [SerializeField] private Transform _spawnBall;
    #endregion

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        FindPlayers();
        SpawnPlayers();
        SpawnBall();
        SpawnCamera();
    }

    private void SpawnCamera()
    {
        GameObject camera = GameObject.Instantiate(_camera, _spawnsPlayer[0].position, _spawnsPlayer[0].rotation);
        if (TryGetComponent<CameraFollow>(out CameraFollow cameraFollow) && TryGetComponent<PlayerController>(out PlayerController playerController) && TryGetComponent<BallBody>(out BallBody ballBody))
        {
            cameraFollow._ball = ballBody.gameObject;
            cameraFollow._player = playerController.gameObject.transform;
            playerController.pivot = camera.transform;
        }
    }

    #region Players
    /// <summary>
    /// Find all the players playing into the scene
    /// </summary>
    private void FindPlayers()
    {
        for (int i = 1; i < _maxNumPlayers + 1; i++)
        {
            string tag = "Player " + i.ToString();
            GameObject player = GameObject.FindWithTag(tag); 
            if (player != null)
            {
                _players.Add(player);
            }
        }
    }

    /// <summary>
    /// Give a new Position Randomly between all spawns in the scene.
    /// </summary>
    private void SpawnPlayers()
    {
        List<Transform> tmpListSpawn = _spawnsPlayer;
        foreach (GameObject player in _players)
        {
            int randomindex = Random.Range(0, tmpListSpawn.Count);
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
    private void SpawnBall()
    {
        GameObject.Instantiate(_Ball, _spawnBall.position, _spawnBall.rotation);
    }
    #endregion
}
