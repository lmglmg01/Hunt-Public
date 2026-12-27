using System;
using UnityEngine;

[DisallowMultipleComponent]
public class HpController : MonoBehaviour
{
    [SerializeField, Min(1)] private int _maxHp;

    private int? _currentHp;

    public int MaxHp => Mathf.Max(1, _maxHp);
    public int CurrentHp => _currentHp ?? MaxHp;

    public event Action<int> HealthChanged;

    public void ApplyDamage(int amount)
    {
        if (amount <= 0 || CurrentHp == 0)
            return;

        _currentHp = Mathf.Max(0, CurrentHp - amount);
        HealthChanged?.Invoke(CurrentHp);
    }

    public void ResetHealth()
    {
        _currentHp = MaxHp;
        HealthChanged?.Invoke(CurrentHp);
    }
}
