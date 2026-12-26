using UnityEngine;

public class Mover : MonoBehaviour
{
    [Header("컴포넌트")]
    [SerializeField] Rigidbody _rigid;

    [Header("속도")]
    [SerializeField] float _moveSpeed;
    [SerializeField, Min(1f)] private float _turnSpeed = 720f;

    public float CurrentMoveSpeed => _rigid.linearVelocity.magnitude;

    public Vector3 Velocity => _rigid.linearVelocity;

    public void Move(Vector3 worldDirection, float? speedOverride = null)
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
    }
}
