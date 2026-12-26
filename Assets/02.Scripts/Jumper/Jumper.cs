using UnityEngine;

public class Jumper : MonoBehaviour
{
    [Header("컴포넌트")]
    [SerializeField] Rigidbody _rigid;

    [Header("점프력")]
    [SerializeField] float _jumpPower;

    public void Jump()
    {
        _rigid.AddForce(Vector3.up * _jumpPower, ForceMode.Impulse);
    }
}
