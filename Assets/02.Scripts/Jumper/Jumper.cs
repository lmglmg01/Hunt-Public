using System;
using UnityEngine;

public class Jumper : MonoBehaviour
{
    [Header("컴포넌트")]
    [SerializeField] Rigidbody _rigid;

    float _jumpPower;
    [SerializeField] GroundSensor _groundSensor;
    [SerializeField] float _jumpLimitValue;

    bool _jumpAllowed;
    float _nextJumpTime;

    public event Action Jumped;

    public void SetJumpAllowed(bool allowed) => _jumpAllowed = allowed;

    public void SetJumpPower(float jumpPower)
    {
        _jumpPower = jumpPower;
    }

    public void Jump()
    {
        if (!isActiveAndEnabled || !_jumpAllowed || Time.time < _nextJumpTime ||
            _groundSensor == null || !_groundSensor.IsGrounded)
            return;

        _rigid.AddForce(Vector3.up * _jumpPower, ForceMode.Impulse);
        _nextJumpTime = Time.time + _jumpLimitValue;
        Jumped?.Invoke();
    }
}
