using System;
using UnityEngine;

public class HitZone : CollisionBody
{
    private MeshRenderer _meshRenderer;
    private Rigidbody _rigidbody;
    
    private void Awake()
    {
        _meshRenderer = GetComponent<MeshRenderer>();
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        Deactivate();
    }

    public void Activate()
    {
        _rigidbody.detectCollisions = true;
        Color c = Color.blue;
        c.a = 0.5f;
        _meshRenderer.material.color = c;
    }

    public void Deactivate()
    {
        _rigidbody.detectCollisions = false;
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
