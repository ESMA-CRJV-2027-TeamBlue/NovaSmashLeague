using UnityEngine;

[RequireComponent(typeof(BallBody))]
public class BallController : MonoBehaviour
{
    private BallBody ballBody;
    
    private void Awake()
    {
        ballBody = GetComponent<BallBody>();
    }

    private void OnEnable()
    {
        ballBody.OnBodyCollision.AddListener(OnBallBodyCollision);
        ballBody.OnBodyOverlap.AddListener(OnBallBodyOverlap);
    }
    
    private void OnBallBodyCollision(CollisionBody collisionBody, RaycastHit hit)
    {
        switch (collisionBody.bodyType)
        {
            case BodyType.Wall:
                ballBody.Bounce(hit);
                break;
            case BodyType.Player:
                ballBody.IgnoreBodyThisFrame(collisionBody);
                break;
            case BodyType.HitZone:
                HitBall(hit.normal, 1);
                break;
        }
    }

    private void OnBallBodyOverlap(CollisionBody collisionBody)
    {
        switch (collisionBody.bodyType)
        {
            case BodyType.Wall:
                Debug.Log("Should not happen");
                break;
            case BodyType.Player:
                ballBody.IgnoreBodyThisFrame(collisionBody);
                break;
            case BodyType.HitZone:
                HitBall(ballBody.transform.position - collisionBody.transform.position, 1);
                // TODO have each body react with their own code
                collisionBody.GetComponent<HitZone>().Deactivate();
                break;
        }
    }
    
    public void HitBall(Vector3 hitDirection, int deltaSpeedLevel = 0)
    {
        ballBody.ChangeDirection(hitDirection);
        ballBody.ChangeSpeedLevel(deltaSpeedLevel);
        ballBody.Impact();
    }
    
}
