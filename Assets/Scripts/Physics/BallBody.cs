using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class BallBody : PhysicsBody
{
    [Header("Behaviour")]
    [Tooltip("Layers to collide with when moving")]
    public LayerMask collideWithLayer;
    [Tooltip("The current direction of the ball")]
    public Vector3 movementDirection;
    [Tooltip("The current speed of the ball, in unit/second")]
    public float speed;
    [Tooltip("The current damage of the ball")]
    public float damage;
    [Header("Data")]
    [Tooltip("The data for the ball behaviour")]
    public SO_BallPreset ballPreset;
    [Tooltip("Extra space used for raycasts to prevent interpenetrating a wall")]
    [SerializeField] private float _skinWidth = 0.01f;
    
    private SO_BallSpeedLevel _currentSpeedLevel;
    [HideInInspector] public int currentSpeedIndex;
    
    private Coroutine _impactCoroutine;
    private Coroutine _decayCoroutine;
    
    [Tooltip("The current velocity applied to the ball in world coordinates (a Vector3 in unit/second")]
    public Vector3 velocity => movementDirection * speed;

    #region Internal physics behaviour
    
    private float halfExtent;
    private Vector3 currentFramePosition;
    private float remainingFrameDistance;
    private Vector3 depenetrationMovement;
    private List<Collider> _collidersToIgnoreThisFrame = new List<Collider>();
    private Collider[] _overlapBodies = new Collider[10];
    private RaycastHit[] _collideHits = new RaycastHit[10];
    
    #endregion

    [Header("Events / feedbacks")]
    [Tooltip("Emitted when the ball changes its speed level. Gives the current speed level and the maximum (starts at 0).")]
    public UnityEvent<int, int> OnSpeedLevelChanged;
    [Tooltip("Emitted when the ball start its impact phase")]
    public UnityEvent OnImpactStarted;
    [Tooltip("Emitted when the ball starts to decelerate after the impact phase")]
    public UnityEvent OnImpactEnded;
    [Tooltip("Emitted when the ball has fully decelerated from the impact phase")]
    public UnityEvent OnCruise;
    [Tooltip("Emitted when the ball decays its speed level")]
    public UnityEvent OnDecay;
    [Tooltip("Emitted when the ball bounces somewhere. Gives the world position of the bounce")]
    public UnityEvent<Vector3> OnBounce;
    
    protected override void Awake()
    {
        base.Awake();
        currentFramePosition = transform.position;
        halfExtent = collider.bounds.extents.x;
    }

    protected override void Start()
    {
        base.Start();
        SetSpeedLevel(0);
    }

    /// <summary>
    /// Move the ball in its current direction and collide with other game elements
    /// </summary>
    /// <param name="deltaTime">The time ellapsed since last physics frame</param>
    public override void PhysicsTick(float deltaTime)
    {
        if(disablePhysics) return;
        
        currentFramePosition = rigidbody.position;
        
        // Initial overlaps detection
        var overlapCount = Physics.OverlapSphereNonAlloc(currentFramePosition, halfExtent, _overlapBodies, collideWithLayer);
        depenetrationMovement = Vector3.zero;
        for(int i=0; i<overlapCount; i++)
        {
            Collider otherCollider = _overlapBodies[i];
            if (otherCollider == collider) continue;
            if (otherCollider.TryGetComponent(out PhysicsBody collisionBody))
            {
                OnBodyOverlap?.Invoke(collisionBody);
            }
        }
        // Apply depenetration when needed
        currentFramePosition += depenetrationMovement;
        
        // Init data for this frame
        remainingFrameDistance = speed * deltaTime;
        int currentIteration = 0;
        _collidersToIgnoreThisFrame.Clear();
        // Workaround because of getting stuck in edges
        Vector3 stuckCheck = currentFramePosition;
        
        // Main movement loop
        while (remainingFrameDistance > 0f && ++currentIteration < MAX_CAST_ITERATIONS)
        {
            CheckCollisionAhead();
        }

        // Workaround because of getting stuck in edges
        if (currentIteration >= MAX_CAST_ITERATIONS && stuckCheck == currentFramePosition)
        {
            Debug.LogError("Ball got stuck, forcing movement to provoke overlap next frame");
            currentFramePosition += movementDirection * halfExtent;
        }
        
        rigidbody.position = currentFramePosition;
        
        // Clear ignored bodies
        _collidersToIgnoreThisFrame.Clear();
    }

    public void Depenetrate(PhysicsBody collisionBody, Collider otherCollider)
    {
        if (Physics.ComputePenetration(collider, currentFramePosition, Quaternion.identity, otherCollider,
                collisionBody.transform.position, collisionBody.transform.rotation,
                out var depenetrationDirection, out var depenetrationDistance))
        {
            depenetrationMovement += depenetrationDirection * (depenetrationDistance+_skinWidth);
        }
    }

    /// <summary>
    /// Stops the ball completely and teleports it somewhere
    /// </summary>
    /// <param name="position">Where to teleport the ball</param>
    public override void HardReset(Vector3 position)
    {
        SetSpeedLevel(0);
        ChangeDirection(Vector3.zero);
        rigidbody.position = position;
        currentFramePosition = position;
        remainingFrameDistance = 0f;
        
        if (_impactCoroutine != null)
        {
            StopCoroutine(_impactCoroutine);
            _impactCoroutine = null;
        }
        if (_decayCoroutine != null)
        {
            StopCoroutine(_decayCoroutine);
            _decayCoroutine = null;
        }
    }

    /// <summary>
    /// Specifies a body to ignore during the remainder of the frame movement
    /// Useful to ignore players or pass-through objects
    /// </summary>
    /// <param name="body">The PhysicsBody to ignore</param>
    public void IgnoreBodyThisFrame(PhysicsBody body)
    {
        _collidersToIgnoreThisFrame.Add(body.collider);
    }

    /// <summary>
    /// Tries to move in the current direction from the current position
    /// Reacts to any PhysicsBody found along the way by firing OnBodyCollisionEvent
    /// </summary>
    public void CheckCollisionAhead()
    {
        Vector3 nextMovement = movementDirection.normalized * remainingFrameDistance;
        if (GetNextBodyInTrajectory(out PhysicsBody body, out RaycastHit hit))
        {
            // Reaction to the collision is handled externally
            OnBodyCollision?.Invoke(body, hit);
        }
        else
        {
            // If no collision occured, move normally
            currentFramePosition += nextMovement;
            remainingFrameDistance = 0f;
        }
    }

    /// <summary>
    /// Detects the closest body in the current movementDirection for the remainingFrameDistance.
    /// Ignores colliders in _collidersToIgnoreThisFrame
    /// Only detects colliders that have a PhysicsBody attached 
    /// </summary>
    /// <param name="body">The detected PhysicsBody</param>
    /// <param name="hit">The detected RaycastHit</param>
    /// <returns>true if something was detected, else false</returns>
    private bool GetNextBodyInTrajectory(out PhysicsBody body, out RaycastHit hit)
    {
        int nbHits = Physics.SphereCastNonAlloc(currentFramePosition, halfExtent + _skinWidth, movementDirection.normalized,
            _collideHits, remainingFrameDistance, collideWithLayer, QueryTriggerInteraction.Ignore);

        // Init search variables
        float minDistance = speed;
        int nearestIndex = -1;
        PhysicsBody nearestBody = null;
        
        // Search loop
        for (int i = 0; i < nbHits; i++)
        {
            RaycastHit nextHit = _collideHits[i];
            // Skip if self or ignored
            if (nextHit.collider == collider || _collidersToIgnoreThisFrame.Contains(nextHit.collider))
            {
                continue;
            }
            // Find hit with minimal distance AND an attached PhysicsBody
            if (nextHit.distance < minDistance && nextHit.collider.gameObject.TryGetComponent<PhysicsBody>(out body))
            {
                minDistance = nextHit.distance;
                nearestIndex = i;
                nearestBody = body;
            }
        }

        if (nearestIndex >= 0)
        {
            body = nearestBody;
            hit = _collideHits[nearestIndex];
            return true;
        }
        
        body = null;
        hit = new RaycastHit();
        return false;
    }

    /// <summary>
    /// Make the ball bounce off from a hit.
    /// </summary>
    /// /// <param name="hit">The RaycastHit to bounce from</param>
    public void Bounce(RaycastHit hit)
    {
        Vector3 normal = PhysicsSystem.CleanVector3(hit.normal).normalized;
        currentFramePosition += movementDirection.normalized * hit.distance;
        remainingFrameDistance -= hit.distance;
        Vector3 reflect = PhysicsSystem.CleanVector3(Vector3.Reflect(movementDirection.normalized, normal)).normalized;
        movementDirection = reflect;
        
        // Force depenetration after bouncing
        // If we don't take care of that, the next SphereCast might go through a wall because of overlapping
        var overlapCount = Physics.OverlapSphereNonAlloc(currentFramePosition, halfExtent, _overlapBodies, collideWithLayer);
        Vector3 depenetrationMovement = Vector3.zero;
        for(int i=0; i<overlapCount; i++)
        {
            Collider otherCollider = _overlapBodies[i];
            if (otherCollider == collider) continue;
            if (otherCollider.TryGetComponent(out PhysicsBody collisionBody))
            {
                if (collisionBody.bodyType == BodyType.Wall)
                {
                    var hasPenetration = Physics.ComputePenetration(collider, currentFramePosition,
                        Quaternion.identity, otherCollider,
                        collisionBody.transform.position, collisionBody.transform.rotation,
                        out var depenetrationDirection, out var depenetrationDistance);
                    if(hasPenetration)
                    {
                        depenetrationMovement += depenetrationDirection * (depenetrationDistance);
                    }
                    else
                    {
                        // In case the overlap is not deep enough to trigger ComputePenetration
                        depenetrationMovement += normal * _skinWidth;
                    }
                }
            }
        }

        currentFramePosition += depenetrationMovement;
        
        OnBounce?.Invoke(hit.point);
    }

    /// <summary>
    /// Snaps the ball to a collision point for the remaining of the frame
    /// End the movement but does not change the speed
    /// </summary>
    /// <param name="hit">The RaycastHit to snap at</param>
    public void SnapAndStop(RaycastHit hit)
    {
        currentFramePosition += movementDirection.normalized * hit.distance;
        remainingFrameDistance = 0;
    }
    
    /// <summary>
    /// Snaps the ball to a world posiiton for the remaining of the frame
    /// End the movement but does not change the speed
    /// </summary>
    /// <param name="position">The position to snap at</param>
    public void SnapAndStop(Vector3 position)
    {
        currentFramePosition = position;
        remainingFrameDistance = 0;
    }

    /// <summary>
    /// Completely stops the ball in place for the remaining of the physics frame
    /// </summary>
    public void FullStop()
    {
        remainingFrameDistance = 0f;
    }

    /// <summary>
    /// Changes the speed level index with a delta
    /// </summary>
    /// <param name="delta">How much to add or subtract from the current speed level index</param>
    public void ChangeSpeedLevel(int delta)
    {
        SetSpeedLevel(currentSpeedIndex + delta);
    }

    /// <summary>
    /// Sets the speed level index
    /// Cannot go outside the range of available speedLevels
    /// If called for a hit, should be paired with <see cref="Impact"/> and <see cref="Decay"/>
    /// </summary>
    /// <param name="speedLevel">The target speed level index</param>
    public void SetSpeedLevel(int speedLevel)
    {
        currentSpeedIndex = Math.Clamp(speedLevel, 0, ballPreset.speedLevels.Count - 1);
        _currentSpeedLevel = ballPreset.speedLevels[currentSpeedIndex];
        speed = ballPreset.baseSpeed * _currentSpeedLevel.cruiseSpeed;
        damage =  ballPreset.baseDamage * _currentSpeedLevel.cruiseDamage;
        
        OnSpeedLevelChanged?.Invoke(currentSpeedIndex, ballPreset.speedLevels.Count);
    }

    /// <summary>
    /// Forces a new direction for the ball movement
    /// </summary>
    /// <param name="newDirection">The new direction in world coordinates</param>
    public void ChangeDirection(Vector3 newDirection)
    {
        movementDirection = newDirection;
    }

    /// <summary>
    /// Starts the impact phase for the ball
    /// Handles the <see cref="ImpactCoroutine"/>
    /// </summary>
    public void Impact()
    {
        // Stop previous coroutine if needed
        if (_impactCoroutine != null)
        {
            StopCoroutine(_impactCoroutine);
            _impactCoroutine = null;
        }
        _impactCoroutine =  StartCoroutine(ImpactCoroutine());
    }

    /// <summary>
    /// Behaviour of the impact phase for the ball
    /// Changes the speed and damage during three phases: Impact->Deceleration->Cruise
    /// </summary>
    /// <returns>A Coroutine</returns>
    private IEnumerator ImpactCoroutine()
    {
        // Impact
        speed = ballPreset.baseSpeed * _currentSpeedLevel.impactSpeed;
        damage = ballPreset.baseDamage * _currentSpeedLevel.impactDamage;
        OnImpactStarted?.Invoke();
        yield return new WaitForSeconds(_currentSpeedLevel.impactDuration);
        
        // Deceleration
        OnImpactEnded?.Invoke();
        float decelerationTime = 0f;
        while (decelerationTime <= _currentSpeedLevel.decelerationDuration)
        {
            yield return new WaitForFixedUpdate();
            // Pause the behavour if needed
            if (disablePhysics) continue;
            // Read the normalized curve to know where we stand between full impact and cruise
            float lerpFactor = _currentSpeedLevel.decelerationCurve.Evaluate(decelerationTime / _currentSpeedLevel.decelerationDuration);
            speed = ballPreset.baseSpeed * Mathf.Lerp(_currentSpeedLevel.cruiseSpeed, _currentSpeedLevel.impactSpeed, lerpFactor);
            damage = ballPreset.baseSpeed * Mathf.Lerp(_currentSpeedLevel.cruiseDamage, _currentSpeedLevel.impactDamage, lerpFactor);
            // Normalize time left for impact
            decelerationTime += Time.fixedDeltaTime;
        }
        
        // Cruise
        OnCruise?.Invoke();
        // Make sure we end with the exact values
        speed = ballPreset.baseSpeed * _currentSpeedLevel.cruiseSpeed;
        damage = ballPreset.baseDamage * _currentSpeedLevel.cruiseDamage;
    }
    
    /// <summary>
    /// Starts the decay for the ball
    /// Handles the <see cref="DecayCoroutine"/>
    /// </summary>
    public void Decay()
    {
        // Stop previous coroutine if needed
        if (_decayCoroutine != null)
        {
            StopCoroutine(_decayCoroutine);
            _decayCoroutine = null;
        }
        _decayCoroutine =  StartCoroutine(DecayCoroutine());
    }

    /// <summary>
    /// Makes the ball lose one speed level after a time not being touched
    /// </summary>
    /// <returns>A Coroutine</returns>
    private IEnumerator DecayCoroutine()
    {
        yield return new WaitForSeconds(_currentSpeedLevel.decayDuration);
        ChangeSpeedLevel(-1);
        OnDecay?.Invoke();
        // Rolling decay
        Decay();
    }

    private void OnDrawGizmos()
    {
        if(!Application.isPlaying || speed==0)
        {
            return;
        }
        var copy_remainingFrameDistance = speed * (Time.inFixedTimeStep ? Time.fixedDeltaTime : 0.02f);
        var copy_movementDirection = movementDirection;
        var copy_currentFramePosition = currentFramePosition;
        var trajectorySteps = new List<Vector3>(){copy_currentFramePosition};
        var bounceSpots = new List<Vector3>();
        int currentIteration = 0;
        while (copy_remainingFrameDistance > 0f && currentIteration++ < MAX_CAST_ITERATIONS)
        {
            Vector3 nextMovement = copy_movementDirection.normalized * copy_remainingFrameDistance;
            if(Physics.SphereCast(copy_currentFramePosition, halfExtent+_skinWidth, copy_movementDirection.normalized, out RaycastHit hit, copy_remainingFrameDistance, collideWithLayer, QueryTriggerInteraction.Ignore))
            {
                if(hit.collider.TryGetComponent(out PhysicsBody body))
                {
                    // Copy of Bounce
                    Vector3 normal = PhysicsSystem.CleanVector3(hit.normal).normalized;
                    copy_currentFramePosition += hit.distance * copy_movementDirection.normalized;
                    copy_remainingFrameDistance -= hit.distance;
                    Vector3 reflect = PhysicsSystem.CleanVector3(Vector3.Reflect(copy_movementDirection, normal)).normalized;
                    copy_movementDirection = reflect;
                    
                    // Check overlap
                    if (Physics.OverlapSphere(copy_currentFramePosition, halfExtent, collideWithLayer)
                            .Length > 0)
                    {
                        Debug.Log($"Overlap BEFORE correction on iteration {currentIteration}");
                    }
                    
                    var overlapCount = Physics.OverlapSphereNonAlloc(copy_currentFramePosition, halfExtent, _overlapBodies, collideWithLayer);
                    Vector3 depenetrationMovement = Vector3.zero;
                    for(int i=0; i<overlapCount; i++)
                    {
                        Collider otherCollider = _overlapBodies[i];
                        if (otherCollider == collider) continue;
                        if (otherCollider.TryGetComponent(out PhysicsBody collisionBody))
                        {
                            if (collisionBody.bodyType == BodyType.Wall)
                            {
                                var hasPenetration = Physics.ComputePenetration(collider, copy_currentFramePosition,
                                    Quaternion.identity, otherCollider,
                                    collisionBody.transform.position, collisionBody.transform.rotation,
                                    out var depenetrationDirection, out var depenetrationDistance);
                                Debug.Log($"Depenetration for iteration {currentIteration}: {hasPenetration} { depenetrationDirection } * {depenetrationDistance}");
                                if(hasPenetration)
                                {
                                    depenetrationMovement += depenetrationDirection * (depenetrationDistance+_skinWidth);
                                }
                                else
                                {
                                    depenetrationMovement += normal * _skinWidth;
                                }
                            }
                        }
                    }

                    copy_currentFramePosition += depenetrationMovement;
                    
                    // Check overlap
                    if (Physics.OverlapSphere(copy_currentFramePosition, halfExtent, collideWithLayer)
                            .Length > 0)
                    {
                        Debug.Log($"Overlap AFTER correction on iteration {currentIteration}");
                    }
                    
                    bounceSpots.Add(copy_currentFramePosition);
                }
            }
            else
            {
                copy_currentFramePosition += nextMovement;
                copy_remainingFrameDistance = 0f;
            }
            trajectorySteps.Add(copy_currentFramePosition);

        }
        
        var lastStep = trajectorySteps[0];
        trajectorySteps.RemoveAt(0);
        
        // Start position for the frame
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(lastStep, halfExtent);
        
        Gizmos.color = Color.yellow;
        foreach (var trajectoryStep in trajectorySteps)
        {
            Gizmos.DrawRay(lastStep, trajectoryStep-lastStep);
            lastStep = trajectoryStep;
        }
        
        foreach (var spot in bounceSpots)
        {
            Gizmos.color = Physics.CheckSphere(spot, halfExtent, collideWithLayer) ? Color.purple : Color.orange;
            Gizmos.DrawWireSphere(spot, halfExtent);
        }
        
        Gizmos.color = Physics.CheckSphere(copy_currentFramePosition, halfExtent, collideWithLayer) ? Color.magenta : Color.green;
        Gizmos.DrawWireSphere(copy_currentFramePosition, halfExtent);
    }

    private void OnGUI()
    {
        GUI.Label(new Rect(10f, 10f + 0 * 20f, 800f, 22f), ""+movementDirection);
    }
}
