using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class TankeMovement : MonoBehaviour
{
    public Transform turretTransform;
    public Transform cannonTransform;
    public Transform cameraPivot;
    public Camera MainCamera;
    public float speed = 10f;
    public float turn_speed = 2f;
    public float cannon_elevation_speed = 2f;
    public float max_elevation = 24f;
    public float min_elevation = -7f;
    public float turret_traverse_speed = 2f;
    private float desired_acceleration;
    private float desired_turn_acceleration;
    private Rigidbody rb;
    private Vector2 _lookInput;
    private float _cameraPitch;
    private float _cameraYaw;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        rb.AddRelativeForce(desired_acceleration * speed, 0, 0);
        transform.Rotate(0, desired_turn_acceleration * turn_speed, 0);
    }

    void OnMove(InputValue action)
    {
        var movement = action.Get<Vector2>();
        desired_acceleration = movement.y;
        desired_turn_acceleration = movement.x;
    }

}
