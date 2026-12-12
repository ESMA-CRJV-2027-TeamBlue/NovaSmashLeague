using UnityEngine;

// Contains the base game interactions : Player, HitZone, Wall, Ball
public class BaseGameplay : MonoBehaviour
{
    private void Start()
    {
        // Ball + Hitzone
        CollisionSystem.Instance.collisionBehaviours.Add(new BodyTypePair(BodyType.Ball, BodyType.HitZone), CollisionBallHitZone);
        CollisionSystem.Instance.overlapBehaviours.Add(new BodyTypePair(BodyType.Ball, BodyType.HitZone), OverlapBallHitZone);
        // Ball + Wall
        CollisionSystem.Instance.collisionBehaviours.Add(new BodyTypePair(BodyType.Ball, BodyType.Wall), CollisionBallWall);
        CollisionSystem.Instance.overlapBehaviours.Add(new BodyTypePair(BodyType.Ball, BodyType.Wall), OverlapBallWall);
        // Player + Wall
        CollisionSystem.Instance.collisionBehaviours.Add(new BodyTypePair(BodyType.Player, BodyType.Wall), CollisionPlayerWall);
        CollisionSystem.Instance.overlapBehaviours.Add(new BodyTypePair(BodyType.Player, BodyType.Wall), OverlapPlayerWall);
        // Ball + Player
        CollisionSystem.Instance.collisionBehaviours.Add(new BodyTypePair(BodyType.Ball, BodyType.Player), CollisionBallPlayer);
        CollisionSystem.Instance.overlapBehaviours.Add(new BodyTypePair(BodyType.Ball, BodyType.Player), OverlapBallPlayer);
    }
    
    #region Ball + Hitzone
    
    /// <summary>
    /// A BallBody collides with a HitZone.
    /// The ball needs to be hit towards the normal, accelerating by 1.
    /// The HitZone needs to be deactivated to not hit the ball multiple times.
    /// </summary>
    /// <param name="ballBody">The BallBody involved</param>
    /// <param name="hitZoneBody">The HitZone involved</param>
    /// <param name="hit">The RaycastHit corresponding to the collision</param>
    private void CollisionBallHitZone(PhysicsBody ballBody, PhysicsBody hitZoneBody, RaycastHit hit)
    {
        BallController ballController = ballBody.GetComponent<BallController>();
        HitZone hitZone = hitZoneBody.GetComponent<HitZone>();
        ballController.Hit(hit.normal, 1);
        ballController.ChangeTeam(hitZone.player.teamTag);
        hitZone.Deactivate();
    }
    
    /// <summary>
    /// A BallBody overlaps a HitZone.
    /// The ball needs to be hit, we guess the direction is away from the HitZone center, accelerating by 1.
    /// This HitZone needs to be deactivated to not hit the ball multiples times.
    /// </summary>
    /// <param name="ballBody">The BallBody involved</param>
    /// <param name="hitZoneBody">The HitZone involved</param>
    private void OverlapBallHitZone(PhysicsBody ballBody, PhysicsBody hitZoneBody)
    {
        BallController ballController = ballBody.GetComponent<BallController>();
        HitZone hitZone = hitZoneBody.GetComponent<HitZone>();
        ballController.Hit(ballBody.transform.position - hitZoneBody.transform.position, 1);
        ballController.ChangeTeam(hitZone.player.teamTag);
        hitZone.Deactivate();
    }
    
    #endregion

    #region Ball + Wall
    /// <summary>
    /// A BallBody collides with a wall.
    /// The ball needs to bounce off of the collision normal.
    /// The wall is not affected.
    /// </summary>
    /// <param name="ballBody">The BallBody involved</param>
    /// <param name="wallBody">The wall involved</param>
    /// <param name="hit">The RaycastHit corresponding to the collision</param>
    private void CollisionBallWall(PhysicsBody ballBody, PhysicsBody wallBody, RaycastHit hit)
    {
        BallBody ball =  ballBody as BallBody;
        ball?.Bounce(hit);
    }
    
