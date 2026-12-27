using System;
using UnityEngine;

public class CameraFollowController : MonoBehaviour
{
    [SerializeField] float _distance;
    [SerializeField] float _heightAboveFocus;
    [SerializeField] float _focusHeight;
    [SerializeField] float _minPitch;
    [SerializeField] float _maxPitch;

    [SerializeField] Transform _target;
    float _yaw;
    float _pitch;
    float _orbitDistance;

    public Quaternion HorizontalRotation => Quaternion.Euler(0f, _yaw, 0f);

    public event Action<Vector3> MoveDirectionChanged;

    void Awake()
    {
        if (_target != null)
            SetTarget(_target);
    }

    public void HandleMoveInput(Vector2 input)
    {
        Vector3 direction = HorizontalRotation * new Vector3(input.x, 0f, input.y);
        MoveDirectionChanged?.Invoke(direction);
    }

    public void SetTarget(Transform target)
    {
        _target = target;
        _yaw = target.eulerAngles.y;
        _pitch = Mathf.Clamp(Mathf.Atan2(_heightAboveFocus, _distance) * Mathf.Rad2Deg, _minPitch, _maxPitch);
        _orbitDistance = new Vector2(_distance, _heightAboveFocus).magnitude;
    }

    public void ApplyLook(Vector2 lookDelta)
    {
        _yaw = Mathf.Repeat(_yaw + lookDelta.x, 360f);
        _pitch = Mathf.Clamp(_pitch - lookDelta.y, _minPitch, _maxPitch);
    }

    void LateUpdate()
    {
        if (_target == null)
            return;

        Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);
        Vector3 focusPoint = _target.position + Vector3.up * _focusHeight;
        Vector3 cameraPosition = focusPoint - rotation * Vector3.forward * _orbitDistance;
        transform.SetPositionAndRotation(cameraPosition, rotation);
    }
}
