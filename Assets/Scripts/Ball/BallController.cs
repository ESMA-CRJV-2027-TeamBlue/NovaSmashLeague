using System;
using UnityEngine;

[RequireComponent(typeof(BallBody))]
public class BallController : MonoBehaviour
{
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
    
    public void HitBall(Vector3 hitDirection, int deltaSpeedLevel = 0)
    {
        ballBody.ChangeDirection(hitDirection);
        ballBody.ChangeSpeedLevel(deltaSpeedLevel);
        ballBody.Impact();
    }
    
}
