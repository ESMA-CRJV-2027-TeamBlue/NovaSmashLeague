using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(PlayerInput))]
[RequireComponent(typeof(PlayerBody))]
[RequireComponent(typeof(HumanPlayerInput))]
[RequireComponent(typeof(HealthComponent))]
public class PlayerController : MonoBehaviour
{
    [Header("Dependencies")]
    [Tooltip("The script with the camera follow")]
    public CameraFollow cameraFollow;
    [HideInInspector] public PlayerBody playerBody;
    private PlayerInput _playerInput;
    [HideInInspector] public HealthComponent healthComponent;

    [Tooltip("The pivot used for movement reference")]
    public Transform pivot;
    [Tooltip("The attacks of the character")]
    public List<PlayerAttack> attacks;
    
    [Tooltip("Buffer time for inputs")]
    public float bufferTime = 0.1f;

    [Header("Debug")] public Vector3 respawnPosition;
    
    private Coroutine _pressedJumpBufferingCoroutine;
    private Coroutine _releasedJumpBufferingCoroutine;

    [Header("Gameplay state")]
    [Tooltip("The player's team")]
    public Team teamTag = Team.Neutral;

    [Tooltip("What set of actions is permitted to the player")]
    public ControlState controlState;
    
    [Tooltip("Player's Mesh Renderer.")]
    [SerializeField] private MeshRenderer _playerMeshRenderer;
    
    [Tooltip("Material's Team List.")]
    [SerializeField] private List<Material> _TeamMaterials ;

    [Header("Gameplay events")]
    [Tooltip("Fired when the player is hit by a ball but does not die")]
    public UnityEvent OnHit;
    [Tooltip("Fired when the player dies after a hit")]
    public UnityEvent OnDeath;
    public static UnityEvent AnyPlayerDied;

    private void Awake()
    {
        // Init internal references 
        playerBody = GetComponent<PlayerBody>();
        _playerInput = GetComponent<PlayerInput>();
        healthComponent = GetComponent<HealthComponent>();
        _playerMeshRenderer.material = GetTeamMaterial();
        
        if(respawnPosition==Vector3.zero) respawnPosition = transform.position;
    }

    private Material GetTeamMaterial()
    {
        if (teamTag == Team.TeamA) return _TeamMaterials[1];
        else if (teamTag == Team.TeamB) return _TeamMaterials[2];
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
    }

    private void Start()
    {
        controlState = ControlState.Play;
    }

    private void Update()
    {
        switch (controlState)
        {
            case ControlState.Play:
                // Continuously updates the movement inputs
                Vector3 groundDirection3D = pivot.right * _playerInput.rawDirection.x + pivot.forward * _playerInput.rawDirection.y;
                playerBody.worldGroundDirection = new Vector2(groundDirection3D.x, groundDirection3D.z).normalized;
                break;
            case ControlState.Aim:
                // TODO send aim direction
                break;
        }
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
        // Only react when player is free
        if (controlState != ControlState.Play) return;
        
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
        // Only react when player is free
        if (controlState != ControlState.Play) return;
        
        playerBody.shouldJump = false;
        playerBody.shouldExtraJump = false;
        playerBody.shouldFloat = false;
    }

    /// <summary>
    /// Launches the first attack. Does not guaranty it will trigger (cooldown, etc.)
    /// </summary>
    private void OnPressedAttack1()
    {
        switch (controlState)
        {
            case ControlState.Play:
                if(attacks.Count > 0)
                    attacks[0].TryAttack();
                break;
            case ControlState.Aim:
                // TODO send attack early
                break;
        }
    }

    public void GetHitByBall(BallController ballController)
    {
        // TODO use ballController.ballBody.damage
        healthComponent.TakeDamage(1);
        if (healthComponent.isAlive)
        {
            OnHit?.Invoke();
        }
        else
        {
            Die();
        }
    }

    public void Die()
    {
        controlState = ControlState.None;
        playerBody.disablePhysics = true;
        cameraFollow.shouldAimTarget = false;
        StartCoroutine(DeathCoroutine());
        OnDeath?.Invoke();
        AnyPlayerDied?.Invoke();
    }
    
    public void Respawn()
    {
        playerBody.HardReset(respawnPosition);
        controlState = ControlState.Play;
        playerBody.disablePhysics = false;
        cameraFollow.shouldAimTarget = true;
        healthComponent.FullHeal();
    }

    /// <summary>
    /// Temporary feedback
    /// </summary>
    /// <returns>A Coroutine</returns>
    public IEnumerator DeathCoroutine()
    {
        _playerMeshRenderer.enabled = false;
        yield return new WaitForSeconds(3);
        _playerMeshRenderer.enabled = true;
        Respawn();
    }
}

/// <summary>
/// Used to determine how to react to inputs
/// </summary>
public enum ControlState
{
    None, // No inputs will be reacted to
    Play, // Player can move, jump, attack
    Aim // Player can change its aim and shoot early
}