    /// <summary>
    /// A BallBody overlaps with a wall.
    /// The ball needs to be depenetrated from the wall.
    /// The wall is not affected.
    /// </summary>
    /// <param name="ballBody"></param>
    /// <param name="wallBody"></param>
    private void OverlapBallWall(PhysicsBody ballBody, PhysicsBody wallBody)
    {
        BallBody ball =  ballBody as BallBody;
        ball?.Depenetrate(wallBody, wallBody.collider);
    }
    
    #endregion
    
    #region Player + Wall
    
    /// <summary>
    /// A PlayerBody collides with a wall.
    /// The player needs to slide along the collision normal.
    /// The wall is not affected.
    /// </summary>
    /// <param name="playerBody">The PlayerBody involved</param>
    /// <param name="wallBody">The wall involved</param>
    /// <param name="hit">The RaycastHit corresponding to the collision</param>
    private void CollisionPlayerWall(PhysicsBody playerBody, PhysicsBody wallBody, RaycastHit hit)
    {
        PlayerBody player = playerBody as PlayerBody;
        player?.Slide(hit);
    }
    
    /// <summary>
    /// A PlayerBody overlaps with a wall.
    /// The player needs to be depenetrated from the wall.
    /// The wall is not affected.
    /// </summary>
    /// <param name="playerBody"></param>
    /// <param name="wallBody"></param>
    private void OverlapPlayerWall(PhysicsBody playerBody, PhysicsBody wallBody)
    {
        Debug.LogError("Player is overlapping wall, implement this !");
    }
    
    #endregion
    
    #region Ball + Player

    /// <summary>
    /// A ball collides with a player.
    /// If they have the same team, or if the ball is neutral, the ball ignore the player and continues.
    /// If they have a different team, the ball hits the player, takes its color and bunts
    /// </summary>
    /// <param name="ballBody"></param>
    /// <param name="playerBody"></param>
    /// <param name="hit"></param>
    private void CollisionBallPlayer(PhysicsBody ballBody, PhysicsBody playerBody, RaycastHit hit)
    {
        PlayerController playerController = playerBody.GetComponent<PlayerController>();
        BallController ballController = ballBody.GetComponent<BallController>();
        BallBody ball = ballBody as BallBody;

        bool playerIsAlive = playerController.healthComponent.isAlive;
        bool shouldHitPlayer = ballController.IsHostileTo(playerController.teamTag);
        if (shouldHitPlayer && playerIsAlive)
        {
            playerController.GetHitByBall(ballController);
            ball?.SnapAndStop(hit);
            ballController.Bunt();
            ballController.ChangeTeam(playerController.teamTag);
        }
        else
        {
            ball?.IgnoreBodyThisFrame(playerBody);
        }
    }

    /// <summary>
    /// A ball overlaps with a player.
    /// If they have the same team, or if the ball is neutral, the ball ignore the player and continues.
    /// If they have a different team, the ball hits the player, takes its color and bunts
    /// </summary>
    /// <param name="ballBody"></param>
    /// <param name="playerBody"></param>
    private void OverlapBallPlayer(PhysicsBody ballBody, PhysicsBody playerBody)
    {
        PlayerController playerController = playerBody.GetComponent<PlayerController>();
        BallController ballController = ballBody.GetComponent<BallController>();
        BallBody ball = ballBody as BallBody;

        bool playerIsAlive = playerController.healthComponent.isAlive;
        bool shouldHitPlayer = ballController.IsHostileTo(playerController.teamTag);
        if (shouldHitPlayer && playerIsAlive)
        {
            playerController.GetHitByBall(ballController);
            ball?.FullStop();
            ballController.Bunt();
            ballController.ChangeTeam(playerController.teamTag);
        }
        else
        {
            ball?.IgnoreBodyThisFrame(playerBody);
        }
    }
    
    #endregion
}
