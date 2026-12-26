using UnityEngine;

public class PlayScene : MonoBehaviour
{
    [Header("컴포넌트")]
    [SerializeField] Hero _hero;
    [SerializeField] InputHandler _inputHandler;

    private CameraFollowController _cameraFollow;

    private void OnEnable()
    {
        _inputHandler.OnMoved += HandleMove;
        _inputHandler.OnLooked += HandleLook;
        _inputHandler.OnJumped += _hero.HandleJump;
    }

    private void Start()
    {
        Camera mainCamera = Camera.main;
        if (mainCamera == null || _hero == null)
            return;

        if (!mainCamera.TryGetComponent(out _cameraFollow))
            _cameraFollow = mainCamera.gameObject.AddComponent<CameraFollowController>();

        if (_hero.TryGetComponent(out Rigidbody heroBody) &&
            heroBody.interpolation == RigidbodyInterpolation.None)
        {
            heroBody.interpolation = RigidbodyInterpolation.Interpolate;
        }

        _cameraFollow.SetTarget(_hero.transform);
    }

    private void HandleMove(Vector2 input)
    {
        Vector3 direction = new Vector3(input.x, 0f, input.y);
        if (_cameraFollow != null)
            direction = _cameraFollow.HorizontalRotation * direction;

        _hero.HandleMove(direction);
    }

    private void HandleLook(Vector2 lookDelta)
    {
        if (_cameraFollow != null)
            _cameraFollow.ApplyLook(lookDelta);
    }

    private void OnDisable()
    {
        _inputHandler.OnMoved -= HandleMove;
        _inputHandler.OnLooked -= HandleLook;
        _inputHandler.OnJumped -= _hero.HandleJump;
    }
}
