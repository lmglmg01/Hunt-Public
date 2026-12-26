using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{
    [Header("컴포넌트")]
    [SerializeField] InputActionReference _moveInputAction;
    [SerializeField] InputActionReference _jumpInputAction;

    [Header("마우스 회전")]
    [SerializeField, Min(0.01f)] private float _mouseSensitivity;

    public event Action<Vector2> OnMoved;
    public event Action<Vector2> OnLooked;
    public event Action OnJumped;

    private void OnEnable()
    {
        _jumpInputAction.action.performed += JumpInput;
    }

    private void Start()
    {
        if (Mouse.current != null)
            Cursor.lockState = CursorLockMode.Locked;
    }

    private void OnDisable()
    {
        _jumpInputAction.action.performed -= JumpInput;

        if (Cursor.lockState == CursorLockMode.Locked)
            Cursor.lockState = CursorLockMode.None;
    }

    private void Update()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null)
            return;

        if (Keyboard.current?.escapeKey.wasPressedThisFrame == true)
        {
            Cursor.lockState = CursorLockMode.None;
            return;
        }

        if (Cursor.lockState != CursorLockMode.Locked)
        {
            if (mouse.leftButton.wasPressedThisFrame)
                Cursor.lockState = CursorLockMode.Locked;
            return;
        }

        Vector2 lookDelta = mouse.delta.ReadValue() * _mouseSensitivity;
        if (lookDelta.sqrMagnitude > 0f)
            OnLooked?.Invoke(lookDelta);
    }

    private void FixedUpdate()
    {
        OnMoved?.Invoke(_moveInputAction.action.ReadValue<Vector2>());
    }

    public void JumpInput(InputAction.CallbackContext context)
    {
        OnJumped?.Invoke();
    }
}
