using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.VFX;

[RequireComponent(typeof(BallBody))]
public class BallController : MonoBehaviour
{
    [HideInInspector]
    [SerializeField] public BallBody ballBody;

    [Tooltip("Colors Team List.")]
    [SerializeField] private List<SO_TeamColors> _listTeamColors = new List<SO_TeamColors>();

    #region Team
    [Tooltip("The current team of the ball")]
    public Team teamTag = Team.Neutral;

    private SO_TeamColors _currentTeamColors;
    #endregion
    [Tooltip("Ball_002 Material.")]
    [SerializeField] private Material _ballShader; 

    [Tooltip("Trail Smash Material.")]
    [SerializeField] private Material _smashShader;


    [Tooltip("Trail_001 Material.")]
    [SerializeField] private Material _trail1Shader;

    [Tooltip("Trail_Smash_001 Visual Effect Asset.")]
    [SerializeField] private VisualEffect _trailSmashVFX;

    [Tooltip("Trail__001 Visual Effect Asset.")]
    [SerializeField] private VisualEffect _trail1VFX;



    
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
        _currentTeamColors = GetTeamColors();
        _ballShader.SetColor("_Color_1", _currentTeamColors.primaryColor);
        _ballShader.SetColor("_Color_2", _currentTeamColors.secondaryColor);
        _smashShader.SetColor("_Color_Top", _currentTeamColors.primaryColor);
        _trail1Shader.SetColor("_Color", _currentTeamColors.primaryColor);

        var gradient = new Gradient();
        var gradientColors = new GradientColorKey[2];
        gradientColors[0] = new GradientColorKey(Color.white, 0.0f);
        gradientColors[1] = new GradientColorKey(_currentTeamColors.primaryColor, 1.0f);
        
        gradient.SetColorKeys(gradientColors);

        _trail1VFX.SetGradient("Trail Color Gradient", gradient);
        _trailSmashVFX.SetGradient("Trail Color Gradient", gradient);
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

    private SO_TeamColors GetTeamColors()
    {
        foreach (SO_TeamColors teamColors in _listTeamColors)
        {
            if (teamTag == teamColors.teamTag)
            {
                return teamColors;
            }
        }
        return _listTeamColors[0];
    }
}
