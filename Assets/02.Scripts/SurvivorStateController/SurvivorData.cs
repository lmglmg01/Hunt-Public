using UnityEngine;
using SurvivorState = CharacterTypes.SurvivorState;

[CreateAssetMenu(fileName = "SurvivorData", menuName = "Hunt/Survivor Data")]
public sealed class SurvivorData : ScriptableObject
{
    [Header("Hp 상태 값")]
    [SerializeField] float _injuredHp;
    [SerializeField] float _exhaustedHp;
    [SerializeField] float _nearDeathHp;

    [Header("이동속도 상태 값")]
    [SerializeField] float _normalSpeed;
    [SerializeField] float _injuredSpeed;
    [SerializeField] float _exhaustedSpeed;
    [SerializeField] float _nearDeathSpeed;

    [Header("기본 점프 값")]
    [SerializeField] float _jumpPower;

    [Header("기본 Hp 값")]
    [SerializeField] float _HpValue;

    public float JumpPower => _jumpPower;
    public float HpValue => _HpValue;
    public SurvivorState GetState(float currentHp)
    {
        if (currentHp <= _nearDeathHp)
            return SurvivorState.NearDeath;
        if (currentHp <= _exhaustedHp)
            return SurvivorState.Exhausted;
        if (currentHp <= _injuredHp)
            return SurvivorState.Injured;

        return SurvivorState.Normal;
    }

    public float GetSpeed(SurvivorState state)
    {
        return state switch
        {
            SurvivorState.Injured => _injuredSpeed,
            SurvivorState.Exhausted => _exhaustedSpeed,
            SurvivorState.NearDeath => _nearDeathSpeed,
            _ => _normalSpeed
        };
    }

    public bool GetCanJump(SurvivorState state)
    {
        if(state == SurvivorState.Normal) return true;
        else return false;
    }
}
