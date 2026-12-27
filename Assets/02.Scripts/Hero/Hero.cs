using System.Collections;
using UnityEngine;
using SurvivorState = CharacterTypes.SurvivorState;

[RequireComponent(typeof(HpController))]
public class Hero : MonoBehaviour
{
    [Header("컴포넌트")]
    [SerializeField] Mover _mover;
    [SerializeField] Jumper _jumper;
    [SerializeField] GroundSensor _groundSensor;
    [SerializeField] AnimatorHandler _animatorHandler;
    [SerializeField] private SurvivorState _survivorState;
    [SerializeField] private SurvivorMovementSettings _movementSettings;

    [Header("상태 변경 HP")]
    [SerializeField, Min(0)] private int _injuredHp;
    [SerializeField, Min(0)] private int _exhaustedHp;
    [SerializeField, Min(0)] private int _nearDeathHp;

#if UNITY_EDITOR
    [Header("피격 테스트")]
    [SerializeField, Min(1)] private int _testDamage;
#endif

    private HpController _health;

    [Header("바라보는 방향")]
    [SerializeField] Transform _lookDir;

    [Header("점프 제한")]
    [SerializeField] float _jumpLimitValue;
    bool _canJump;

    Coroutine _jumpLimitRoutine;

    public AnimatorHandler AnimatorHandler => _animatorHandler;
    public SurvivorState SurvivorState => _survivorState;

    private void OnEnable()
    {
        _canJump = true;
        if (TryGetComponent(out _health))
        {
            _health.HealthChanged += ApplyHealthState;
            ApplyHealthState(_health.CurrentHp);
        }
        else
        {
            SetSurvivorState(_survivorState);
        }
    }

    private void OnDisable()
    {
        if (_health != null)
            _health.HealthChanged -= ApplyHealthState;
    }

    private void ApplyHealthState(int currentHp)
    {
        if (currentHp <= _nearDeathHp)
            SetSurvivorState(SurvivorState.NearDeath);
        else if (currentHp <= _exhaustedHp)
            SetSurvivorState(SurvivorState.Exhausted);
        else if (currentHp <= _injuredHp)
            SetSurvivorState(SurvivorState.Injured);
        else
            SetSurvivorState(SurvivorState.Normal);
    }

    public void SetSurvivorState(SurvivorState state)
    {
        _survivorState = state;
        if (_animatorHandler != null)
            _animatorHandler.SetSurvivorState(state);
    }

    public void HandleMove(Vector3 direction)
    {
        if (_mover != null)
            _mover.Move(direction, _movementSettings != null ? _movementSettings.GetSpeed(_survivorState) : null);

        if (_animatorHandler != null)
        {
            _animatorHandler.SetSurvivorState(_survivorState);
            _animatorHandler.HandleMoved(_mover != null ? _mover.Velocity : Vector3.zero);
        }
    }

    public void HandleJump()
    {
        if(_jumper == null) return;
        if (_groundSensor != null && _groundSensor.IsGrounded == true && _canJump == true)
        {
            _jumper.Jump();
            _animatorHandler.HandleJump();
            _jumpLimitRoutine = StartCoroutine(JumpLimitRoutine());
        }
    }

    IEnumerator JumpLimitRoutine()
    {
        _canJump = false;
        yield return new WaitForSeconds(_jumpLimitValue);
        _canJump = true;
    }

#if UNITY_EDITOR
    [ContextMenu("피격 테스트")]
    private void ApplyTestHit()
    {
        if (!CanRunStateTest())
            return;

        _health.ApplyDamage(_testDamage);
        Debug.Log($"HP {_health.CurrentHp}/{_health.MaxHp} · {_survivorState}", this);
    }

    [ContextMenu("상태 초기화")]
    private void ResetTestState()
    {
        if (!CanRunStateTest())
            return;

        _health.ResetHealth();
        Debug.Log($"HP {_health.CurrentHp}/{_health.MaxHp} · {_survivorState}", this);
    }

    [ContextMenu("피격 테스트", true)]
    [ContextMenu("상태 초기화", true)]
    private bool CanRunStateTest() => Application.isPlaying && _health != null;
#endif
}
