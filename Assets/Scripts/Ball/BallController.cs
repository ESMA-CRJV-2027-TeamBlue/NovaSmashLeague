using System.Collections.Generic;
using System;
using UnityEngine;

[RequireComponent(typeof(BallBody))]
public class BallController : MonoBehaviour
{
    [Tooltip("Ball possessed By Team.")]
    public Team ballPossessedTeam = Team.Neutral;

    #region Temporary
    [Tooltip("Materials Team List.")]
    [SerializeField] private List<Material> _materials;

    [Tooltip("Meshe's Mesh Renderer.")]
    [SerializeField] private MeshRenderer _ballMeshRenderer; 
    #endregion

    [HideInInspector]
    public BallBody ballBody;
    
    private void Awake()
    {
        ballBody = GetComponent<BallBody>();
    }
    
    private void OnEnable()
    {
        ballBody.OnBodyCollision.AddListener(OnBallBodyCollision);
        ballBody.OnBodyOverlap.AddListener(OnBallBodyOverlap);
    }

    private void OnDisable()
    {
        ballBody.OnBodyCollision.RemoveListener(OnBallBodyCollision);
        ballBody.OnBodyOverlap.RemoveListener(OnBallBodyOverlap);
    }

    /// <summary>
    /// Calls the collision system to handle a collision with another body
    /// </summary>
    /// <param name="collisionBody">The body we collided with</param>
    /// <param name="hit">The RaycastHit created from the collision</param>
    private void OnBallBodyCollision(PhysicsBody collisionBody, RaycastHit hit)
    {
        CollisionSystem.Instance.ResolveCollision(ballBody, collisionBody, hit);
    }

    /// <summary>
    /// Calls the collision system to handle an overlap with another body
    /// </summary>
    /// <param name="collisionBody">The body we overlapped with</param>
    private void OnBallBodyOverlap(PhysicsBody collisionBody)
    {
        CollisionSystem.Instance.ResolveOverlap(ballBody, collisionBody);
    }
    
    /// <summary>
    /// Hit the ball towards a direction, changing its speed
    /// </summary>
    /// <param name="hitDirection">The world direction to hit the ball towards</param>
    /// <param name="deltaSpeedLevel">The speed to add to current speed</param>
    public void Hit(Vector3 hitDirection, int deltaSpeedLevel = 0)
    {
        ballBody.ChangeDirection(hitDirection);
        ballBody.ChangeSpeedLevel(deltaSpeedLevel);
        ballBody.Impact();
        ballBody.Decay();
    }

    /// <summary>
    /// Bunts the ball in place, making it go to the slowest speed level upwards without impact
    /// </summary>
    public void Bunt()
    {
        ballBody.ChangeDirection(Vector3.up);
        ballBody.SetSpeedLevel(1);
        ballBody.Decay();
    }

    /// <summary>
    /// Change Team Possess.
    /// </summary>
    /// <param name="newTeam"></param>
    public void ChangeTeam(Team newTeam)
    {
        ballPossessedTeam = newTeam;
        _ballMeshRenderer.material = GetTeamMaterial(); // TMP
    }

    #region TMP
    /// <summary>
    /// Get the new team material in the list.
    /// </summary>
    /// <returns> New team material to apply.</returns>
    private Material GetTeamMaterial()
    {
        if (ballPossessedTeam == Team.TeamA) return _materials[1];
        else if (ballPossessedTeam == Team.TeamB) return _materials[2];
        return _materials[0];
    }
    #endregion
}
