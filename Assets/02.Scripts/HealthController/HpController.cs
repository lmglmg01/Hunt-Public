using System;
using UnityEngine;

[DisallowMultipleComponent]
public class HpController : MonoBehaviour
{
    [SerializeField] SurvivorData _survivorData;
    [SerializeField] CharacterTypes.ObjectType _type;

    float _currentHp;
    bool _hasCurrentHp;
    bool _isPlayer;

    public float MaxHp => _survivorData != null ? _survivorData.HpValue : 0f;
    public float CurrentHp => _hasCurrentHp ? _currentHp : MaxHp;

    public event Action<float> HealthChanged;
    public event Action OnHit;
    public event Action OnDied;

    public void ApplyDamage(float amount)
    {
        if(_type == CharacterTypes.ObjectType.CanHit)
        {
            if (amount <= 0f || CurrentHp == 0f)
                return;

            _currentHp = Mathf.Max(0f, CurrentHp - amount);
            _hasCurrentHp = true;
            HealthChanged?.Invoke(CurrentHp);
            if (_currentHp <= 0)
            {
                OnDied?.Invoke();
            }
        }
        else
        {
            OnHit?.Invoke();
        }
    }

    public void ResetHealth()
    {
        _currentHp = MaxHp;
        _hasCurrentHp = true;
        HealthChanged?.Invoke(CurrentHp);
    }

    [ContextMenu("테스트 데미지")]
    void Get10Damage()
    {
        ApplyDamage(10f);
    }
}
