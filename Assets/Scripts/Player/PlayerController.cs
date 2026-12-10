using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PlayerInput))]
[RequireComponent(typeof(PlayerBody))]
[RequireComponent(typeof(HumanPlayerInput))]
public class PlayerController : MonoBehaviour
{
    private PlayerBody _body;
    private PlayerInput _playerInput;

    [Tooltip("The pivot used for movement reference")]
    public Transform pivot;
    [Tooltip("The attacks of the character")]
    public List<PlayerAttack> attacks;
    
    [Tooltip("Buffer time for inputs")]
    public float bufferTime = 0.1f;
    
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
        _body = GetComponent<PlayerBody>();
        _playerInput = GetComponent<PlayerInput>();
        _playerMeshRenderer.material = GetTeamMaterial();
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
        _body.OnJumped.AddListener(ConsumePressedJump);
        _body.OnExtraJumped.AddListener(ConsumePressedJump);
        
        // Attack action inputs
        _playerInput.pressedAttack1.AddListener(OnPressedAttack1);
    }

    private void OnDisable()
    {
        // Remove the listeners previously set up
        // Jump action inputs
        _playerInput.pressedJump.RemoveListener(OnPressedJump);
        _playerInput.pressedJump.RemoveListener(OnReleasedJump);
        // Jump action consuming
        _body.OnJumped.RemoveListener(ConsumePressedJump);
        _body.OnExtraJumped.RemoveListener(ConsumePressedJump);
    }

    private void Update()
    {
        // Continuously updates the movement inputs
        Vector3 groundDirection3D = pivot.right * _playerInput.rawDirection.x + pivot.forward * _playerInput.rawDirection.y;
        _body.worldGroundDirection = new Vector2(groundDirection3D.x, groundDirection3D.z).normalized;
    }
    
    /// <summary>
    /// Informs the body that it should take actions according to the jump input:
    /// Jumping, ExtraJumping, Floating
    /// Also starts a Coroutine that handles input buffering (<see cref="JumpBufferCoroutine"/>)
    /// </summary>
    private void OnPressedJump()
    {
        _body.shouldJump = true;
        _body.shouldExtraJump = true;
        _body.shouldFloat = true;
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
        _body.shouldExtraJump = false;
        _pressedJumpBufferingCoroutine = null;
    }
    
    /// <summary>
    /// Prevents the body from jumping an additional time
    /// Also stop the current Coroutine
    /// </summary>
    private void ConsumePressedJump()
    {
        _body.shouldExtraJump = false;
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
        _body.shouldJump = false;
        _body.shouldExtraJump = false;
        _body.shouldFloat = false;
    }

    /// <summary>
    /// Launches the first attack. Does not guaranty it will trigger (cooldown, etc.)
    /// </summary>
    private void OnPressedAttack1()
    {
        if(attacks.Count > 0)
            attacks[0].TryAttack();
    }
}
