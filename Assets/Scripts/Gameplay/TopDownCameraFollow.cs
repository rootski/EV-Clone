using UnityEngine;

/// <summary>
/// Smoothly follows a target in LateUpdate using a fixed world-space offset.
/// Aim the camera in the Scene view (rotation stays as you set it). Assign your ship as Target.
/// </summary>
public class TopDownCameraFollow : MonoBehaviour
{
    [Header("Follow")]
    [Tooltip("Usually your player ship.")]
    [SerializeField] Transform target;

    [Tooltip("Camera position = target position + this offset (world space). Example: high Y looks down.")]
    [SerializeField] Vector3 offset = new Vector3(0f, 18f, -12f);

    [Header("Smoothing")]
    [Tooltip("How long it takes to catch the target (seconds). Smaller = snappier, larger = floatier.")]
    [SerializeField] float smoothTime = 0.15f;

    Vector3 _smoothVelocity;

    void LateUpdate()
    {
        if (target == null)
            return;

        Vector3 desiredPosition = target.position + offset;
        transform.position = Vector3.SmoothDamp(
            transform.position,
            desiredPosition,
            ref _smoothVelocity,
            Mathf.Max(0.0001f, smoothTime));
    }
}
