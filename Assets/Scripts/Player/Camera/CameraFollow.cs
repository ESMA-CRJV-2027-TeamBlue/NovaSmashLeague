using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    #region Components
    [Header("Components needed :")]
    [Tooltip("Ball gameObject.")]
    public GameObject _ball;
    private BallBody _ballBody;
    [Tooltip("Player gameObject's transform.")]
    public Transform _player;
    [Tooltip("Camera Pivot On player gameObject's transform.")]
    [SerializeField] private Transform _pivotOnPlayer;
    [Tooltip("Camera Pivot Offset from player gameObject's transform.")]
    [SerializeField] private Transform _pivotOffset;
    private Camera _camera;
    #endregion

    #region Parameters
    [Tooltip("ScriptableObject CameraParameters.")]
    [SerializeField] private SO_CameraParameters _cameraParameters;
    #endregion

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _ballBody = _ball.GetComponent<BallBody>();
        _camera = gameObject.GetComponent<Camera>();
    }

    // Update is called once per frame
    void Update()
    {
        ApexFollow();
        RotationY();
        PivotFollow();
    }

    /// <summary>
    /// Move the camera first pivot on the player.
    /// </summary>
    private void PivotFollow()
    {
        _pivotOnPlayer.transform.position = Vector3.Lerp(_pivotOnPlayer.transform.position, _player.transform.position, 10f * Time.deltaTime);
    }

    /// <summary>
    /// Rotate the camera pivot on Y, to follow the ball horizontaly.
    /// </summary>
    private void RotationY()
    {
        Vector3 direction = _ball.transform.position - _pivotOnPlayer.transform.position;
        direction.y = 0f;
        Quaternion TargetRotation = Quaternion.LookRotation(direction);
        Quaternion rotation = Quaternion.Lerp(_pivotOnPlayer.rotation, TargetRotation, Mathf.Lerp(_cameraParameters.dampingRotationFollow, _cameraParameters.dampingRotationFollow * 10, 1 - _ballBody.currentSpeedIndex / 10f) * Time.deltaTime);
        _pivotOnPlayer.eulerAngles = new Vector3(_pivotOnPlayer.localEulerAngles.x, rotation.eulerAngles.y, 0f);
    }

    /// <summary>
    /// Calculate the camera rotation x value, from the hight of the character in the arena.
    /// </summary>
    /// <returns>Max camera rotation X value (float).</returns>
    private float ComputeMaxXAngleForHeight()
    {
        float percent = _player.position.y / (_cameraParameters.maxPositionYInArena - _cameraParameters.minPositionYInArena);
        float rotationX = Mathf.Lerp(_cameraParameters.minCameraRotationX, _cameraParameters.maxCameraRotationX, percent);
        return rotationX;
    }

    /// <summary>
    /// Apex Follow that permite to follow the ball when the normal follow get to his limit.
    /// </summary>
    private void ApexFollow()
    {
        float tmpPivotAngleX = _pivotOffset.localEulerAngles.x;
        if (tmpPivotAngleX > 180f) tmpPivotAngleX -= 360f;
        else if (tmpPivotAngleX < -180f) tmpPivotAngleX += 360f;

        Vector3 ballScreenPosition = _camera.WorldToViewportPoint(_ball.transform.position);
        float rotationX = tmpPivotAngleX;
        //float limitBallOnViewPortY = Mathf.Lerp(_cameraParameters.minBallPositionToViewportApexFollow, _cameraParameters.maxBallPositionToViewportApexFollow, _ballBody.currentSpeedIndex / 10f);

        if (ballScreenPosition.y > _cameraParameters.maxBallPositionToViewportApexFollow)
        {
            rotationX = ComputeRotationX(_cameraParameters.maxBallPositionToViewportApexFollow, ballScreenPosition);
        }
        else if (ballScreenPosition.y < _cameraParameters.minBallPositionToViewportApexFollow)
        {
            rotationX = ComputeRotationX(_cameraParameters.minBallPositionToViewportApexFollow, ballScreenPosition);
        }

        rotationX = Mathf.Lerp(rotationX, tmpPivotAngleX, Mathf.Lerp(0f, _cameraParameters.dampingApexFollow, _ballBody.currentSpeedIndex / 10f));
        _pivotOffset.transform.localEulerAngles = new Vector3(Mathf.Clamp(rotationX, _cameraParameters.minCameraRotationXApexFollow, _cameraParameters.maxCameraRotationX), _pivotOffset.transform.localEulerAngles.y, _pivotOffset.transform.localEulerAngles.z);       
    }

    private float ComputeRotationX(float limitBallOnViewPortY, Vector3 ballScreenPosition)
    {
        float tmpCameraLocalRotationX = _camera.transform.localRotation.x;
        if (tmpCameraLocalRotationX > 180f) tmpCameraLocalRotationX -= 360f;
        else if (tmpCameraLocalRotationX < -180f) tmpCameraLocalRotationX += 360f;

        float tmpPivotOffsetRotationX = _pivotOffset.localEulerAngles.x;
        if (tmpPivotOffsetRotationX > 180f) tmpPivotOffsetRotationX -= 360f;
        else if (tmpPivotOffsetRotationX < -180f) tmpPivotOffsetRotationX += 360f;

        Vector3 unrotatedBallPosition = Quaternion.AngleAxis(-tmpCameraLocalRotationX, _camera.transform.right) * Quaternion.AngleAxis(-tmpPivotOffsetRotationX, _pivotOffset.right) * _ball.transform.position;
        Vector3 unrotatedCameraPivotPosition = Quaternion.AngleAxis(-tmpCameraLocalRotationX, _camera.transform.right) * Quaternion.AngleAxis(-tmpPivotOffsetRotationX, _pivotOffset.right) * _pivotOffset.position;
        Vector3 unrotatedCameraPosition = Quaternion.AngleAxis(-tmpCameraLocalRotationX, _camera.transform.right) * Quaternion.AngleAxis(-tmpPivotOffsetRotationX, _pivotOffset.right) * transform.position;
        float offsetP = 0.5f;

        float Y = unrotatedBallPosition.y - unrotatedCameraPivotPosition.y;
        float delta = 0f;
        delta = Y - ((limitBallOnViewPortY - offsetP) * Y) / (ballScreenPosition.y - offsetP);
        if (ballScreenPosition.y < limitBallOnViewPortY && delta > 0)
        {
            delta = (-delta);
        }
        float distance = Vector3.Distance(unrotatedCameraPosition, unrotatedBallPosition);

        float targetRotation = Mathf.Atan2(delta, distance) * Mathf.Rad2Deg;

        float rotationX = Mathf.DeltaAngle(targetRotation, _pivotOffset.localEulerAngles.x);

        if (rotationX > 180f) rotationX -= 360f;
        else if (rotationX < -180f) rotationX += 360f;

        return rotationX;
    }
}
