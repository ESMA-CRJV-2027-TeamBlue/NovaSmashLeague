using System;
using UnityEngine;
using System.Collections.Generic;

public class CollisionSystem : MonoBehaviour
{
    // Types of delegate needed to declare behaviour for collisions and overlaps
    public delegate void CollisionFunc(PhysicsBody body1, PhysicsBody body2, RaycastHit hit);
    public delegate void OverlapFunc(PhysicsBody body1, PhysicsBody body2);
    // Dictionaries populated by other scripts (such as BaseGameplay) to declare behaviours for collisions and overlaps
    [NonSerialized]
    public Dictionary<BodyTypePair, CollisionFunc> collisionBehaviours;
    [NonSerialized]
    public Dictionary<BodyTypePair, OverlapFunc> overlapBehaviours;
    // Singleton
    public static CollisionSystem Instance;

    private void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
        }
        else if(Instance != this)
        {
            Destroy(gameObject);
        }
        
        // Make sure the dictionaries are clean before getting populated externally in Start methods
        collisionBehaviours = new Dictionary<BodyTypePair, CollisionFunc>();
        overlapBehaviours = new Dictionary<BodyTypePair, OverlapFunc>();
    }

    /// <summary>
    /// Call the delegate corresponding to a collision between two PhysicsBody
    /// </summary>
    /// <param name="body1">The first PhysicsBody involved</param>
    /// <param name="body2">The second PhysicsBody involved</param>
    /// <param name="hit">The RaycastHit resulting from the collision</param>
    public void ResolveCollision(PhysicsBody body1, PhysicsBody body2, RaycastHit hit)
    {
        CollisionFunc collisionHandler;
        
        // Search for both orders of declaration : type1, type2 or type2, type1
        if (collisionBehaviours.TryGetValue(new BodyTypePair(body1.bodyType, body2.bodyType), out collisionHandler))
        {
            collisionHandler(body1, body2, hit);
        }
        else if (collisionBehaviours.TryGetValue(new BodyTypePair(body2.bodyType, body1.bodyType), out collisionHandler))
        {
            collisionHandler(body2, body1, hit);
        }
        else
        {
            Debug.LogError($"Couldn't resolve collision behaviour between {body1} ({body1.bodyType}) and {body2} ({body2.bodyType})");
        }
    }
    
    /// <summary>
    /// Call the delegate corresponding to an overlap between two PhysicsBody
    /// </summary>
    /// <param name="body1">The first PhysicsBody involved</param>
    /// <param name="body2">The second PhysicsBody involved</param>
    public void ResolveOverlap(PhysicsBody body1, PhysicsBody body2)
    {
        OverlapFunc overlapHandler;
        
        // Search for both orders of declaration : type1, type2 or type2, type1
        if (overlapBehaviours.TryGetValue(new BodyTypePair(body1.bodyType, body2.bodyType), out overlapHandler))
        {
            overlapHandler(body1, body2);
        }
        else if (overlapBehaviours.TryGetValue(new BodyTypePair(body2.bodyType, body1.bodyType), out overlapHandler))
        {
            overlapHandler(body2, body1);
        }
        else
        {
            Debug.LogError($"Couldn't resolve overlap behaviour between {body1} ({body1.bodyType}) and {body2} ({body2.bodyType})");
        }
    }
}

/// <summary>
/// Serves as a Key data to match with delegates in case of PhysicsBody collision and overlap
/// </summary>
public class BodyTypePair
{
    public BodyType type1;
    public BodyType type2;
    
    public BodyTypePair(BodyType type1, BodyType type2)
    {
        this.type1 = type1;
        this.type2 = type2;
    }
    
    public bool Equals(BodyTypePair other)
    {
        return other.type1.Equals(type1) && other.type2.Equals(type2);
    }

    // Needs to be overriden to serve as Dictionary Key
    public override bool Equals(object o)
    {
        return Equals(o as BodyTypePair);
    }

    // Needs to be overriden to serve as Dictionary Key
    public override int GetHashCode()
    {
        return $"{type1}:{type2}".GetHashCode();
    }
}