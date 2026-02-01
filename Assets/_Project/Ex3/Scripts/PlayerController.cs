using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Mover3D _mover;
    private Vector3 _direction;

    private float _horizontal;
    private float _vertical;    

    private void Awake()
    {
        _mover = GetComponent<Mover3D>();
    }

    private void Update()
    {
        _horizontal = Input.GetAxisRaw("Horizontal");
        _vertical = Input.GetAxisRaw("Vertical");

        _direction = new Vector3(_horizontal, 0f, _vertical);
        _mover.SetAndNormalizeInput(_direction);

        if (Input.GetButtonDown("Jump"))
        {
            _mover.Jump();
        }

        bool isRunning = Input.GetButton("Run");
        _mover.SetSpeedMultiplayer(isRunning ? 2f : 1f);
    }
    private void FixedUpdate()
    {
        _mover.Move();
    }
}
