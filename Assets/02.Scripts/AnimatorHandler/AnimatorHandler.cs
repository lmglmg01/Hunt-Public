using UnityEngine;
using SurvivorState = CharacterTypes.SurvivorState;

public class AnimatorHandler : MonoBehaviour
{
    static int _moveSpeedId = Animator.StringToHash("MoveSpeed");
    static int _jumpId = Animator.StringToHash("Jump");

    [Header("컴포넌트")]
    [SerializeField] Animator _animator;

    private SurvivorState? _currentState;
    private int _stateLayer = -1;

    public void SetSurvivorState(SurvivorState state)
    {
        if (_animator == null || _currentState == state)
            return;

        _currentState = state;
        if (_stateLayer > 0)
            _animator.SetLayerWeight(_stateLayer, 0f);

        _stateLayer = state == SurvivorState.Normal ? -1 : _animator.GetLayerIndex(state.ToString());
        if (_stateLayer > 0)
            _animator.SetLayerWeight(_stateLayer, 1f);
    }

    public void HandleMoved(Vector3 velocity)
    {
        velocity.y = 0;
        _animator.SetFloat(_moveSpeedId, velocity.magnitude);
    }

    public void HandleJump()
    {
        _animator.SetTrigger(_jumpId);
    }
}
