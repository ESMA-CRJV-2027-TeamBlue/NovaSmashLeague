using UnityEngine;

public class HitZone : PhysicsBody
{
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

    #region TMP
    public Team GetTeamPlayer()
    {
        return gameObject.GetComponentInParent<PlayerController>().playerTeam;
    }
    #endregion
}
