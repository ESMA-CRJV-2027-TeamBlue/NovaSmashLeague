using System.Collections.Generic;
using System;
using UnityEngine;

[RequireComponent(typeof(BallBody))]
public class BallController : MonoBehaviour
{
    [HideInInspector]
    public BallBody ballBody;
    
    #region Team
    [Tooltip("The current team of the ball")]
    public Team teamTag = Team.Neutral;

    [Tooltip("Materials Team List.")]
    [SerializeField] private Dictionary<Team, List<Color>> _teamColors;

    [Tooltip("Meshe's Mesh Renderer.")]
    [SerializeField] private Material _ballShader; 
    #endregion
    
    private void Awake()
    {
        ballBody = GetComponent<BallBody>();
    }

    private void Start()
    {
        ChangeTeam(teamTag);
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
        teamTag = newTeam;
        _ballShader.SetColor("_Color_1", GetTeamColor(0)); // TMP
        _ballShader.SetColor("_Color_2", GetTeamColor(1)); // TMP
    }

    /// <summary>
    /// Decides wether the ball is hostile to one team or no.
    /// When the ball is in Neutral, it is hostile to none.
    /// When the ball is in Hostile, it is hostile to all.
    /// Else, it is hostile to every other team.
    /// </summary>
    /// <param name="otherTeam">The team we want to know if the ball is hostile with</param>
    /// <returns>true if hostile, else false</returns>
    public bool IsHostileTo(Team otherTeam)
    {
        return teamTag==Team.Hostile || teamTag!= Team.Neutral && teamTag!=otherTeam;
    }

    #region TMP
    /// <summary>
    /// Get the new team material in the list.
    /// </summary>
    /// <returns> New team material to apply.</returns>
    private Color GetTeamColor(int index)
    {
        if(_teamColors.TryGetValue(teamTag, out List<Color> newColors))
        {
            return newColors[index];
        }
        return newColors[index];
    }
    #endregion
}
