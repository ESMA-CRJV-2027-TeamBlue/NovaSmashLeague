using UnityEngine;
using UnityEngine.Events;

public class PlayerBody : PhysicsBody
{
    // Data needed for movement
    private Vector2 _currentGroundVelocity;
    private float _currentVerticalSpeed;
    private Vector3 _currentFramePosition;
    private Vector3 _currentFrameMovementRemaining;
    // Array to avoid creating new objects every frame
    private Collider[] _overlapCapsuleHits = new Collider[10];
    
    // Indications of how the body should react
    [Header("Behaviour")]
    [Tooltip("Layers to collide with when moving")]
    public LayerMask collideWithLayer;
    [Tooltip("Layers to know if were standing on ground")]
    public LayerMask groundLayer;
    [Tooltip("What direction should the body should, in world coordinates")]
    public Vector2 worldGroundDirection;
    [Tooltip("Indicates to the body it should jump whenever possible")]
    public bool shouldJump;
    [Tooltip("Indicates to the body it should extrajump whenever possible")]
    public bool shouldExtraJump;
    [Tooltip("Indicates to the body it should float whenever possible")]
    public bool shouldFloat;
    
    // Internal physics behaviour
    private bool _onGround;
    private RaycastHit _groundHit;
    private float _lastTimeOnGround;
    private int _extraJumpsRemaining;
    private bool _isFloating;
    
    // Properties used to facilitate physics casts
    private Vector3 _capsulePoint1 => _currentFramePosition - Vector3.up * (_extentY - _extentX);
    private Vector3 _capsulePoint2 => _currentFramePosition + Vector3.up * (_extentY - _extentX);
    private float _extentX;
    private float _extentY;
   
    [Tooltip("The metrics used for tweaking the movements")]
    public SO_PlayerMovementMetrics movementMetrics;
    [Tooltip("Extra space used for raycasts to prevent interpenetrating a wall")]
    [SerializeField] private float _skinWidth = 0.01f;
    [Tooltip("Length of the raycast to know we are touching ground")]
    [SerializeField] private float _groundCheckLength = 0.1f;
    
    [Header("Events")]
    [Tooltip("Fired when the body did a normal jump")]
    public UnityEvent OnJumped;
    [Tooltip("Fired when the body did an extra jump")]
    public UnityEvent OnExtraJumped;
    [Tooltip("Fired when the player starts to float")]
    public UnityEvent OnStartedFloating;
    [Tooltip("Fired when the player stops to float")]
    public UnityEvent OnStoppedFloating;
    

    protected override void Start()
    {
        base.Start();
        _extentX = collider.bounds.extents.x;
        _extentY = collider.bounds.extents.y;
    }

    public override void PhysicsTick(float deltaTime)
    {
        if (disablePhysics) return;
        
        _currentFramePosition = rigidbody.position;
        
        // Initial overlaps
        // TODO
        
        // Init data for this frame
        _onGround = Physics.CapsuleCast(_capsulePoint1, _capsulePoint2, _extentX, Vector3.down, out _groundHit, _groundCheckLength, groundLayer);
        // For coyote jump
        if (_onGround) _lastTimeOnGround = Time.fixedTime;
        _currentFrameMovementRemaining = Vector3.zero;

        #region Compute new horizontal velocity
        Vector2 wantedVelocity = worldGroundDirection * movementMetrics.maxgroundSpeed;
        
        // Base acceleration when we want to move
        float realAcceleration = movementMetrics.groundAcceleration;
        
        // If we want to stop, apply ground friction
        if (wantedVelocity.magnitude < float.Epsilon)
        {
            realAcceleration = movementMetrics.groundFriction;
        }
        // If we want to turn, use ground friction AND extra turn friction
        else if (Vector2.Angle(_currentGroundVelocity, wantedVelocity) > movementMetrics.uTurnAngle)
        {
            realAcceleration = movementMetrics.groundFriction + movementMetrics.uTurnFriction;
        }
        
        _currentGroundVelocity = Vector2.MoveTowards(_currentGroundVelocity, wantedVelocity, realAcceleration * deltaTime);
        
        // Align movement to ground for slopes
        Vector3 movement = new Vector3(_currentGroundVelocity.x, 0, _currentGroundVelocity.y) * deltaTime;
        if (_onGround)
        {
            movement = Vector3.ProjectOnPlane(movement, _groundHit.normal);
        }
        
        _currentFrameMovementRemaining += movement;
        #endregion

        #region Compute new vertical velocity
        // Trace if we changed floating state
        bool willFloat = false;
        
        if (_onGround)
        {
            _extraJumpsRemaining = movementMetrics.extraJumps;
            _currentVerticalSpeed = 0f;
            // Normal jump without coyote time
            if (shouldJump)
            {
                _currentVerticalSpeed = movementMetrics.jumpForce;
                OnJumped.Invoke();
            }
        }
        else // In air
        {
            float targetVerticalSpeed = movementMetrics.maxFallSpeed;
            float verticalAcceleration = movementMetrics.gravityForce;
            // Normal jump with coyote time
            if (shouldJump && _lastTimeOnGround + movementMetrics.coyoteTime >= Time.fixedTime)
            {
                _currentVerticalSpeed = movementMetrics.jumpForce;
                OnJumped.Invoke();
            }
            // Extra jump
            else if (shouldExtraJump && _extraJumpsRemaining > 0)
            {
                _currentVerticalSpeed = movementMetrics.jumpForce;
                _extraJumpsRemaining--;
                OnExtraJumped.Invoke();
            }
            // Floating
            else if (shouldFloat && _currentVerticalSpeed < 0)
            {
                targetVerticalSpeed = movementMetrics.maxFallSpeed * movementMetrics.floatFactor;
                willFloat = true;
            }
            else if (_currentVerticalSpeed < 0)
            {
                verticalAcceleration *= movementMetrics.fallMultiplier;
            }
            _currentVerticalSpeed = Mathf.Max(targetVerticalSpeed, _currentVerticalSpeed + verticalAcceleration *  deltaTime);
        }
        _currentFrameMovementRemaining += Vector3.up * (_currentVerticalSpeed * deltaTime);

        // Trace if we changed floating state
        if (!_isFloating && willFloat)
        {
            _isFloating = true;
            OnStartedFloating?.Invoke();
        }
        else if (_isFloating && !willFloat)
        {
            _isFloating = false;
            OnStoppedFloating?.Invoke();
        }
        
        #endregion

        #region Move

        int currentIteration = 0;
        // Collide and slide on bodies along the way
        while (_currentFrameMovementRemaining.magnitude > 0.01f && currentIteration++ < MAX_CAST_ITERATIONS)
        {
            CheckCollisionAhead();
        }
        
        rigidbody.position = _currentFramePosition;

        #endregion
        
    }
    
