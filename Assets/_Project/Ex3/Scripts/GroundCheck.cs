using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundCheck : MonoBehaviour
{
    [SerializeField] private float _radius = 0.2f;
    [SerializeField] private LayerMask _groundMask;

    public bool IsGrounded()
    {
        return Physics.CheckSphere(transform.position, _radius, _groundMask);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, _radius);
    }
}
