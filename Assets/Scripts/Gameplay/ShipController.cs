using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Top-down ship movement on the XZ plane (Y is up). Requires a Rigidbody.
/// Assign Throttle, Turn, and Brake from your Input Actions asset via Input Action References.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class ShipController : MonoBehaviour
{
    [Header("Input (Input System)")]
    [Tooltip("Typically a 1D axis or button; positive values apply forward thrust.")]
    [SerializeField] InputActionReference throttleAction;
    [Tooltip("1D axis: negative/positive = turn left/right around world Y.")]
    [SerializeField] InputActionReference turnAction;
    [Tooltip("Hold to apply braking force opposite your current horizontal velocity.")]
    [SerializeField] InputActionReference brakeAction;

    [Header("Tuning")]
    [SerializeField] float thrust = 25f;
    [Tooltip("Degrees per second at full turn input.")]
    [SerializeField] float turnRate = 120f;
    [SerializeField] float brakeStrength = 15f;
    [SerializeField] float maxSpeed = 18f;

    const float VelocityEpsilon = 0.0001f;
    const float PlaneEpsilon = 0.0001f;

    Rigidbody _rigidbody;
    float _throttle;
    float _turn;
    float _brake;

    void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _rigidbody.useGravity = false;
        _rigidbody.constraints |= RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    void OnEnable()
    {
        throttleAction?.action.Enable();
        turnAction?.action.Enable();
        brakeAction?.action.Enable();
    }

    void OnDisable()
    {
        throttleAction?.action.Disable();
        turnAction?.action.Disable();
        brakeAction?.action.Disable();
    }

    void Update()
    {
        _throttle = ReadFloat(throttleAction);
        _turn = ReadFloat(turnAction);
        _brake = ReadFloat(brakeAction);
    }

    void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime;

        float yawDegrees = _turn * turnRate * dt;
        Quaternion deltaYaw = Quaternion.AngleAxis(yawDegrees, Vector3.up);
        _rigidbody.MoveRotation(_rigidbody.rotation * deltaYaw);

        Vector3 forward = transform.forward;
        forward.y = 0f;
        if (forward.sqrMagnitude > VelocityEpsilon)
            forward.Normalize();

        if (_throttle > 0f && forward.sqrMagnitude > VelocityEpsilon)
            _rigidbody.AddForce(forward * (_throttle * thrust), ForceMode.Force);

        Vector3 v = _rigidbody.linearVelocity;
        Vector3 vXZ = new Vector3(v.x, 0f, v.z);

        if (_brake > 0f && vXZ.sqrMagnitude > VelocityEpsilon)
        {
            Vector3 brakeDir = -vXZ.normalized;
            _rigidbody.AddForce(brakeDir * (_brake * brakeStrength), ForceMode.Force);
        }

        v = _rigidbody.linearVelocity;
        vXZ = new Vector3(v.x, 0f, v.z);
        if (vXZ.magnitude > maxSpeed)
        {
            vXZ = vXZ.normalized * maxSpeed;
            _rigidbody.linearVelocity = new Vector3(vXZ.x, v.y, vXZ.z);
        }

        EnforceXZPlane();
    }

    static float ReadFloat(InputActionReference reference)
    {
        if (reference == null || reference.action == null)
            return 0f;
        return reference.action.ReadValue<float>();
    }

    void EnforceXZPlane()
    {
        Vector3 p = _rigidbody.position;
        if (Mathf.Abs(p.y) > PlaneEpsilon)
            _rigidbody.position = new Vector3(p.x, 0f, p.z);

        Vector3 v = _rigidbody.linearVelocity;
        if (Mathf.Abs(v.y) > PlaneEpsilon)
            _rigidbody.linearVelocity = new Vector3(v.x, 0f, v.z);

        Vector3 w = _rigidbody.angularVelocity;
        if (Mathf.Abs(w.x) > PlaneEpsilon || Mathf.Abs(w.z) > PlaneEpsilon)
            _rigidbody.angularVelocity = new Vector3(0f, w.y, 0f);
    }
}
