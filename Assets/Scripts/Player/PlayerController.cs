using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PlayerInput))]
[RequireComponent(typeof(PlayerBody))]
[RequireComponent(typeof(HumanPlayerInput))]
[RequireComponent(typeof(HealthComponent))]
public class PlayerController : MonoBehaviour
{
    [HideInInspector]
    public PlayerBody playerBody;
    private PlayerInput _playerInput;
    private HealthComponent _healthComponent;

    [Tooltip("The pivot used for movement reference")]
    public Transform pivot;
    [Tooltip("The attacks of the character")]
    public List<PlayerAttack> attacks;
    
    [Tooltip("Buffer time for inputs")]
    public float bufferTime = 0.1f;

    [Header("Debug")] public Vector3 respawnPosition;
    
    private Coroutine _pressedJumpBufferingCoroutine;
    private Coroutine _releasedJumpBufferingCoroutine;

    #region Team
    [Tooltip("Player's Team.")]
    public Team playerTeam = Team.Neutral;

    [Tooltip("Player's Mesh Renderer.")]
    [SerializeField] private MeshRenderer _playerMeshRenderer;
    
    [Tooltip("Material's Team List.")]
    [SerializeField] private List<Material> _TeamMaterials ;

    #endregion
    private void Awake()
    {
        // Init internal references 
        playerBody = GetComponent<PlayerBody>();
        _playerInput = GetComponent<PlayerInput>();
        _healthComponent = GetComponent<HealthComponent>();
        _playerMeshRenderer.material = GetTeamMaterial();
        
        if(respawnPosition==Vector3.zero) respawnPosition = transform.position;
    }

    private Material GetTeamMaterial()
    {
        if (playerTeam == Team.TeamA) return _TeamMaterials[1];
        else if (playerTeam == Team.TeamB) return _TeamMaterials[2];
        return _TeamMaterials[0];
    }

    private void OnEnable()
    {
        // Jump action inputs
        _playerInput.pressedJump.AddListener(OnPressedJump);
        _playerInput.releasedJump.AddListener(OnReleasedJump);
        // Jump action consuming
        playerBody.OnJumped.AddListener(ConsumePressedJump);
        playerBody.OnExtraJumped.AddListener(ConsumePressedJump);
        
        // Attack action inputs
        _playerInput.pressedAttack1.AddListener(OnPressedAttack1);
        
        // Body collisions and overlap
        playerBody.OnBodyCollision.AddListener(OnPlayerBodyCollision);
        playerBody.OnBodyOverlap.AddListener(OnPlayerBodyOverlap);
        
        // Health component events
        _healthComponent.OnDeath.AddListener(OnPlayerDeath);
    }

    private void OnDisable()
    {
        // Remove the listeners previously set up
        // Jump action inputs
        _playerInput.pressedJump.RemoveListener(OnPressedJump);
        _playerInput.pressedJump.RemoveListener(OnReleasedJump);
        // Jump action consuming
        playerBody.OnJumped.RemoveListener(ConsumePressedJump);
        playerBody.OnExtraJumped.RemoveListener(ConsumePressedJump);
        
        // Attack action inputs
        _playerInput.pressedAttack1.RemoveListener(OnPressedAttack1);
        
        // Body collisions and overlap
        playerBody.OnBodyCollision.RemoveListener(OnPlayerBodyCollision);
        playerBody.OnBodyOverlap.RemoveListener(OnPlayerBodyOverlap);
        
        // Health component events
        _healthComponent.OnDeath.RemoveListener(OnPlayerDeath);
    }

    private void Update()
    {
        // Continuously updates the movement inputs
        Vector3 groundDirection3D = pivot.right * _playerInput.rawDirection.x + pivot.forward * _playerInput.rawDirection.y;
        playerBody.worldGroundDirection = new Vector2(groundDirection3D.x, groundDirection3D.z).normalized;
    }

    /// <summary>
    /// Calls the collision system to handle a collision with another body
    /// </summary>
    /// <param name="collisionBody">The body we collided with</param>
    /// <param name="hit">The RaycastHit created from the collision</param>
    private void OnPlayerBodyCollision(PhysicsBody collisionBody, RaycastHit hit)
    {
        CollisionSystem.Instance.ResolveCollision(playerBody, collisionBody, hit);
    }

    /// <summary>
    /// Calls the collision system to handle an overlap with another body
    /// </summary>
    /// <param name="collisionBody">The body we overlapped with</param>
    private void OnPlayerBodyOverlap(PhysicsBody collisionBody)
    {
        CollisionSystem.Instance.ResolveOverlap(playerBody, collisionBody);
    }
    
    /// <summary>
    /// Informs the body that it should take actions according to the jump input:
    /// Jumping, ExtraJumping, Floating
    /// Also starts a Coroutine that handles input buffering (<see cref="JumpBufferCoroutine"/>)
    /// </summary>
    private void OnPressedJump()
    {
        playerBody.shouldJump = true;
        playerBody.shouldExtraJump = true;
        playerBody.shouldFloat = true;
        // Reset current couroutine state
        if (_pressedJumpBufferingCoroutine != null)
        {
            StopCoroutine(_pressedJumpBufferingCoroutine);
        }
        _pressedJumpBufferingCoroutine = StartCoroutine(JumpBufferCoroutine());
    }
    
    /// <summary>
    /// Allows to consider that the player pressed jump for a bit extra time
    /// Useful to account for unprecise timings
    /// Also makes sure any script that needs to read this value has a chance to execute
    /// </summary>
    /// <returns>A Coroutine</returns>
    private IEnumerator JumpBufferCoroutine()
    {
        yield return new WaitForSeconds(bufferTime);
        playerBody.shouldExtraJump = false;
        _pressedJumpBufferingCoroutine = null;
    }
    
    /// <summary>
    /// Prevents the body from jumping an additional time
    /// Also stop the current Coroutine
    /// </summary>
    private void ConsumePressedJump()
    {
        playerBody.shouldExtraJump = false;
        if (_pressedJumpBufferingCoroutine != null)
        {
            StopCoroutine(_pressedJumpBufferingCoroutine);
        }
        _pressedJumpBufferingCoroutine = null;
    }

    /// <summary>
    /// Informs the body that it should take actions according to releasing the jump input:
    /// Stop Jump, stop ExtraJump, stop Float
    /// </summary>
    private void OnReleasedJump()
    {
        playerBody.shouldJump = false;
        playerBody.shouldExtraJump = false;
        playerBody.shouldFloat = false;
    }

    /// <summary>
    /// Launches the first attack. Does not guaranty it will trigger (cooldown, etc.)
    /// </summary>
    private void OnPressedAttack1()
    {
        if(attacks.Count > 0)
            attacks[0].TryAttack();
    }

    /// <summary>
    /// Reacts to player's death
    /// Instantly respawn
    /// TODO: play death animation and disable controls
    /// </summary>
    private void OnPlayerDeath()
    {
        playerBody.HardReset(respawnPosition);
    }

    public void GetHitByBall(BallController ballController)
    {
        _healthComponent.TakeDamage(ballController.ballBody.damage);
    }
}
