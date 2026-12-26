using UnityEngine;
using SurvivorState = CharacterTypes.SurvivorState;

[CreateAssetMenu(fileName = "SurvivorMovementSettings", menuName = "Hunt/Survivor Movement Settings")]
public sealed class SurvivorMovementSettings : ScriptableObject
{
    [SerializeField, Min(0f)] private float _normalSpeed = 5f;
    [SerializeField, Min(0f)] private float _injuredSpeed = 3.75f;
    [SerializeField, Min(0f)] private float _exhaustedSpeed = 3f;
    [SerializeField, Min(0f)] private float _nearDeathSpeed = 1.5f;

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
}
