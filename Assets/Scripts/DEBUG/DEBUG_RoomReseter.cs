using UnityEngine;

public class DEBUG_RoomReseter : MonoBehaviour
{
    private PlayerBody _playerBody;
    private Vector3 _playerSpawnPosition;
    private BallBody _ballBody;
    private Vector3 _ballSpawnPosition;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _playerBody = FindAnyObjectByType<PlayerBody>();
        _playerSpawnPosition = _playerBody.transform.position;
        _ballBody = FindAnyObjectByType<BallBody>();
        _ballSpawnPosition = _ballBody.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F10))
        {
            _playerBody.HardReset(_playerSpawnPosition);
        }
        else if (Input.GetKeyDown(KeyCode.F11))
        {
            _ballBody.HardReset(_ballSpawnPosition);
        }
        else if (Input.GetKeyDown(KeyCode.F12))
        {
            _playerBody.HardReset(_playerSpawnPosition);
            _ballBody.HardReset(_ballSpawnPosition);
        }
    }
}
