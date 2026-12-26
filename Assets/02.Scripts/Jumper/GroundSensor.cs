using UnityEngine;

public class GroundSensor : MonoBehaviour
{
    [Header("감지 값")]
    [SerializeField] LayerMask _groundLayer;
    [SerializeField] Transform _groundCheck;
    [SerializeField] float _groundCheckRadius;

    [SerializeField] bool _isGrounded;

    public bool IsGrounded => _isGrounded;

    private void FixedUpdate()
    {
        _isGrounded = Physics.CheckSphere(_groundCheck.position, _groundCheckRadius, _groundLayer);
    }
}