    /// <summary>
    /// Tries to move in the current direction from the current position
    /// Reacts to any PhysicsBody found along the way by firing OnBodyCollisionEvent
    /// </summary>
    public void CheckCollisionAhead()
    {
        if (
            Physics.CapsuleCast(
                _capsulePoint1,
                _capsulePoint2,
                _extentX,
                _currentFrameMovementRemaining.normalized,
                out var hit,
                _currentFrameMovementRemaining.magnitude + _skinWidth,
                collideWithLayer)
            && hit.collider.TryGetComponent(out PhysicsBody body)
        )
        {
            // Reaction to the collision is handled externally
            OnBodyCollision?.Invoke(body, hit);
        }
        else
        {
            // If no collision occured, move normally
            _currentFramePosition += _currentFrameMovementRemaining;
            _currentFrameMovementRemaining = Vector3.zero;
        }
    }

    /// <summary>
    /// Slide along a body from which a collision occured
    /// </summary>
    /// <param name="hit">The RaycastHit resulting from the collision with another body</param>
    public void Slide(RaycastHit hit)
    {
        Vector3 hitNormal = hit.normal;
        if (_onGround && hitNormal.y < 0 )
        {
            hitNormal = Vector3.ProjectOnPlane(hitNormal, _groundHit.normal);
        }
        // https://nvidia-omniverse.github.io/PhysX/physx/5.2.1/docs/GeometryQueries.html
        // Capsule cast picks a hit point towards the manifold center of the two meshes colliding, so we cannot use hit.point
        // Hit distance already accounts for the radius of the capsule
        _currentFramePosition += Mathf.Max(0f, hit.distance - _skinWidth) * _currentFrameMovementRemaining.normalized;
        Vector3 project = PhysicsSystem
            .CleanVector3(Vector3.ProjectOnPlane(_currentFrameMovementRemaining, hitNormal));
        _currentFrameMovementRemaining = project;
    }

    /// <summary>
    /// Stop the movement of the character and teleports it somewhere
    /// </summary>
    /// <param name="position">Where to teleport the player</param>
    public override void HardReset(Vector3 position)
    {
        rigidbody.position = position;
        _currentFramePosition = position;
        _currentVerticalSpeed = 0f;
        _currentGroundVelocity = Vector2.zero;
        _currentFrameMovementRemaining = Vector3.zero;
        shouldJump = false;
        shouldExtraJump = false;
        shouldFloat = false;
    }

    /// <summary>
    /// NOT WORKING AT THE MOMENT
    /// Should help to prevent penetrating static surfaces (walls, ground, ceiling)
    /// Problem is it makes a big movement that throw the player away instead of just moving outside the mesh bounds
    /// </summary>
    private void Depenetrate()
    {
        int hitCount = Physics.OverlapCapsuleNonAlloc(_capsulePoint1, _capsulePoint2, _extentX, _overlapCapsuleHits);
        for (int i = 0; i < hitCount; ++i) {
            Collider overlap = _overlapCapsuleHits[i];
            if (overlap == collider)
            {
                continue;
            }
            Vector3 otherPosition = collider.gameObject.transform.position;
            Quaternion otherRotation = collider.gameObject.transform.rotation;
            if (Physics.ComputePenetration(collider, _currentFramePosition, Quaternion.identity, collider,
                    otherPosition, otherRotation, out var direction, out var distance))
            {
                Debug.DrawRay(otherPosition, direction * distance, Color.yellow);
                _currentFramePosition -= direction * (distance);
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(_capsulePoint1, _extentX);
        Gizmos.DrawWireSphere(_capsulePoint2, _extentX);
        Gizmos.color = Color.red;
        Gizmos.DrawRay(_currentFramePosition, _currentGroundVelocity.normalized);
        Gizmos.DrawRay(_currentFramePosition + Vector3.down * _extentY, Vector3.down * _groundCheckLength);
    }

    private void OnGUI()
    {
        GUI.Label(new Rect(10f, 10f + 0 * 20f, 800f, 22f), $"Current ground velocity: {_currentGroundVelocity}");
        GUI.Label(new Rect(10f, 10f + 1 * 20f, 800f, 22f), $"Wanted ground direction: {worldGroundDirection}");
        GUI.Label(new Rect(10f, 10f + 2 * 20f, 800f, 22f), $"Current vertical speed: {_currentVerticalSpeed}");
        GUI.Label(new Rect(10f, 10f + 3 * 20f, 800f, 22f), $"On ground: {_onGround}");
        GUI.Label(new Rect(10f, 10f + 4 * 20f, 800f, 22f), $"Extra jumps: {_extraJumpsRemaining}");
    }
    
    
}
