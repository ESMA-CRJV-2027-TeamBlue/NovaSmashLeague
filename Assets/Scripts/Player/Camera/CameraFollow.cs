using UnityEngine;
using System.Collections;

public class CameraFollow : MonoBehaviour
{
    #region Components
    [Header("Components needed :")]
    [Tooltip("Ball gameObject.")]
    public GameObject _ball;
    private Rigidbody _ballRb;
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

    private bool _isApex = false;
    private float _maxAngleX;

    #region DEBUG
    [Header("DEBUG Parameters :")]
    [Tooltip("DEBUG Variable simulating the ballSpeed value.")]
    public int _ballSpeedDebug;

    private float _latestRotationX;

    public float gapAngleLimitDEBUG;

    private float rotationX = 0f;
    #endregion

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _ballRb = _ball.GetComponent<Rigidbody>();
        _camera = gameObject.GetComponent<Camera>();
    }

    // Update is called once per frame
    void Update()
    {
        _maxAngleX = ComputeMaxXAngleForHeight();
        _isApex = ApexFollowCondition();
        if (_isApex)
        {
            ApexFollow();
        }
        else
        {
            OffsetY();
            RotationX();
        }
        RotationY();
        PivotFollow();
        BallSpeedDEBUG();
    }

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
        Quaternion rotation = Quaternion.Lerp(_pivotOnPlayer.rotation, TargetRotation, Mathf.Lerp(_cameraParameters.dampingRotationFollow, _cameraParameters.dampingRotationFollow * 10, 1- _ballSpeedDebug / 10f) * Time.deltaTime);
        _pivotOnPlayer.eulerAngles = new Vector3(_pivotOnPlayer.localEulerAngles.x, rotation.eulerAngles.y, 0f);
    }

    private void OffsetY()
    {
        // bug et modife similaire au Apex Follow

        Vector3 ballScreenPosition = _camera.WorldToViewportPoint(_ball.transform.position);

        Vector3 unrotatedBallPosition = Quaternion.AngleAxis(-_camera.transform.localEulerAngles.x, _camera.transform.right) * Quaternion.AngleAxis(-_pivotOffset.localEulerAngles.x, _pivotOffset.right) * _ball.transform.position;
        Vector3 unrotatedCameraPivotPosition = Quaternion.AngleAxis(-_camera.transform.localEulerAngles.x, _camera.transform.right) * Quaternion.AngleAxis(-_pivotOffset.localEulerAngles.x, _pivotOffset.right) * _pivotOffset.position;
        Vector3 unrotatedCameraPosition = Quaternion.AngleAxis(-_camera.transform.localEulerAngles.x, _camera.transform.right) * Quaternion.AngleAxis(-_pivotOffset.localEulerAngles.x, _pivotOffset.right) * transform.position;
        float offsetP = 0.5f;
        Vector3 targetPosition = new Vector3(0f, _pivotOffset.localPosition.y, 0f);

        if (ballScreenPosition.y > _cameraParameters.topLimitToOffset)
        {
            float Y = unrotatedBallPosition.y - unrotatedCameraPosition.y;
            float delta = Y - ((_cameraParameters.topLimitToOffset - offsetP) * Y) / (ballScreenPosition.y - offsetP);
            targetPosition = _pivotOffset.localPosition + Vector3.up * delta;
        }
        else if (ballScreenPosition.y < _cameraParameters.bottomLimitToOffset)
        {
            float Y = unrotatedBallPosition.y - unrotatedCameraPosition.y;
            float delta = Y - ((_cameraParameters.bottomLimitToOffset - offsetP) * Y) / (ballScreenPosition.y - offsetP);
            targetPosition = _pivotOffset.localPosition + Vector3.up * delta;
        }
        _pivotOffset.localPosition = new Vector3(_pivotOffset.localPosition.x, Mathf.Clamp(targetPosition.y, _cameraParameters.minCameraHeight, _cameraParameters.maxCameraHeight), _pivotOffset.localPosition.z);
    }

    /// <summary>
    /// Rotate the camera on X.
    /// </summary>
    private void RotationX()
    {
        _pivotOffset.localEulerAngles = new Vector3(_maxAngleX, _pivotOffset.localEulerAngles.y, _pivotOffset.localEulerAngles.z);
    }

    /// <summary>
    /// Calculate the camera rotation x value, from the hight of the character in the arena.
    /// </summary>
    /// <returns>Camera rotation X value (float).</returns>
    private float ComputeMaxXAngleForHeight()
    {
        float percent = _player.position.y / (_cameraParameters.maxPositionYInArena - _cameraParameters.minPositionYInArena);
        float rotationX = Mathf.Lerp(_cameraParameters.minCameraRotationX, _cameraParameters.maxCameraRotationX, percent);
        return rotationX;
    }

    /// <summary>
    /// Apex Follow Condition that switch between normal follow and apex follow.
    /// </summary>
    /// <returns>True or False.</returns>
    private bool ApexFollowCondition()
    {
        bool newApex = _isApex;
        Vector3 ballScreenPosition = _camera.WorldToViewportPoint(_ball.transform.position);
        if (!_isApex)
        {
            if(_pivotOffset.localPosition.y >= _cameraParameters.maxCameraHeight && ballScreenPosition.y >= _cameraParameters.BallPositionToViewportApexFollow)
            {
                newApex = true;
            }
        }
        else
        {
            var refAngle = _pivotOffset.eulerAngles.x;
            if (refAngle > 180f) refAngle -= 360f;
            else if (refAngle < -180f) refAngle += 360f;
            float AngleGap = _maxAngleX - refAngle;
            if (AngleGap <= gapAngleLimitDEBUG)
            {
                Debug.Log("Apex OUT !");
                newApex = false;
            }
        }
        return newApex;
    } 

    /// <summary>
    /// Apex Follow that permite to follow the ball when the normal follow get to his limit.
    /// </summary>
    private void ApexFollow()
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
        Vector3 ballScreenPosition = _camera.WorldToViewportPoint(_ball.transform.position);

        if (ballScreenPosition.y > _cameraParameters.BallPositionToViewportApexFollow || ballScreenPosition.y < _cameraParameters.BallPositionToViewportApexFollow)
        {
            // Bug quand la balle passe en dessous de 0.5 a l'écran
            float Y = unrotatedBallPosition.y - unrotatedCameraPivotPosition.y;
            float delta = 0f;
            /*
            if (ballScreenPosition.y <= 0.5f)
            {
                delta = Y - ((_cameraParameters.BallPositionToViewportApexFollow - offsetP) * Y) / Mathf.Abs(ballScreenPosition.y - offsetP);
            }
            else
            {
                delta = Y - ((_cameraParameters.BallPositionToViewportApexFollow - offsetP) * Y) / (ballScreenPosition.y - offsetP);
            }
            */
            delta = Y - ((_cameraParameters.BallPositionToViewportApexFollow - offsetP) * Y) / (ballScreenPosition.y - offsetP);
            if (ballScreenPosition.y < _cameraParameters.BallPositionToViewportApexFollow && delta > 0)
            {
                delta = (-delta);
            }
            float distance = Vector3.Distance(unrotatedCameraPosition, unrotatedBallPosition);

            float targetRotation = Mathf.Atan2(delta, distance) * Mathf.Rad2Deg;
            
            rotationX = Mathf.DeltaAngle(targetRotation,_pivotOffset.localEulerAngles.x);
            // Damping PlaceHolder

            //Quaternion rotation = new Quaternion(0f,0f,0f,0f);
            //rotation.eulerAngles = new Vector3(rotationX, 0f, 0f);
            //rotationX = Quaternion.Lerp(rotation, _pivotOffset.rotation, Mathf.Lerp(0f,_cameraParameters.dampingApexFollow,_ballSpeedDebug/10f)).eulerAngles.x * Time.deltaTime;
            if (rotationX > 180f) rotationX -= 360f;
            else if (rotationX < -180f) rotationX += 360f;
            float tmpPivotAngleX = _pivotOffset.localEulerAngles.x;
            if (tmpPivotAngleX > 180f) tmpPivotAngleX -= 360f;
            else if (tmpPivotAngleX < -180f) tmpPivotAngleX += 360f;

            float tmpDebug = Mathf.Lerp(0f, _cameraParameters.dampingApexFollow, _ballSpeedDebug / 10f);

            float rotationXToApply = Mathf.Lerp(rotationX, tmpPivotAngleX, tmpDebug);
            _latestRotationX = rotationX;
            //rotationX = Mathf.Lerp(_pivotOffset.localEulerAngles.x, rotationX, Mathf.Lerp(_cameraParameters.dampingApexFollow, _cameraParameters.dampingApexFollow * 10f, 1 - _ballSpeedDebug / 10f) * Time.deltaTime);
            //float ecartRotation = Mathf.Abs(rotationX) - Mathf.Abs(_pivotOffset.localEulerAngles.x);
            //if (ecartRotation <= -5f || ecartRotation >= 5f)
            //{
            //    Debug.Log("Ecart Trop Grand !!!");
            //    rotationX = _pivotOffset.localEulerAngles.x;
            //}
            _pivotOffset.transform.localEulerAngles = new Vector3(Mathf.Clamp(rotationXToApply, _cameraParameters.minCameraRotationXApexFollow, _maxAngleX), _pivotOffset.transform.localEulerAngles.y, _pivotOffset.transform.localEulerAngles.z);
        }
    }

    private void OnGUI()
    {
        GUI.Label(new Rect(500f, 10f, 800f, 100f), "Wanted Angle X Value : " + rotationX);
        GUI.Label(new Rect(500f, 30f, 800f, 100f), "Max Angles X : " + _maxAngleX);
        GUI.Label(new Rect(500f, 50f, 800f, 100f), "Local pivot euleur X Value : " + _pivotOffset.localEulerAngles.x);
        GUI.Label(new Rect(500f, 70f, 800f, 100f), "isApex : " + _isApex);
        GUI.Label(new Rect(500f, 110f, 800f, 100f), "Current camera height : " + _pivotOffset.localPosition.y);
        GUI.Label(new Rect(500f, 130f, 800f, 100f), "Max camera height : " + _cameraParameters.maxCameraHeight);
    }

    /// <summary>
    /// Modify the ballSpeedDEBUG value.
    /// </summary>
    private void BallSpeedDEBUG()
    {
        if (Input.GetKeyUp(KeyCode.P))
        {
            _ballSpeedDebug++;
        }
        if (Input.GetKeyUp(KeyCode.M))
        {
            _ballSpeedDebug--;
        }
    }
}
