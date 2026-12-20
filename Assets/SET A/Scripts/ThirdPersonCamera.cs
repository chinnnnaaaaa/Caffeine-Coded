
using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform target;

    [Header("Camera Position")]
    [SerializeField] private float height = 12f;
    [SerializeField] private float distance = 6f;

    [Header("Camera Angle")]
    [SerializeField] private float cameraAngle = 65f;

    [Header("Follow Settings")]
    [SerializeField] private float followSmoothness = 10f;

    private Vector3 currentVelocity;

    private void Awake()
    {
        if (target == null)
            target = transform;
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        FollowTarget();
    }

    private void FollowTarget()
    {
        
        Vector3 offset = Quaternion.Euler(
            cameraAngle, 0f, 0f
        ) * new Vector3(0f, 0f, -distance);

        Vector3 desiredPosition = target.position +
                                  offset +
                                  Vector3.up * height;

        
        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            1f - Mathf.Exp(-followSmoothness * Time.deltaTime)
        );

        
        transform.LookAt(target.position);
    }
}
