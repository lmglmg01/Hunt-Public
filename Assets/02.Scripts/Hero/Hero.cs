using UnityEngine;

public class SurvivorPlayer : MonoBehaviour
{
    [SerializeField] CameraFollowController _cameraFollow;
    [SerializeField] InputHandler _inputHandler;
    [SerializeField] SurvivorStateController _stateController;
    [SerializeField] Mover _mover;
    [SerializeField] Jumper _jumper;
    [SerializeField] AnimatorHandler _animatorHandler;

    void OnEnable()
    {
        _cameraFollow.MoveDirectionChanged += _mover.Move;
        _inputHandler.OnMoved += _cameraFollow.HandleMoveInput;
        _inputHandler.OnLooked += _cameraFollow.ApplyLook;
        _inputHandler.OnJumped += _jumper.Jump;
        _stateController.MoveSpeedChanged += _mover.SetMoveSpeed;
        _stateController.JumpPowerConfigured += _jumper.SetJumpPower;
        _stateController.JumpAvailabilityChanged += _jumper.SetJumpAllowed;
        _stateController.StateChanged += _animatorHandler.SetSurvivorState;
        _mover.Moved += _animatorHandler.HandleMoved;
        _jumper.Jumped += _animatorHandler.HandleJump;

        _stateController.PublishCurrentSettings();
    }

    void OnDisable()
    {
        _inputHandler.OnLooked -= _cameraFollow.ApplyLook;
        _inputHandler.OnMoved -= _cameraFollow.HandleMoveInput;
        _cameraFollow.MoveDirectionChanged -= _mover.Move;
        _inputHandler.OnJumped -= _jumper.Jump;
        _stateController.MoveSpeedChanged -= _mover.SetMoveSpeed;
        _stateController.JumpPowerConfigured -= _jumper.SetJumpPower;
        _stateController.JumpAvailabilityChanged -= _jumper.SetJumpAllowed;
        _stateController.StateChanged -= _animatorHandler.SetSurvivorState;
        _mover.Moved -= _animatorHandler.HandleMoved;
        _jumper.Jumped -= _animatorHandler.HandleJump;
    }
}
