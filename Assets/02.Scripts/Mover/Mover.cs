using System;
using UnityEngine;

public class Mover : MonoBehaviour
{
    [Header("컴포넌트")]
    [SerializeField] Rigidbody _rigid;

    [Header("이동")]
    [SerializeField] float _moveSpeed;
    [SerializeField] float _turnSpeed;

    public float CurrentMoveSpeed => _rigid.linearVelocity.magnitude;

    public Vector3 Velocity => _rigid.linearVelocity;

    public void SetMoveSpeed(float speed)
    {
        _moveSpeed = speed;
    }

    public event Action<Vector3> Moved;

    public void Move(Vector3 worldDirection) => Move(worldDirection, null);

    public void Move(Vector3 worldDirection, float? speedOverride)
    {
        worldDirection.y = 0f;
        Vector3 direction = Vector3.ClampMagnitude(worldDirection, 1f);
        if (direction.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction, Vector3.up);
            Quaternion rotation = Quaternion.RotateTowards(_rigid.rotation, targetRotation, _turnSpeed * Time.fixedDeltaTime);
            _rigid.MoveRotation(rotation);
        }

        Vector3 velocity = direction * (speedOverride ?? _moveSpeed);
        velocity.y = _rigid.linearVelocity.y;
        _rigid.linearVelocity = velocity;
        Moved?.Invoke(velocity);
    }
}
