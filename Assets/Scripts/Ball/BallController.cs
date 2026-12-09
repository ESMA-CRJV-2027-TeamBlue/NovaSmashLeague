using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BallBody))]
public class BallController : MonoBehaviour
{
    private BallBody ballBody;

    [Tooltip("Ball possessed By Team.")]
    public Team ballPossessedTeam = Team.Neutral;

    #region Temporary
    [Tooltip("Materials Team List.")]
    [SerializeField] private List<Material> _materials;

    [Tooltip("Meshe's Mesh Renderer.")]
    [SerializeField] private MeshRenderer _ballMeshRenderer; 
    #endregion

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
                HitBall(ballBody.transform.position - collisionBody.transform.position, 1,);
                // TODO have each body react with their own code
                collisionBody.GetComponent<HitZone>().Deactivate();
                break;
        }
    }
    
    public void HitBall(Vector3 hitDirection, int deltaSpeedLevel = 0)//, Team playerTeam)
    {
        ballBody.ChangeDirection(hitDirection);
        ballBody.ChangeSpeedLevel(deltaSpeedLevel);
        ballBody.Impact();
        //if (playerTeam != ballPossessedTeam) ChangeTeam(playerTeam);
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
