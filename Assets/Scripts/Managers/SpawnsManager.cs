using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;


public class SpawnsManager : MonoBehaviour
{   
    public static SpawnsManager instance;
    #region Players Spawn
    [Header("Players Spawn :")]
    private GameObject _playerPrefab;

    [Tooltip("List Scriptable Objects of Movement Metrics. (0 = Lizard / 1 = DiscoFrog / 2 = FishTank / 3 = Bubbles)")]
    [SerializeField] private List<SO_PlayerMovementMetrics> _listMetrics = new List<SO_PlayerMovementMetrics>();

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

    public void Awake()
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

    private void OnEnable()
    {
        RoundManager.instance.OnRoundStarted.AddListener(SpawnPlayersAndBall);
    }

    private void OnDisable()
    {
        RoundManager.instance.OnRoundStarted.RemoveListener(SpawnPlayersAndBall);
    }

    #region Players
    /// <summary>
    /// Give a new Position Randomly between all spawns in the scene.
    /// </summary>
    public void SpawnPlayersAndBall()
    {
        GameObject ball = GameObject.Instantiate(_Ball, _spawnBall.position, _spawnBall.rotation);

        GameManager.instance.ClearListPlayer();
        List<Transform> tmpListSpawn = _spawnsPlayer;
        foreach (PlayerInfos playerInfos in GameManager.instance.playersInfos)
        {
            GameObject player = GameObject.Instantiate(_playerPrefab);
            SetPlayer(player, playerInfos, ball);
            GameManager.instance.players.Add(player);
            int randomindex = Random.Range(0, tmpListSpawn.Count - 1);
            player.transform.position = tmpListSpawn[randomindex].position;
            player.transform.rotation = tmpListSpawn[randomindex].rotation;
            tmpListSpawn.Remove(tmpListSpawn[randomindex]);
        }
    }

    private void SetPlayer(GameObject player, PlayerInfos playerInfos, GameObject ball)
    {
        player.GetComponentInChildren<PlayerController>().teamTag = playerInfos.team;
        player.GetComponentInChildren<HumanPlayerInput>().gamepadIndex = playerInfos.deviceId;
        switch (playerInfos.character)
        {
            case Character.Lizard:
                player.GetComponentInChildren<PlayerBody>().movementMetrics = _listMetrics[0];
                break;
            case Character.DiscoFrog:
                player.GetComponentInChildren<PlayerBody>().movementMetrics = _listMetrics[1];
                break;
            case Character.FishTank:
                player.GetComponentInChildren<PlayerBody>().movementMetrics = _listMetrics[2];
                break;
            case Character.Bubbles:
                player.GetComponentInChildren<PlayerBody>().movementMetrics = _listMetrics[3];
                break;
        }
        player.GetComponentInChildren<CameraFollow>().ball = ball;
    }
    #endregion

    #region Ball
    /// <summary>
    /// Spawn the ball at the spawn point of the ball.
    /// </summary>
    public void SpawnBall()
    {
    }
    #endregion
}
