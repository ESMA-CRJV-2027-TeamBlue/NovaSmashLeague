using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "Character", menuName = "ScriptableObjects/CameraParameters", order = 0)]
public class SO_CameraParameters : ScriptableObject
{
    #region Global Parameters
    [Header("Global Parameters :")]
    [Tooltip("Damping force of the camera follow In Y rotation.")]
    public float dampingRotationFollow;
    #endregion

    #region Offset Y
    [Header("Offset Position on Y, parameters :")]
    [Tooltip("Maximum hight on offset position on Y axis of the camera.")]
    public float maxCameraHeight;
    [Tooltip("Minimum hight on offset position on Y axis of the camera.")]
    public float minCameraHeight;
    [Tooltip("")]
    public float topLimitToOffset;
    [Tooltip("")]
    public float bottomLimitToOffset;
    #endregion

    #region RotationX
    [Header("Camera Rotation on X Parameters :")]
    [Tooltip("Maximum Hight (position Y) reachable in the arena.")]
    public float maxPositionYInArena;
    [Tooltip("Minimum Hight (position Y) reachable in the arena.")]
    public float minPositionYInArena;
    [Tooltip("Maximum angle value of the camera rotation on X.")]
    public float maxCameraRotationX;
    [Tooltip("Minimu angle value of the camera rotaiton on X.")]
    public float minCameraRotationX;
    #endregion

    #region Apex
    [Header("Apex Follow Parameters :")]
    [Tooltip("Minimal X Rotation of the camera on the Apex Follow.")]
    public float minCameraRotationXApexFollow;
    [Tooltip("Minimal Y position of the camera on the Apex Follow.")]
    public float minCameraPositionYApexFollow;
    [Tooltip("Limit of the ball position on viewport to orient the Apex follow. (in percent)")]
    public float BallPositionToViewportApexFollow;
    [Tooltip("Damping force of the camera follow in Apex Follow.")]
    public float dampingApexFollow;
    #endregion
}
