using UnityEngine;

public class CameraFollowController : MonoBehaviour
{
    private const float MinPitch = -12f;
    private const float MaxPitch = 70f;

    [SerializeField, Min(0.1f)] private float _distance = 5.5f;
    [SerializeField] private float _heightAboveFocus = 2f;
    [SerializeField] private float _focusHeight = 1.5f;

    private Transform _target;
    private float _yaw;
    private float _pitch;
    private float _orbitDistance;

    public Quaternion HorizontalRotation => Quaternion.Euler(0f, _yaw, 0f);

    public void SetTarget(Transform target)
    {
        _target = target;
        _yaw = target.eulerAngles.y;
        _pitch = Mathf.Clamp(Mathf.Atan2(_heightAboveFocus, _distance) * Mathf.Rad2Deg, MinPitch, MaxPitch);
        _orbitDistance = new Vector2(_distance, _heightAboveFocus).magnitude;
    }

    public void ApplyLook(Vector2 lookDelta)
    {
        _yaw = Mathf.Repeat(_yaw + lookDelta.x, 360f);
        _pitch = Mathf.Clamp(_pitch - lookDelta.y, MinPitch, MaxPitch);
    }

    private void LateUpdate()
    {
        if (_target == null)
            return;

        Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);
        Vector3 focusPoint = _target.position + Vector3.up * _focusHeight;
        Vector3 cameraPosition = focusPoint - rotation * Vector3.forward * _orbitDistance;
        transform.SetPositionAndRotation(cameraPosition, rotation);
    }
}
