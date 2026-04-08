using System;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class TankeMovement : MonoBehaviour
{
    // Checkpoint variables
    public CheckpointController targetCheckpoint;
    public int lapCount = -1;
    public TMP_Text lapCountLabel;

    // Movement Variables
    public float speed = 10f;
    public float turn_speed = 2f;
    private float desired_acceleration;
    private float desired_turn_acceleration;

    // Turret & Cannon Variables
    public Transform turretTransform;
    public Transform cannonTransform;
    public float turret_traverse_speed = 2f;
    public float max_pitch_up = 30f;
    public float max_pitch_down = 8f;

    // Camera Variables
    public Transform cameraPivot;
    public Transform cameraPitchPivot;
    public Camera MainCamera;
    public float mouse_sensitivity = 0.1f;
    public float camera_pitch = 12f;
    private Vector2 _lookInput;
    private float _cameraYaw;
    private float _cameraPitch;
    private Quaternion _cameraYawBaseRotation = Quaternion.identity;
    private Quaternion _cameraPitchBaseRotation = Quaternion.identity;

    // unorganized
    private Rigidbody rb;
    private float startTime;
    public TMP_Text timerLabel;

    // public speed for speed dial
    public float CurrentForwardSpeed
    {
        get
        {
            if (rb == null)
            {
                return 0f;
            }

            return Vector3.Dot(rb.linearVelocity, transform.forward);
        }
    }

    public float CurrentSpeedAbs
    {
        get { return Mathf.Abs(CurrentForwardSpeed); }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startTime = Time.time;
        rb = GetComponent<Rigidbody>();
        cameraPitchPivot = MainCamera.transform;
        _cameraYawBaseRotation = cameraPivot.localRotation;
        _cameraPitchBaseRotation = cameraPitchPivot.localRotation;

        _cameraYaw = 0f;
        _cameraPitch = Mathf.Clamp(camera_pitch, -max_pitch_down, max_pitch_up);

        MainCamera.transform.localScale = Vector3.one;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        timerLabel.text = string.Format("{0:F2}s", (Time.time - startTime));
        lapCountLabel.text = string.Format("Lap: {0}", lapCount);
        HandleCursorLock();


        rb.AddRelativeForce(0, 0, desired_acceleration * speed);
        transform.Rotate(0, desired_turn_acceleration * turn_speed, 0);

        HandleCamera();
        HandleTurretMovement();
    }

    void OnMove(InputValue action)
    {
        var movement = action.Get<Vector2>();
        desired_acceleration = movement.y;
        desired_turn_acceleration = movement.x;
    }

    void OnLook(InputValue action)
    {
        _lookInput = action.Get<Vector2>();
    }

    private void HandleCamera()
    {
        _cameraYaw += _lookInput.x * mouse_sensitivity;
        _cameraPitch -= _lookInput.y * mouse_sensitivity;
        _cameraPitch = Mathf.Clamp(_cameraPitch, -35, 35);

        cameraPivot.localRotation = _cameraYawBaseRotation * Quaternion.Euler(0f, _cameraYaw, 0f);
        cameraPitchPivot.localRotation = _cameraPitchBaseRotation * Quaternion.Euler(_cameraPitch, 0f, 0f);
    }

    private void HandleTurretMovement()
    {
        Vector3 baseDir = cameraPivot.forward;
        baseDir.y = 0f;

        if (baseDir.sqrMagnitude < 0.0001f)
        {
            return;
        }

        Quaternion targetRotation = Quaternion.LookRotation(baseDir);
        turretTransform.rotation = Quaternion.RotateTowards(
            turretTransform.rotation,
            targetRotation,
            turret_traverse_speed * Time.deltaTime
        );


        float clampedPitch = Mathf.Clamp(_cameraPitch, -max_pitch_up, max_pitch_down);
        cannonTransform.localRotation = Quaternion.Euler(clampedPitch, 0f, 0f);

    }

    private void HandleCursorLock()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}
