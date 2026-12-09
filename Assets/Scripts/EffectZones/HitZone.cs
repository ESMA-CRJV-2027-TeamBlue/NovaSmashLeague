using UnityEngine;

public class HitZone : PhysicsBody
{
    [Tooltip("The player that owns the HitZone")]
    public PlayerController player;
    
    private MeshRenderer _meshRenderer;

    protected override void Awake()
    {
        base.Awake();
        _meshRenderer = GetComponent<MeshRenderer>();
    }

    protected override void Start()
    {
        base.Start();
        Deactivate();
    }

    public void Activate()
    {
        rigidbody.detectCollisions = true;
        Color c = Color.blue;
        c.a = 0.5f;
        _meshRenderer.material.color = c;
    }

    public void Deactivate()
    {
        rigidbody.detectCollisions = false;
        Color c = Color.red;
        c.a = 0.3f;
        _meshRenderer.material.color = c; 
    }
}
