using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public abstract class PhysicsBody : MonoBehaviour
{
    protected Rigidbody rigidbody;
    [HideInInspector]
    public Collider collider;
    
    [Tooltip("Use in case we don't want to simulate this body without disabling it")]
    public bool disablePhysics = false;
    [Tooltip("This will determine what rules should apply in case of a collision or overlap with another PhysicsBody")]
    public BodyType bodyType;

    [Header("Events")]
    [Tooltip("Emitted when the ball collides with something. Gives the CollisionBody we collided with, and the RaycastHit of the collision.")]
    public UnityEvent<PhysicsBody, RaycastHit> OnBodyCollision;
    [Tooltip("Emitted when the ball overlaps with something at start of a physics step. Gives the CollisionBody we collided with.")]
    public UnityEvent<PhysicsBody> OnBodyOverlap;
    
    // Hard limit to prevent too much loops while raycasting the trajectory
    protected const int MAX_CAST_ITERATIONS = 100;

    #region Unity Messages

    protected virtual void Awake()
    {
        rigidbody = GetComponent<Rigidbody>();
        collider = GetComponent<Collider>();
    }

    protected virtual void Start()
    {
        // Do this in Start so the PhysicsSystem singleton is initialized during Awake 
        PhysicsSystem.Instance.AddBody(this);
    }

    protected virtual void OnDisable()
    {
        PhysicsSystem.Instance.RemoveBody(this);
    }
    
    protected virtual void Reset()
    {
        // Ensure we have a Rigibody properly configurated when we add this script to a GameObject
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }
        rb.useGravity = false;
        rb.isKinematic = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
    }
    
    #endregion

    /// <summary>
    /// Behaviour of this body (moving, rotating...) since previous physics frame
    /// </summary>
    /// <param name="deltaTime"></param>
    public virtual void PhysicsTick(float deltaTime)
    {
        
    }

    /// <summary>
    /// Used to reset a body at a world position
    /// </summary>
    /// <param name="position">The world position at which to set the body</param>
    public virtual void HardReset(Vector3 position)
    {
        
    }
}

public enum BodyType
{
    Wall,
    Player,
    Ball,
    HitZone
}
