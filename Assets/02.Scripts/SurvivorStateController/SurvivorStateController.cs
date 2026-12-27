using System;
using UnityEngine;
using SurvivorState = CharacterTypes.SurvivorState;

[RequireComponent(typeof(HpController))]
public class SurvivorStateController : MonoBehaviour
{
    [SerializeField] SurvivorData _survivorData;

    HpController _health;
    SurvivorState _survivorState;

    public SurvivorState CurrentState => _survivorState;
    public event Action OnChangedState;
    public event Action<SurvivorState> StateChanged;
    public event Action<float> MoveSpeedChanged;
    public event Action<bool> JumpAvailabilityChanged;
    public event Action<float> JumpPowerConfigured;

    void Awake()
    {
        _health = GetComponent<HpController>();
    }

    void OnEnable()
    {
        _health.HealthChanged += HandleHealthChanged;
        HandleHealthChanged(_health.CurrentHp);
    }

    void OnDisable()
    {
        _health.HealthChanged -= HandleHealthChanged;
    }

    void HandleHealthChanged(float currentHp)
    {
        if (_survivorData != null)
            ChangeState(_survivorData.GetState(currentHp));
    }

    public void ChangeState(SurvivorState state)
    {
        if (_survivorState == state)
            return;

        _survivorState = state;
        PublishCurrentSettings();
        OnChangedState?.Invoke();
    }

    public void PublishCurrentSettings()
    {
        if (_survivorData != null)
        {
            MoveSpeedChanged?.Invoke(_survivorData.GetSpeed(_survivorState));
            JumpPowerConfigured?.Invoke(_survivorData.JumpPower);
        }

        bool canJump = _survivorData != null
            ? _survivorData.GetCanJump(_survivorState)
            : _survivorState == SurvivorState.Normal;
        JumpAvailabilityChanged?.Invoke(canJump);
        StateChanged?.Invoke(_survivorState);
    }
}
